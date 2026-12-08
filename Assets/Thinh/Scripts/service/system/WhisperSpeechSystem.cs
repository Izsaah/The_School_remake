using System;
using System.Threading.Tasks;
using UnityEngine;
using Thinh.Gameplay.Utils;
#if !UNITY_WEBGL
using Whisper;
using Whisper.Utils;
#endif

namespace Thinh.Gameplay.Service.System
{
    internal class WhisperSpeechSystem : IDisposable
    {
#if !UNITY_WEBGL
        private readonly WhisperManager _whisperManager;
        private readonly Action<string> _onSwearDetected;
        private readonly Action<string> _onTranscriptUpdated;
        private readonly Action<bool> _onStatusChanged;

        private WhisperStream _stream;
        private bool _isFeedActive;
        private bool _isStreamStarted;
        private bool _disposed;
        private int _matchedSwearsInSegment;

        public WhisperSpeechSystem(
            WhisperManager whisperManager,
            Action<string> onSwearDetected,
            Action<string> onTranscriptUpdated,
            Action<bool> onStatusChanged)
        {
            _whisperManager = whisperManager;
            _onSwearDetected = onSwearDetected;
            _onTranscriptUpdated = onTranscriptUpdated;
            _onStatusChanged = onStatusChanged;
        }

        public async Task InitializeAsync()
        {
            if (_disposed || _whisperManager == null)
            {
                _onStatusChanged?.Invoke(false);
                return;
            }

            _stream = await _whisperManager.CreateStream(GameplayConstants.MicSampleRate, 1);
            if (_disposed) return;

            if (_stream == null)
            {
                Debug.LogWarning($"[WhisperSpeechSystem] Failed to initialize Whisper stream. Verify '{GameplayConstants.WhisperModelPath}' exists in StreamingAssets.");
                _onStatusChanged?.Invoke(false);
                return;
            }

            _stream.OnSegmentUpdated += HandleSegmentUpdated;
            _stream.OnSegmentFinished += HandleSegmentFinished;
            _stream.StartStream();
            _isStreamStarted = true;
            _onStatusChanged?.Invoke(true);
        }

        public void SetFeedActive(bool active)
        {
            if (_isFeedActive == active) return;
            _isFeedActive = active;
            _matchedSwearsInSegment = 0;
        }

        public void FeedAudioChunk(float[] samples, float chunkPeak)
        {
            if (_disposed || !_isStreamStarted || !_isFeedActive || _stream == null || samples == null || samples.Length == 0)
                return;

            var chunk = new AudioChunk
            {
                Data = samples,
                Frequency = GameplayConstants.MicSampleRate,
                Channels = 1,
                Length = (float)samples.Length / GameplayConstants.MicSampleRate,
                IsVoiceDetected = chunkPeak >= GameplayConstants.SpeechVadThreshold
            };

            _stream.AddToStream(chunk);
        }

        private void HandleSegmentUpdated(WhisperResult result)
        {
            if (_disposed || !_isFeedActive || result == null) return;
            ProcessSegmentResult(result.Result);
        }

        private void HandleSegmentFinished(WhisperResult result)
        {
            if (!_disposed && _isFeedActive && result != null)
            {
                ProcessSegmentResult(result.Result);
            }
            _matchedSwearsInSegment = 0;
        }

        private void ProcessSegmentResult(string rawText)
        {
            string cleaned = SwearWordFilter.SanitizeTranscript(rawText);
            if (string.IsNullOrEmpty(cleaned)) return;

            _onTranscriptUpdated?.Invoke(cleaned);

            int matchCount = SwearWordFilter.CountMatches(cleaned, out string firstMatchedWord);
            if (matchCount > _matchedSwearsInSegment)
            {
                _matchedSwearsInSegment = matchCount;
                _onSwearDetected?.Invoke(firstMatchedWord);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _isFeedActive = false;

            if (_stream != null)
            {
                _stream.OnSegmentUpdated -= HandleSegmentUpdated;
                _stream.OnSegmentFinished -= HandleSegmentFinished;
                if (_isStreamStarted)
                {
                    _isStreamStarted = false;
                    _stream.StopStream();
                }
                _stream = null;
            }
        }
#else
        public WhisperSpeechSystem(
            object whisperManager,
            Action<string> onSwearDetected,
            Action<string> onTranscriptUpdated,
            Action<bool> onStatusChanged)
        {
        }

        public Task InitializeAsync() => Task.CompletedTask;
        public void SetFeedActive(bool active) { }
        public void FeedAudioChunk(float[] samples, float chunkPeak) { }
        public void Dispose() { }
#endif
    }
}
