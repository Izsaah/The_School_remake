using UnityEngine;
using Thinh.Gameplay.Model;

namespace Thinh.Gameplay.Service.Interface
{
    public interface IRuleService
    {
        bool EvaluateRuleViolation(SchoolRuleType attemptedAction);
        void SetWatcherState(int watcherId, bool isWatching);
        void SetPhoneLight(bool isOn);
        void SetSmokeZone(bool isInSmoke);
        void SetHallwayZone(bool isInHallway);
        void SetRunningState(bool isRunning);
        void SetRespectDemand(bool isDemanding);
        void SetRespectingState(bool isRespecting);
        void ReportNoise(Vector3 noisePosition);
        void SetMicEnabled(bool isEnabled);
        void UpdateMicLoudness(float loudness);
        void SetSpeechRecognizerReady(bool isReady);
        void ProcessSpeechTranscript(string transcript);
        void ReportSwearing(string matchedWord);
        void ResetRuntimeState();
        bool TickRules(float deltaTime, out SchoolRuleType violatedRule);
    }
}
