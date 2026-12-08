using UnityEngine;
using Thinh.Gameplay.Model;
using Thinh.Gameplay.Service.Interface;
using Thinh.Gameplay.Utils;

namespace Thinh.Gameplay.Service.System
{
    internal class RuleSystem : IRuleService
    {
        private readonly GameplayStateModel _state;
        private float _noiseCooldownTimer = 0f;
        private float _swearCooldownTimer = 0f;
        private float _respectTimer = 0f;

        public RuleSystem(GameplayStateModel state)
        {
            _state = state;
        }

        private bool IsRuleEnforcementActive =>
            _state.CurrentPhase == GamePhase.LightsOutEscape ||
            _state.CurrentPhase == GamePhase.Looped;

        public void SetWatcherState(int watcherId, bool isWatching)
        {
            bool wasWatching = _state.IsBeingWatched;

            if (isWatching) _state.ActiveWatcherIds.Add(watcherId);
            else _state.ActiveWatcherIds.Remove(watcherId);

            // Auto-clear respect demand if the last watcher loses sight
            if (wasWatching && !_state.IsBeingWatched && _state.IsRespectDemanded)
            {
                SetRespectDemand(false);
            }
        }

        public bool EvaluateRuleViolation(SchoolRuleType attemptedAction)
        {
            if (!IsRuleEnforcementActive) return false;

            bool requiresSight = attemptedAction != SchoolRuleType.NoNoise &&
                                 attemptedAction != SchoolRuleType.NoSwearing;

            if (requiresSight && !_state.IsBeingWatched) return false;

            _state.HasViolatedRuleThisLoop = true;
            PublicSignalT.Instance?.BroadcastRuleViolated(attemptedAction);

            if (!requiresSight)
            {
                Vector3 pos = _state.PlayerTransform != null ? _state.PlayerTransform.position : Vector3.zero;
                PublicSignalT.Instance?.BroadcastInvigilatorAlerted(attemptedAction, pos);
            }

            return true;
        }

        public void ReportNoise(Vector3 noisePosition)
        {
            if (!IsRuleEnforcementActive) return;

            _state.HasViolatedRuleThisLoop = true;
            PublicSignalT.Instance?.BroadcastRuleViolated(SchoolRuleType.NoNoise);
            PublicSignalT.Instance?.BroadcastInvigilatorAlerted(SchoolRuleType.NoNoise, noisePosition);
        }

        public void SetPhoneLight(bool isOn)
        {
            if (!_state.HasPhone && isOn) return;
            _state.IsPhoneLightOn = isOn;
            PublicSignalT.Instance?.BroadcastPhoneLightChanged(isOn);
        }

        public void SetSmokeZone(bool isInSmoke) => _state.IsInSmokeZone = isInSmoke;
        public void SetHallwayZone(bool isInHallway) => _state.IsInHallway = isInHallway;
        public void SetRunningState(bool isRunning) => _state.IsRunning = isRunning;

        public void SetRespectDemand(bool isDemanding)
        {
            if (_state.IsRespectDemanded == isDemanding) return;

            _state.IsRespectDemanded = isDemanding;
            if (!isDemanding) _respectTimer = 0f;
            PublicSignalT.Instance?.BroadcastRespectDemandChanged(isDemanding);
        }

        public void SetRespectingState(bool isRespecting)
        {
            _state.IsRespectingInvigilator = isRespecting;
            if (isRespecting) _respectTimer = 0f;
        }

        public void SetMicEnabled(bool isEnabled) => _state.IsMicEnabled = isEnabled;

        public void UpdateMicLoudness(float loudness)
        {
            _state.CurrentMicLoudness = loudness;
            PublicSignalT.Instance?.BroadcastMicLoudness(loudness);
        }

        public void SetSpeechRecognizerReady(bool isReady)
        {
            if (_state.IsSpeechRecognizerReady == isReady) return;
            _state.IsSpeechRecognizerReady = isReady;
            PublicSignalT.Instance?.BroadcastSpeechRecognizerStatus(isReady);
        }

        public void ProcessSpeechTranscript(string transcript)
        {
            string cleaned = SwearWordFilter.SanitizeTranscript(transcript);
            if (string.IsNullOrEmpty(cleaned)) return;

            _state.LastHeardTranscript = cleaned;
            PublicSignalT.Instance?.BroadcastSpeechRecognized(cleaned);

            if (!IsRuleEnforcementActive || !_state.IsMicEnabled) return;

            if (SwearWordFilter.ContainsSwearWord(cleaned, out string matchedWord))
            {
                ReportSwearing(matchedWord);
            }
        }

