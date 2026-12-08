using UnityEngine;
using Thinh.Gameplay.Model;
using Thinh.Gameplay.Service.Interface;
using Thinh.Gameplay.Utils;
#if !UNITY_WEBGL
using Whisper;
using Whisper.Utils;
#endif

namespace Thinh.Gameplay.Service.System
{
    public class CoreGameplayManager : MonoBehaviour
    {
#if !UNITY_WEBGL
        [Header("Speech-to-Text (Auto-configured if left empty)")]
        [SerializeField] private WhisperManager whisperManager;
#endif

        private GameplayStateModel _state;
        private IRuleService _ruleService;
        private IGameLoopService _loopService;
        private MicrophoneSystem _micSystem;
        private WhisperSpeechSystem _speechSystem;
        private PrivateSignalT _priv;
        private bool _hasStarted;

        private void Awake()
        {
            _state = new GameplayStateModel();
            _ruleService = new RuleSystem(_state);
            _loopService = new GameLoopSystem(_state, _ruleService);
            _micSystem = new MicrophoneSystem();

            var pub = PublicSignalT.Instance != null ? PublicSignalT.Instance : GetComponent<PublicSignalT>();
            pub?.BindState(_state);

            _priv = PrivateSignalT.Instance != null ? PrivateSignalT.Instance : GetComponent<PrivateSignalT>();

            SetupSpeechSystem();
        }

        private void SetupSpeechSystem()
        {
#if !UNITY_WEBGL
            if (whisperManager == null)
                whisperManager = GetComponent<WhisperManager>();

            if (whisperManager == null)
            {
                whisperManager = gameObject.AddComponent<WhisperManager>();
                whisperManager.logLevel = LogLevel.Warning;
                whisperManager.language = "en";
                whisperManager.noContext = true;
                whisperManager.stepSec = GameplayConstants.WhisperStepSeconds;
                whisperManager.keepSec = GameplayConstants.WhisperKeepSeconds;
                whisperManager.lengthSec = GameplayConstants.WhisperLengthSeconds;
                whisperManager.updatePrompt = false;
                whisperManager.dropOldBuffer = true;
                whisperManager.useVad = true;
            }

            _speechSystem = new WhisperSpeechSystem(
                whisperManager,
                HandleWhisperSwearDetected,
                HandleWhisperTranscriptUpdated,
                _ruleService.SetSpeechRecognizerReady);
#else
            _speechSystem = new WhisperSpeechSystem(null, null, null, null);
#endif
        }

        private void OnEnable()
        {
            if (_priv == null) _priv = PrivateSignalT.Instance != null ? PrivateSignalT.Instance : GetComponent<PrivateSignalT>();
            if (_priv == null)
            {
                Debug.LogError("[CoreGameplayManager] PrivateSignalT missing from scene!");
                return;
            }

            _priv.OnPlayerRegisteredInternal += HandlePlayerRegistered;
            _priv.OnPhonePickedUpInternal += _loopService.HandlePhonePickedUp;
            _priv.OnRuleCheckInternal += HandleInstantRuleCheck;
            _priv.OnWatcherStateChangedInternal += _ruleService.SetWatcherState;
            _priv.OnExitAttemptInternal += _loopService.HandleExitAttempt;
            _priv.OnCaughtInternal += _loopService.HandleCaught;
            _priv.OnRestartGameInternal += _loopService.RestartGame;

            _priv.OnPhoneLightInternal += _ruleService.SetPhoneLight;
            _priv.OnSmokeZoneInternal += _ruleService.SetSmokeZone;
            _priv.OnHallwayZoneInternal += _ruleService.SetHallwayZone;
            _priv.OnRunningStateInternal += _ruleService.SetRunningState;
            _priv.OnRespectDemandInternal += _ruleService.SetRespectDemand;
            _priv.OnRespectingStateInternal += _ruleService.SetRespectingState;
            _priv.OnNoiseMadeInternal += _ruleService.ReportNoise;
            _priv.OnMicToggleInternal += HandleMicToggle;
            _priv.OnSpeechTranscriptInternal += _ruleService.ProcessSpeechTranscript;
            _priv.OnSwearWordDetectedInternal += _ruleService.ReportSwearing;

            if (_hasStarted)
            {
                HandleMicToggle(_state.IsMicEnabled);
            }
        }

