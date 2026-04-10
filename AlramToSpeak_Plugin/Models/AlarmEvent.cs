using System;

namespace AlramToSpeak_Plugin.Models
{
    public class AlarmEvent
    {
        public int RuleId { get; set; }

        public string CameraName { get; set; }

        public string EventType { get; set; }

        public DateTime Timestamp { get; set; }

        public string RawText { get; set; }
    }
}