        public void ReportSwearing(string matchedWord)
        {
            if (!IsRuleEnforcementActive || _swearCooldownTimer > 0f) return;

            _swearCooldownTimer = GameplayConstants.SwearAlertCooldown;
            _state.HasViolatedRuleThisLoop = true;

            Vector3 pos = _state.PlayerTransform != null ? _state.PlayerTransform.position : Vector3.zero;
            PublicSignalT.Instance?.BroadcastSwearWordDetected(matchedWord ?? string.Empty);
            PublicSignalT.Instance?.BroadcastRuleViolated(SchoolRuleType.NoSwearing);
            PublicSignalT.Instance?.BroadcastInvigilatorAlerted(SchoolRuleType.NoSwearing, pos);
        }

        public void ResetRuntimeState()
        {
            bool wasRespectDemanded = _state.IsRespectDemanded;

            _noiseCooldownTimer = 0f;
            _swearCooldownTimer = 0f;
            _respectTimer = 0f;
            _state.CurrentMicLoudness = 0f;
            _state.LastHeardTranscript = string.Empty;
            _state.ActiveWatcherIds.Clear();
            _state.IsPhoneLightOn = false;
            _state.IsInSmokeZone = false;
            _state.IsInHallway = false;
            _state.IsRunning = false;
            _state.IsRespectDemanded = false;
            _state.IsRespectingInvigilator = false;

            PublicSignalT.Instance?.BroadcastPhoneLightChanged(false);
            PublicSignalT.Instance?.BroadcastMicLoudness(0f);
            if (wasRespectDemanded) PublicSignalT.Instance?.BroadcastRespectDemandChanged(false);
        }

        public bool TickRules(float deltaTime, out SchoolRuleType violatedRule)
        {
            violatedRule = default;

            if (_noiseCooldownTimer > 0f)
                _noiseCooldownTimer -= deltaTime;

            if (_swearCooldownTimer > 0f)
                _swearCooldownTimer -= deltaTime;

            if (!IsRuleEnforcementActive)
                return false;

            // 1. Respect Invigilator (Only counts down while watched and not complying)
            if (_state.IsBeingWatched && _state.IsRespectDemanded && !_state.IsRespectingInvigilator)
            {
                _respectTimer += deltaTime;
                if (_respectTimer >= GameplayConstants.RespectGracePeriod)
                {
                    _respectTimer = 0f;
                    _state.HasViolatedRuleThisLoop = true;
                    violatedRule = SchoolRuleType.RespectInvigilator;
                    PublicSignalT.Instance?.BroadcastRuleViolated(violatedRule);
                    return true;
                }
            }
            else
            {
                _respectTimer = 0f;
            }

            // 2. Sight-based Rules (No Phone, No Smoking, No Running in Hallway)
            if (_state.IsBeingWatched)
            {
                if (_state.IsPhoneLightOn)
                {
                    _state.HasViolatedRuleThisLoop = true;
                    violatedRule = SchoolRuleType.NoPhone;
                    PublicSignalT.Instance?.BroadcastRuleViolated(violatedRule);
                    return true;
                }

                if (_state.IsInSmokeZone)
                {
                    _state.HasViolatedRuleThisLoop = true;
                    violatedRule = SchoolRuleType.NoSmoking;
                    PublicSignalT.Instance?.BroadcastRuleViolated(violatedRule);
                    return true;
                }

                if (_state.IsInHallway && _state.IsRunning)
                {
                    _state.HasViolatedRuleThisLoop = true;
                    violatedRule = SchoolRuleType.NoRunningInHallway;
                    PublicSignalT.Instance?.BroadcastRuleViolated(violatedRule);
                    return true;
                }
            }

            // 3. No Noise (Loud mic noise alerts the Invigilator even when not watched)
            if (_state.IsMicEnabled &&
                _noiseCooldownTimer <= 0f &&
                _state.CurrentMicLoudness >= GameplayConstants.MicVolumeThreshold)
            {
                _noiseCooldownTimer = GameplayConstants.MicAlertCooldown;
                _state.HasViolatedRuleThisLoop = true;
                violatedRule = SchoolRuleType.NoNoise;

                Vector3 pos = _state.PlayerTransform != null ? _state.PlayerTransform.position : Vector3.zero;
                PublicSignalT.Instance?.BroadcastRuleViolated(violatedRule);
                PublicSignalT.Instance?.BroadcastInvigilatorAlerted(violatedRule, pos);
                return true;
            }

            return false;
        }
    }
}