        private async void Start()
        {
            _hasStarted = true;
            // Start mic & Whisper in Start() so UI subscribers are already listening
            HandleMicToggle(_state.IsMicEnabled);

            if (_speechSystem != null)
            {
                await _speechSystem.InitializeAsync();
            }
        }

        private void OnDisable()
        {
            if (_priv != null)
            {
                _priv.OnPlayerRegisteredInternal -= HandlePlayerRegistered;
                _priv.OnPhonePickedUpInternal -= _loopService.HandlePhonePickedUp;
                _priv.OnRuleCheckInternal -= HandleInstantRuleCheck;
                _priv.OnWatcherStateChangedInternal -= _ruleService.SetWatcherState;
                _priv.OnExitAttemptInternal -= _loopService.HandleExitAttempt;
                _priv.OnCaughtInternal -= _loopService.HandleCaught;
                _priv.OnRestartGameInternal -= _loopService.RestartGame;

                _priv.OnPhoneLightInternal -= _ruleService.SetPhoneLight;
                _priv.OnSmokeZoneInternal -= _ruleService.SetSmokeZone;
                _priv.OnHallwayZoneInternal -= _ruleService.SetHallwayZone;
                _priv.OnRunningStateInternal -= _ruleService.SetRunningState;
                _priv.OnRespectDemandInternal -= _ruleService.SetRespectDemand;
                _priv.OnRespectingStateInternal -= _ruleService.SetRespectingState;
                _priv.OnNoiseMadeInternal -= _ruleService.ReportNoise;
                _priv.OnMicToggleInternal -= HandleMicToggle;
                _priv.OnSpeechTranscriptInternal -= _ruleService.ProcessSpeechTranscript;
                _priv.OnSwearWordDetectedInternal -= _ruleService.ReportSwearing;
            }

            _speechSystem?.SetFeedActive(false);
            _micSystem.StopMicrophone();
        }

        private void OnDestroy()
        {
            _speechSystem?.Dispose();
            _speechSystem = null;
        }

        private void Update()
        {
            if (_state.IsMicEnabled && _micSystem.IsRecording)
            {
                _ruleService.UpdateMicLoudness(_micSystem.GetLoudness());
                _micSystem.DrainAudioChunks(HandleAudioChunkReady);
            }

            if (_ruleService.TickRules(Time.deltaTime, out SchoolRuleType violatedRule))
            {
                if (violatedRule != SchoolRuleType.NoNoise && violatedRule != SchoolRuleType.NoSwearing)
                {
                    _loopService.TriggerLoop();
                }
            }
        }

        private void HandleAudioChunkReady(float[] chunk, float chunkPeak)
        {
            _speechSystem?.FeedAudioChunk(chunk, chunkPeak);
        }

        private void HandleWhisperTranscriptUpdated(string transcript)
        {
            _state.LastHeardTranscript = transcript;
            PublicSignalT.Instance?.BroadcastSpeechRecognized(transcript);
        }

        private void HandleWhisperSwearDetected(string matchedWord)
        {
            _ruleService.ReportSwearing(matchedWord);
        }

        private void HandlePlayerRegistered(Transform playerTransform) => _state.PlayerTransform = playerTransform;

        private void HandleMicToggle(bool isEnabled)
        {
            if (isEnabled)
            {
                bool started = _micSystem.StartMicrophone();
                _ruleService.SetMicEnabled(started);
                _speechSystem?.SetFeedActive(started);
                PublicSignalT.Instance?.BroadcastMicRequirementStatus(started);
            }
            else
            {
                _speechSystem?.SetFeedActive(false);
                _micSystem.StopMicrophone();
                _ruleService.SetMicEnabled(false);
                _ruleService.UpdateMicLoudness(0f);
                PublicSignalT.Instance?.BroadcastMicRequirementStatus(false);
            }
        }

        private void HandleInstantRuleCheck(SchoolRuleType rule)
        {
            if (_ruleService.EvaluateRuleViolation(rule))
            {
                if (rule != SchoolRuleType.NoNoise && rule != SchoolRuleType.NoSwearing)
                {
                    _loopService.TriggerLoop();
                }
            }
        }
    }
}
