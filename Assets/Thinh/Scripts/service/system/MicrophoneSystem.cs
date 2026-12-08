using System;
using UnityEngine;
using Thinh.Gameplay.Utils;

namespace Thinh.Gameplay.Service.System
{
    internal class MicrophoneSystem
    {
#if !UNITY_WEBGL
        private AudioClip _micClip;
        private string _micDevice;
        private readonly float[] _sampleBuffer = new float[GameplayConstants.MicSampleWindow];
        private int _clipSampleCount;
        private int _chunkSampleCount;
        private int _lastMicPos;
        private int _lastChunkSamplePos;
        private bool _hasWrapped;

        public bool IsRecording => _micClip != null && !string.IsNullOrEmpty(_micDevice) && Microphone.IsRecording(_micDevice);

        public bool StartMicrophone()
        {
            if (IsRecording) return true;

            if (Microphone.devices.Length == 0)
            {
                Debug.LogWarning("[MicrophoneSystem] No microphone detected. Disabling mic rules.");
                return false;
            }

            _micDevice = Microphone.devices[0];
            _micClip = Microphone.Start(_micDevice, true, GameplayConstants.MicBufferLengthSec, GameplayConstants.MicSampleRate);
            if (_micClip == null)
            {
                Debug.LogWarning("[MicrophoneSystem] Failed to start microphone recording.");
                return false;
            }

            _clipSampleCount = _micClip.samples * _micClip.channels;
            _chunkSampleCount = Mathf.Clamp(
                Mathf.RoundToInt(GameplayConstants.MicSampleRate * GameplayConstants.SpeechChunkSeconds),
                1,
                Mathf.Max(1, _clipSampleCount));
            _lastMicPos = 0;
            _lastChunkSamplePos = 0;
            _hasWrapped = false;
            return true;
        }

        public void StopMicrophone()
        {
            if (!string.IsNullOrEmpty(_micDevice) && Microphone.IsRecording(_micDevice))
            {
                Microphone.End(_micDevice);
            }
            _micClip = null;
            _clipSampleCount = 0;
            _lastMicPos = 0;
            _lastChunkSamplePos = 0;
            _hasWrapped = false;
        }

        public float GetLoudness()
        {
            if (!IsRecording || _clipSampleCount <= 0) return 0f;

            int micPos = Microphone.GetPosition(_micDevice);
            if (micPos < 0) return 0f;

            TrackWrap(micPos);
            if (micPos < GameplayConstants.MicSampleWindow && !_hasWrapped) return 0f;

            int offset = micPos - GameplayConstants.MicSampleWindow;
            if (offset < 0) offset += _clipSampleCount;

            _micClip.GetData(_sampleBuffer, offset);

            float maxPeak = 0f;
            for (int i = 0; i < _sampleBuffer.Length; i++)
            {
                float wavePeak = Mathf.Abs(_sampleBuffer[i]);
                if (wavePeak > maxPeak) maxPeak = wavePeak;
            }

            return maxPeak;
        }

        public void DrainAudioChunks(Action<float[], float> onChunkReady)
        {
            if (!IsRecording || _clipSampleCount <= 0 || _chunkSampleCount <= 0 || onChunkReady == null)
                return;

            int micPos = Microphone.GetPosition(_micDevice);
            if (micPos < 0) return;

            TrackWrap(micPos);

            int available = micPos >= _lastChunkSamplePos
                ? micPos - _lastChunkSamplePos
                : _clipSampleCount - _lastChunkSamplePos + micPos;

            while (available >= _chunkSampleCount)
            {
                var chunk = new float[_chunkSampleCount];
                _micClip.GetData(chunk, _lastChunkSamplePos);

                float maxPeak = 0f;
                for (int i = 0; i < chunk.Length; i++)
                {
                    float peak = Mathf.Abs(chunk[i]);
                    if (peak > maxPeak) maxPeak = peak;
                }

                _lastChunkSamplePos = (_lastChunkSamplePos + _chunkSampleCount) % _clipSampleCount;
                available -= _chunkSampleCount;

                onChunkReady.Invoke(chunk, maxPeak);
            }
        }

        private void TrackWrap(int micPos)
        {
            if (micPos < _lastMicPos)
            {
                _hasWrapped = true;
            }
            _lastMicPos = micPos;
        }
#else
        public bool IsRecording => false;
        public bool StartMicrophone() => false;
        public void StopMicrophone() { }
        public float GetLoudness() => 0f;
        public void DrainAudioChunks(Action<float[], float> onChunkReady) { }
#endif
    }
}
