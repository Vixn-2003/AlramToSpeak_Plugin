using AlramToSpeak.DemoConsole.Models;

namespace AlramToSpeak.DemoConsole.Services
{
    public class AlarmProcessor
    {
        private readonly AlarmRuleEngine _ruleEngine;
        private readonly ILLMService _llmService;

        public AlarmProcessor(AlarmRuleEngine ruleEngine, ILLMService llmService)
        {
            _ruleEngine = ruleEngine;
            _llmService = llmService;
        }

        public AlarmResult Process(AlarmEvent alarmEvent)
        {
            string vietnameseText = _ruleEngine.ConvertToVietnameseText(alarmEvent);
            if (!string.IsNullOrWhiteSpace(vietnameseText))
            {
                return new AlarmResult
                {
                    RawText = alarmEvent.RawText,
                    HumanReadableText = vietnameseText,
                    Source = "RuleEngine"
                };
            }

            return new AlarmResult
            {
                RawText = alarmEvent.RawText,
                HumanReadableText = _llmService.ConvertToHumanText(alarmEvent.RawText),
                Source = "LLM"
            };
        }
    }
}
