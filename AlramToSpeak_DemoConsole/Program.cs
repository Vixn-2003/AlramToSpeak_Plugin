using System;
using System.Collections.Generic;
using AlramToSpeak.DemoConsole.Models;
using AlramToSpeak.DemoConsole.Services;

namespace AlramToSpeak.DemoConsole
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            AlarmRuleEngine ruleEngine = new AlarmRuleEngine();
            ILLMService llmService = new FakeLLMService();
            AlarmProcessor processor = new AlarmProcessor(ruleEngine, llmService);

            List<AlarmEvent> demoAlarms = new List<AlarmEvent>
            {
                new AlarmEvent
                {
                    RuleId = 17,
                    CameraName = "CAM-3",
                    EventType = "Triggered",
                    Timestamp = DateTime.Now,
                    RawText = "Rule 17 triggered CAM-3"
                },
                new AlarmEvent
                {
                    RuleId = 99,
                    CameraName = "CAM-1",
                    EventType = "Triggered",
                    Timestamp = DateTime.Now,
                    RawText = "Rule 99 triggered CAM-1"
                },
                new AlarmEvent
                {
                    RuleId = 45,
                    CameraName = "CAM-8",
                    EventType = "Triggered",
                    Timestamp = DateTime.Now,
                    RawText = "Rule 45 triggered CAM-8"
                }
            };

            foreach (AlarmEvent alarmEvent in demoAlarms)
            {
                AlarmResult result = processor.Process(alarmEvent);
                PrintResult(result);
            }
        }

        private static void PrintResult(AlarmResult result)
        {
            Console.WriteLine("Raw text: " + result.RawText);
            Console.WriteLine("Human readable text: " + result.HumanReadableText);
            Console.WriteLine("Source used: " + result.Source);
            Console.WriteLine(new string('-', 50));
        }
    }
}
