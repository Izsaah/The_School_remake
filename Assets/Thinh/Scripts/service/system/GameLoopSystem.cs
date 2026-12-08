using Thinh.Gameplay.Model;
using Thinh.Gameplay.Service.Interface;

namespace Thinh.Gameplay.Service.System
{
    internal class GameLoopSystem : IGameLoopService
    {
        private readonly GameplayStateModel _state;
        private readonly IRuleService _ruleService;

        public GameLoopSystem(GameplayStateModel state, IRuleService ruleService)
        {
            _state = state;
            _ruleService = ruleService;
        }

        public void HandlePhonePickedUp()
        {
            if (_state.HasPhone || _state.CurrentPhase != GamePhase.Infiltration) return;

            _state.HasPhone = true;
            _state.HasViolatedRuleThisLoop = false;
            ChangePhase(GamePhase.LightsOutEscape);
            PublicSignalT.Instance?.BroadcastLightsOut();
        }

        public void HandleExitAttempt()
        {
            bool isEscaping = _state.CurrentPhase == GamePhase.LightsOutEscape ||
                              _state.CurrentPhase == GamePhase.Looped;

            if (!_state.HasPhone || !isEscaping) return;

            if (_state.HasViolatedRuleThisLoop)
            {
                TriggerLoop();
            }
            else
            {
                ChangePhase(GamePhase.Escaped);
                PublicSignalT.Instance?.BroadcastGameEscaped();
            }
        }

        public void TriggerLoop()
        {
            if (_state.CurrentPhase == GamePhase.Escaped || _state.CurrentPhase == GamePhase.Caught)
                return;

            _state.LoopCount++;
            _state.HasViolatedRuleThisLoop = false;
            _ruleService.ResetRuntimeState();

            ChangePhase(GamePhase.Looped);
            PublicSignalT.Instance?.BroadcastLoopReset(_state.LoopCount);
        }

        public void HandleCaught()
        {
            if (_state.CurrentPhase == GamePhase.Caught || _state.CurrentPhase == GamePhase.Escaped)
                return;

            _ruleService.ResetRuntimeState();
            ChangePhase(GamePhase.Caught);
            PublicSignalT.Instance?.BroadcastPlayerCaught();
        }

        public void RestartGame()
        {
            _state.HasPhone = false;
            _state.LoopCount = 0;
            _state.HasViolatedRuleThisLoop = false;
            _ruleService.ResetRuntimeState();

            ChangePhase(GamePhase.Infiltration);
            PublicSignalT.Instance?.BroadcastGameRestarted();
        }

        private void ChangePhase(GamePhase newPhase)
        {
            if (_state.CurrentPhase == newPhase) return;

            _state.CurrentPhase = newPhase;
            PublicSignalT.Instance?.BroadcastPhaseChanged(newPhase);
        }
    }
}
