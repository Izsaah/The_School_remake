using System.Collections.Generic;
using UnityEngine;

namespace Thinh.Gameplay.Model
{
    public class GameplayStateModel
    {
        public GamePhase CurrentPhase { get; set; } = GamePhase.Infiltration;
        public bool HasPhone { get; set; } = false;
        public int LoopCount { get; set; } = 0;
        public bool HasViolatedRuleThisLoop { get; set; } = false;

        public HashSet<int> ActiveWatcherIds { get; } = new HashSet<int>();
        public bool IsBeingWatched => ActiveWatcherIds.Count > 0;

        public Transform PlayerTransform { get; set; }

        public bool IsPhoneLightOn { get; set; } = false;
        public bool IsInSmokeZone { get; set; } = false;
        public bool IsInHallway { get; set; } = false;
        public bool IsRunning { get; set; } = false;
        public bool IsRespectDemanded { get; set; } = false;
        public bool IsRespectingInvigilator { get; set; } = false;

        public bool IsMicEnabled { get; set; } = true;
        public float CurrentMicLoudness { get; set; } = 0f;
        public bool IsSpeechRecognizerReady { get; set; } = false;
        public string LastHeardTranscript { get; set; } = string.Empty;
    }
}
