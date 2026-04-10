using System;
using System.Collections.Generic;
using AlramToSpeak_Plugin.Models;

namespace AlramToSpeak_Plugin.Services
{
    public static class DemoAlarmFactory
    {
        public static List<AlarmEvent> Create()
        {
            return new List<AlarmEvent>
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
        }
    }
}
