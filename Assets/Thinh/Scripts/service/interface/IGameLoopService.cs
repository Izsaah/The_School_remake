namespace Thinh.Gameplay.Service.Interface
{
    public interface IGameLoopService
    {
        void HandlePhonePickedUp();
        void HandleExitAttempt();
        void TriggerLoop();
        void HandleCaught();
        void RestartGame();
    }
}
