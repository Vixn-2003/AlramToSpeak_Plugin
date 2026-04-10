using System.Text.RegularExpressions;
using AlramToSpeak.DemoConsole.Models;

namespace AlramToSpeak.DemoConsole.Services
{
    public class AlarmRuleEngine
    {
        public string ConvertToVietnameseText(AlarmEvent alarmEvent)
        {
            if (alarmEvent == null)
            {
                return null;
            }

            string camera = NormalizeCameraName(alarmEvent.CameraName, alarmEvent.RawText);

            switch (alarmEvent.RuleId)
            {
                case 17:
                    return string.Format("Phát hiện chuyển động tại {0}", camera);
                case 99:
                    return string.Format("Cảnh báo xâm nhập tại {0}", camera);
                default:
                    return null;
            }
        }

        private string NormalizeCameraName(string cameraName, string rawText)
        {
            if (!string.IsNullOrWhiteSpace(cameraName))
            {
                return ToVietnameseCameraName(cameraName);
            }

            string extractedCamera = ExtractCameraCode(rawText);
            if (!string.IsNullOrWhiteSpace(extractedCamera))
            {
                return ToVietnameseCameraName(extractedCamera);
            }

            return "camera không xác định";
        }

        private string ExtractCameraCode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            Match match = Regex.Match(text, @"CAM-(\d+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Value : null;
        }

        private string ToVietnameseCameraName(string cameraName)
        {
            if (string.IsNullOrWhiteSpace(cameraName))
            {
                return "camera không xác định";
            }

            Match match = Regex.Match(cameraName, @"CAM-(\d+)", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return "camera " + match.Groups[1].Value;
            }

            return cameraName;
        }
    }
}
