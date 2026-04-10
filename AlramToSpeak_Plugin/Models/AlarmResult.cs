namespace AlramToSpeak_Plugin.Models
{
    public class AlarmResult
    {
        public string RawText { get; set; }

        public string HumanReadableText { get; set; }

        public string Source { get; set; }

        public override string ToString()
        {
            return string.Format(
                "Raw: {0}{3}Text: {1}{3}Source: {2}",
                RawText,
                HumanReadableText,
                Source,
                System.Environment.NewLine);
        }
    }
}
