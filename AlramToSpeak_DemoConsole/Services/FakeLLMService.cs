using System.Text.RegularExpressions;

namespace AlramToSpeak.DemoConsole.Services
{
    public class FakeLLMService : ILLMService
    {
        public string ConvertToHumanText(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return "Cảnh báo được kích hoạt từ hệ thống Milestone";
            }

            string camera = ExtractCameraName(rawText);
            if (!string.IsNullOrWhiteSpace(camera))
            {
                return string.Format("Cảnh báo được kích hoạt tại {0}", camera);
            }

            return "Cảnh báo được kích hoạt từ hệ thống Milestone";
        }

        private string ExtractCameraName(string rawText)
        {
            Match match = Regex.Match(rawText, @"CAM-(\d+)", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                return null;
            }

            return "camera " + match.Groups[1].Value;
        }
    }
}
