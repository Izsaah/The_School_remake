namespace Thinh.Gameplay.Utils
{
    public static class GameplayConstants
    {
        public const float RespectGracePeriod = 2.0f;

        
        public const float MicVolumeThreshold = 0.2f;
        public const float MicAlertCooldown = 1.5f;
        public const int MicSampleWindow = 128;
        public const int MicSampleRate = 16000;
        public const int MicBufferLengthSec = 10;

        public const string WhisperModelPath = "Whisper/ggml-tiny.bin";
        public const float SpeechChunkSeconds = 0.5f;
        public const float SpeechVadThreshold = 0.02f;
        public const float SwearAlertCooldown = 1.5f;
        public const float WhisperStepSeconds = 1.2f;
        public const float WhisperKeepSeconds = 0.2f;
        public const float WhisperLengthSeconds = 6.0f;
    }
}
