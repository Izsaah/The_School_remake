using UnityEngine;
using Thinh.Gameplay.Model;

namespace Thinh.Gameplay.Utils
{
    public class GameplayDebugTester : MonoBehaviour
    {
        [Tooltip("Enable only when testing solo in an empty scene with no real Player prefab.")]
        [SerializeField] private bool registerSelfAsPlayer = false;

        private float _micLevel = 0f;
        private bool _micReady = false;

        private void Start()
        {
            var pub = PublicSignalT.Instance;
            if (pub == null) return;

            if (registerSelfAsPlayer) pub.RegisterPlayer(transform);

            pub.OnPhaseChanged += phase => Debug.Log($"<color=cyan>[PHASE]</color> -> {phase}");
            pub.OnLightsOutTriggered += () => Debug.Log("<color=yellow>[LIGHTS OUT]</color> Escape cleanly!");
            pub.OnRuleViolated += rule => Debug.LogWarning($"<color=red>[RULE VIOLATED]</color> {rule}!");
            pub.OnSwearWordDetected += word => Debug.LogWarning($"<color=orange>[SWEAR DETECTED]</color> Word: '{word}'");
            pub.OnInvigilatorAlerted += (rule, pos) => Debug.LogWarning($"<color=orange>[AI LOCK-ON]</color> {rule} at {pos}");
            pub.OnRespectDemandChanged += demanded => Debug.Log($"<color=yellow>[RESPECT DEMAND]</color> Active: {demanded}");
            pub.OnLoopReset += loop => Debug.Log($"<color=magenta>[LOOP RESET]</color> Loop #{loop}");
            pub.OnGameRestarted += () => Debug.Log("<color=white>[RESTART]</color> Back to Infiltration");
            pub.OnGameEscaped += () => Debug.Log("<color=lime>[VICTORY]</color> Escaped cleanly!");
            pub.OnPlayerCaught += () => Debug.LogError("<color=red>[CAUGHT]</color> Game Over!");
            pub.OnMicLoudnessUpdated += level => _micLevel = level;
            pub.OnMicRequirementStatus += ready => { _micReady = ready; Debug.Log($"[MIC STATUS] Ready: {ready}"); };
            pub.OnSpeechRecognizerStatusChanged += ready => Debug.Log($"[STT STATUS] Whisper Ready: {ready}");
            pub.OnSpeechRecognized += text => Debug.Log($"[STT HEARD] {text}");
        }

        private void Update()
        {
            var pub = PublicSignalT.Instance;
            if (pub == null) return;

            if (Input.GetKeyDown(KeyCode.Alpha1)) pub.ReportPhonePickedUp();
            if (Input.GetKeyDown(KeyCode.Alpha2)) pub.ReportPhoneLightToggled(!pub.IsPhoneLightOn);
            if (Input.GetKeyDown(KeyCode.Alpha3)) pub.ReportWatcherState(this, !pub.IsBeingWatched);
            if (Input.GetKeyDown(KeyCode.Alpha4)) pub.ReportSmokeZoneState(!pub.IsInSmokeZone);
            if (Input.GetKeyDown(KeyCode.Alpha5)) pub.ReportExitReached();
            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                pub.ReportHallwayZoneState(!pub.IsInHallway);
                pub.ReportRunningState(!pub.IsRunning);
            }
            if (Input.GetKeyDown(KeyCode.Alpha7)) pub.ReportRespectDemand(!pub.IsRespectDemanded);
            if (Input.GetKeyDown(KeyCode.Alpha8)) pub.ReportNoiseMade(transform.position);
            if (Input.GetKeyDown(KeyCode.Alpha9)) pub.ReportSpeechTranscript("what the fuck");
            if (Input.GetKeyDown(KeyCode.M)) pub.ReportMicToggle(!pub.IsMicEnabled);
            if (Input.GetKeyDown(KeyCode.R)) pub.ReportRestartGame();
        }

        private void OnGUI()
        {
            var pub = PublicSignalT.Instance;
            if (pub == null) return;

            GUI.Box(new Rect(10, 10, 420, 315), "--- EYES JAM TEST HARNESS ---");
            GUI.Label(new Rect(20, 35, 400, 20), $"Phase: {pub.CurrentPhase} | Loops: {pub.LoopCount} | Clean: {!pub.HasViolatedRuleThisLoop}");
            GUI.Label(new Rect(20, 55, 400, 20), $"Watched [3]: {pub.IsBeingWatched} | Phone Light [2]: {pub.IsPhoneLightOn}");
            GUI.Label(new Rect(20, 75, 400, 20), $"In Smoke [4]: {pub.IsInSmokeZone} | Hallway Sprint [6]: {pub.IsInHallway && pub.IsRunning}");
            GUI.Label(new Rect(20, 95, 400, 20), $"Respect Demand [7]: {pub.IsRespectDemanded} | Mic: {_micReady} | STT: {pub.IsSpeechRecognizerReady}");

            GUI.HorizontalSlider(new Rect(20, 125, 240, 20), _micLevel, 0f, 1f);
            GUI.Label(new Rect(270, 120, 140, 20), $"Vol: {_micLevel:F2}");

            GUI.Label(new Rect(20, 148, 400, 22), $"Heard: {pub.LastHeardTranscript}");

            GUI.Label(new Rect(20, 175, 400, 130),
                "[1] Get Phone      | [2] Phone Light | [3] Watcher\n" +
                "[4] Smoke Zone     | [5] Exit Gate   | [6] Hallway Run\n" +
                "[7] Demand Respect | [8] Make Noise  | [9] Test Swear\n" +
                "[M] Toggle Mic     | [R] Restart Game");
        }
    }
}
