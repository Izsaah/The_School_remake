using System;
using UnityEngine;
using Thinh.Gameplay.Model;

namespace Thinh.Gameplay
{
    [DefaultExecutionOrder(-100)]
    internal class PrivateSignalT : MonoBehaviour
    {
        internal static PrivateSignalT Instance { get; private set; }

        internal event Action<Transform> OnPlayerRegisteredInternal;
        internal event Action OnPhonePickedUpInternal;
        internal event Action<SchoolRuleType> OnRuleCheckInternal;
        internal event Action<int, bool> OnWatcherStateChangedInternal;
        internal event Action OnExitAttemptInternal;
        internal event Action OnCaughtInternal;
        internal event Action OnRestartGameInternal;
        internal event Action<bool> OnPhoneLightInternal;
        internal event Action<bool> OnSmokeZoneInternal;
        internal event Action<bool> OnHallwayZoneInternal;
        internal event Action<bool> OnRunningStateInternal;
        internal event Action<bool> OnRespectDemandInternal;
        internal event Action<bool> OnRespectingStateInternal;
        internal event Action<Vector3> OnNoiseMadeInternal;
        internal event Action<bool> OnMicToggleInternal;
        internal event Action<string> OnSpeechTranscriptInternal;
        internal event Action<string> OnSwearWordDetectedInternal;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        internal void TriggerPlayerRegistered(Transform player) => OnPlayerRegisteredInternal?.Invoke(player);
        internal void TriggerPhonePickedUp() => OnPhonePickedUpInternal?.Invoke();
        internal void TriggerRuleCheck(SchoolRuleType rule) => OnRuleCheckInternal?.Invoke(rule);
        internal void TriggerWatcherState(int watcherId, bool isWatching) => OnWatcherStateChangedInternal?.Invoke(watcherId, isWatching);
        internal void TriggerExitAttempt() => OnExitAttemptInternal?.Invoke();
        internal void TriggerCaught() => OnCaughtInternal?.Invoke();
        internal void TriggerRestartGame() => OnRestartGameInternal?.Invoke();
        internal void TriggerPhoneLight(bool isOn) => OnPhoneLightInternal?.Invoke(isOn);
        internal void TriggerSmokeZone(bool isInSmoke) => OnSmokeZoneInternal?.Invoke(isInSmoke);
        internal void TriggerHallwayZone(bool isInHallway) => OnHallwayZoneInternal?.Invoke(isInHallway);
        internal void TriggerRunningState(bool isRunning) => OnRunningStateInternal?.Invoke(isRunning);
        internal void TriggerRespectDemand(bool isDemanding) => OnRespectDemandInternal?.Invoke(isDemanding);
        internal void TriggerRespectingState(bool isRespecting) => OnRespectingStateInternal?.Invoke(isRespecting);
        internal void TriggerNoiseMade(Vector3 noisePos) => OnNoiseMadeInternal?.Invoke(noisePos);
        internal void TriggerMicToggle(bool isEnabled) => OnMicToggleInternal?.Invoke(isEnabled);
        internal void TriggerSpeechTranscript(string transcript) => OnSpeechTranscriptInternal?.Invoke(transcript);
        internal void TriggerSwearWordDetected(string matchedWord) => OnSwearWordDetectedInternal?.Invoke(matchedWord);
    }
}
