using System;

namespace AlramToSpeak_Plugin.Services
{
    public static class LlmServiceFactory
    {
        public static ILLMService Create()
        {
            string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            string model = Environment.GetEnvironmentVariable("ALRAM_TO_SPEAK_OPENAI_MODEL");

            return new OpenAiLlmService(apiKey, model, new FakeLLMService());
        }
    }
}
