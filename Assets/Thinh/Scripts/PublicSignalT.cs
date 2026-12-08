using System;
using UnityEngine;
using Thinh.Gameplay.Model;

namespace Thinh.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public class PublicSignalT : MonoBehaviour
    {
        public static PublicSignalT Instance { get; private set; }

        private GameplayStateModel _state;
        private PrivateSignalT _privateSignal;

        public GamePhase CurrentPhase => _state?.CurrentPhase ?? GamePhase.Infiltration;
        public bool HasPhone => _state?.HasPhone ?? false;
        public bool IsBeingWatched => _state?.IsBeingWatched ?? false;
        public bool IsPhoneLightOn => _state?.IsPhoneLightOn ?? false;
        public bool IsInSmokeZone => _state?.IsInSmokeZone ?? false;
        public bool IsInHallway => _state?.IsInHallway ?? false;
        public bool IsRunning => _state?.IsRunning ?? false;
        public bool IsRespectDemanded => _state?.IsRespectDemanded ?? false;
        public bool IsRespectingInvigilator => _state?.IsRespectingInvigilator ?? false;
        public bool IsMicEnabled => _state?.IsMicEnabled ?? false;
        public bool IsSpeechRecognizerReady => _state?.IsSpeechRecognizerReady ?? false;
        public string LastHeardTranscript => _state?.LastHeardTranscript ?? string.Empty;
        public int LoopCount => _state?.LoopCount ?? 0;
        public bool HasViolatedRuleThisLoop => _state?.HasViolatedRuleThisLoop ?? false;


        public event Action<GamePhase> OnPhaseChanged;
        public event Action OnLightsOutTriggered;
        public event Action<SchoolRuleType> OnRuleViolated;
        public event Action<SchoolRuleType, Vector3> OnInvigilatorAlerted;
        public event Action<int> OnLoopReset;
        public event Action OnGameRestarted;
        public event Action OnGameEscaped;
        public event Action OnPlayerCaught;
        public event Action<bool> OnPhoneLightStateChanged;
        public event Action<bool> OnRespectDemandChanged;
        public event Action<float> OnMicLoudnessUpdated;
        public event Action<bool> OnMicRequirementStatus;
        public event Action<bool> OnSpeechRecognizerStatusChanged;
        public event Action<string> OnSpeechRecognized;
        public event Action<string> OnSwearWordDetected;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            _privateSignal = GetComponent<PrivateSignalT>();
        }

        internal void BindState(GameplayStateModel state) => _state = state;

        private PrivateSignalT Priv => _privateSignal != null ? _privateSignal : PrivateSignalT.Instance;

        public bool IsMicConnected()
        {
#if !UNITY_WEBGL
            return Microphone.devices.Length > 0;
#else
            return false;
#endif
        }

        public void RegisterPlayer(Transform playerTransform) => Priv?.TriggerPlayerRegistered(playerTransform);
        public void ReportPhonePickedUp() => Priv?.TriggerPhonePickedUp();
        public void ReportPhoneLightToggled(bool isOn) => Priv?.TriggerPhoneLight(isOn);
        public void ReportSmokeZoneState(bool isInSmoke) => Priv?.TriggerSmokeZone(isInSmoke);
        public void ReportHallwayZoneState(bool isInHallway) => Priv?.TriggerHallwayZone(isInHallway);
        public void ReportRunningState(bool isRunning) => Priv?.TriggerRunningState(isRunning);
        public void ReportRespectDemand(bool isDemanding) => Priv?.TriggerRespectDemand(isDemanding);
        public void ReportRespectingState(bool isRespecting) => Priv?.TriggerRespectingState(isRespecting);
        public void ReportNoiseMade(Vector3 noisePosition) => Priv?.TriggerNoiseMade(noisePosition);
        public void ReportPlayerAction(SchoolRuleType ruleType) => Priv?.TriggerRuleCheck(ruleType);
        public void ReportSpeechTranscript(string transcript) => Priv?.TriggerSpeechTranscript(transcript);
        public void ReportSwearWordDetected(string matchedWord = "") => Priv?.TriggerSwearWordDetected(matchedWord);
        public void ReportExitReached() => Priv?.TriggerExitAttempt();
        public void ReportCaughtByGuard() => Priv?.TriggerCaught();
        public void ReportMicToggle(bool isEnabled) => Priv?.TriggerMicToggle(isEnabled);
        public void ReportRestartGame() => Priv?.TriggerRestartGame();

        public void ReportWatcherState(UnityEngine.Object watcher, bool isWatching)
        {
            int watcherId = watcher != null ? watcher.GetInstanceID() : 0;
            Priv?.TriggerWatcherState(watcherId, isWatching);
        }

        public void ReportWatcherState(int watcherId, bool isWatching) => Priv?.TriggerWatcherState(watcherId, isWatching);


        internal void BroadcastPhaseChanged(GamePhase phase) => OnPhaseChanged?.Invoke(phase);
        internal void BroadcastLightsOut() => OnLightsOutTriggered?.Invoke();
        internal void BroadcastRuleViolated(SchoolRuleType rule) => OnRuleViolated?.Invoke(rule);
        internal void BroadcastInvigilatorAlerted(SchoolRuleType rule, Vector3 pos) => OnInvigilatorAlerted?.Invoke(rule, pos);
        internal void BroadcastLoopReset(int loopCount) => OnLoopReset?.Invoke(loopCount);
        internal void BroadcastGameRestarted() => OnGameRestarted?.Invoke();
        internal void BroadcastGameEscaped() => OnGameEscaped?.Invoke();
        internal void BroadcastPlayerCaught() => OnPlayerCaught?.Invoke();
        internal void BroadcastPhoneLightChanged(bool isOn) => OnPhoneLightStateChanged?.Invoke(isOn);
        internal void BroadcastRespectDemandChanged(bool isDemanding) => OnRespectDemandChanged?.Invoke(isDemanding);
        internal void BroadcastMicLoudness(float loudness) => OnMicLoudnessUpdated?.Invoke(loudness);
        internal void BroadcastMicRequirementStatus(bool isReady) => OnMicRequirementStatus?.Invoke(isReady);
        internal void BroadcastSpeechRecognizerStatus(bool isReady) => OnSpeechRecognizerStatusChanged?.Invoke(isReady);
        internal void BroadcastSpeechRecognized(string transcript) => OnSpeechRecognized?.Invoke(transcript);
        internal void BroadcastSwearWordDetected(string matchedWord) => OnSwearWordDetected?.Invoke(matchedWord);
    }
}
