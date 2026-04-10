using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using VideoOS.Platform;

namespace AlramToSpeak_Plugin.Services
{
    public class OpenAiLlmService : ILLMService
    {
        private const string DefaultModel = "gpt-4o-2024-08-06";
        private const string Endpoint = "https://api.openai.com/v1/responses";

        private readonly string _apiKey;
        private readonly string _model;
        private readonly ILLMService _fallbackService;

        public OpenAiLlmService(string apiKey, string model, ILLMService fallbackService)
        {
            _apiKey = apiKey;
            _model = string.IsNullOrWhiteSpace(model) ? DefaultModel : model;
            _fallbackService = fallbackService;
        }

        public string ConvertToHumanText(string rawText)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                Log(false, "OpenAI API key is missing. Falling back to FakeLLMService.");
                return Fallback(rawText);
            }

            AlarmInputPayload inputPayload = BuildAlarmInputPayload(rawText);

            try
            {
                string requestBody = BuildRequestBody(inputPayload);
                string responseJson = PostJson(requestBody);
                string outputJson = ExtractOutputText(responseJson);

                if (string.IsNullOrWhiteSpace(outputJson))
                {
                    Log(false, "OpenAI response did not contain output_text. Falling back to FakeLLMService.");
                    return Fallback(rawText);
                }

                OpenAiAlarmResponse parsedResponse = ParseStructuredOutput(outputJson);
                if (parsedResponse == null)
                {
                    Log(false, "OpenAI returned invalid JSON structure. Falling back to FakeLLMService.");
                    return Fallback(rawText);
                }

                if (!IsAcceptedResponse(inputPayload, parsedResponse))
                {
                    Log(
                        true,
                        string.Format(
                            "OpenAI response rejected by post-validation. RawText={0}; Output={1}",
                            rawText,
                            outputJson));
                    return Fallback(rawText);
                }

                return parsedResponse.HumanReadableText.Trim();
            }
            catch (WebException ex)
            {
                string errorBody = ReadErrorBody(ex);
                Log(true, "OpenAI request failed. " + errorBody, ex);
                return Fallback(rawText);
            }
            catch (Exception ex)
            {
                Log(true, "Unexpected OpenAI processing error. Falling back to FakeLLMService.", ex);
                return Fallback(rawText);
            }
        }

        private AlarmInputPayload BuildAlarmInputPayload(string rawText)
        {
            AlarmInputPayload payload = new AlarmInputPayload();
            payload.RawText = rawText ?? string.Empty;
            payload.RuleId = ExtractRuleId(rawText);
            payload.CameraCode = ExtractCameraCode(rawText);
            payload.CameraNumber = ExtractCameraNumber(payload.CameraCode);
            payload.EventKeyword = ExtractEventKeyword(rawText);
            return payload;
        }

        private int? ExtractRuleId(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return null;
            }

            Match match = Regex.Match(rawText, @"Rule\s+(?<id>\d+)", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                return null;
            }

            int ruleId;
            if (int.TryParse(match.Groups["id"].Value, out ruleId))
            {
                return ruleId;
            }

            return null;
        }

        private string ExtractCameraCode(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return null;
            }

            Match match = Regex.Match(rawText, @"CAM-\d+", RegexOptions.IgnoreCase);
            return match.Success ? match.Value.ToUpperInvariant() : null;
        }

        private string ExtractCameraNumber(string cameraCode)
        {
            if (string.IsNullOrWhiteSpace(cameraCode))
            {
                return null;
            }

            Match match = Regex.Match(cameraCode, @"CAM-(\d+)", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : null;
        }

        private string ExtractEventKeyword(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                return null;
            }

            string lowered = rawText.ToLowerInvariant();
            if (lowered.Contains("triggered"))
            {
                return "triggered";
            }

            if (lowered.Contains("motion"))
            {
                return "motion";
            }

            if (lowered.Contains("intrusion"))
            {
                return "intrusion";
            }

            if (lowered.Contains("alarm"))
            {
                return "alarm";
            }

            return "unknown";
        }

        private string BuildRequestBody(AlarmInputPayload inputPayload)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            Dictionary<string, object> format = new Dictionary<string, object>
            {
                { "type", "json_schema" },
                { "name", "alarm_easy_text" },
                { "strict", true },
                {
                    "schema",
                    new Dictionary<string, object>
                    {
                        { "type", "object" },
                        {
                            "properties",
                            new Dictionary<string, object>
                            {
                                { "human_readable_text", new Dictionary<string, object> { { "type", "string" } } },
                                { "normalized_camera", new Dictionary<string, object> { { "type", "string" } } },
                                { "contains_only_input_facts", new Dictionary<string, object> { { "type", "boolean" } } }
                            }
                        },
                        {
                            "required",
                            new object[]
                            {
                                "human_readable_text",
                                "normalized_camera",
                                "contains_only_input_facts"
                            }
                        },
                        { "additionalProperties", false }
                    }
                }
            };

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "model", _model },
                { "instructions", BuildSystemInstructions() },
                { "input", BuildInputText(inputPayload, serializer) },
                { "max_output_tokens", 120 },
                { "text", new Dictionary<string, object> { { "format", format } } }
            };

            return serializer.Serialize(payload);
        }

        private string BuildSystemInstructions()
        {
            return string.Join("\n", new[]
            {
                "You are a domain converter for Milestone alarm events.",
                "You must produce JSON only.",
                "Your job is to rewrite alarm text into one short Vietnamese sentence for operators.",
                "Do not invent causes, objects, people, threats, locations, or event types that are not explicitly present in the input JSON.",
                "If the event meaning is unclear, use a generic safe sentence such as 'Cảnh báo được kích hoạt tại camera 8' or 'Cảnh báo được kích hoạt'.",
                "If camera_code is CAM-3 then normalized_camera must be 'camera 3'.",
                "human_readable_text must be a single short Vietnamese sentence, suitable for TTS, no markdown, no explanation.",
                "contains_only_input_facts must be true only if the sentence uses no facts beyond the input JSON.",
                "Never mention the rule id in the output sentence unless it is already required by the input semantics, which it is not in this task."
            });
        }

        private string BuildInputText(AlarmInputPayload inputPayload, JavaScriptSerializer serializer)
        {
            Dictionary<string, object> inputObject = new Dictionary<string, object>
            {
                { "task", "convert_alarm_to_easy_vietnamese_text" },
                { "constraints", new object[]
                    {
                        "Return JSON only.",
                        "Use one Vietnamese sentence.",
                        "Keep it short and TTS-friendly.",
                        "Do not add facts not present in the input."
                    }
                },
                {
                    "alarm",
                    new Dictionary<string, object>
                    {
                        { "raw_text", inputPayload.RawText },
                        { "rule_id", inputPayload.RuleId.HasValue ? (object)inputPayload.RuleId.Value : null },
                        { "camera_code", inputPayload.CameraCode },
                        { "camera_number", inputPayload.CameraNumber },
                        { "event_keyword", inputPayload.EventKeyword }
                    }
                }
            };

            return serializer.Serialize(inputObject);
        }

        private string PostJson(string requestBody)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Endpoint);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Timeout = 15000;
            request.ReadWriteTimeout = 15000;
            request.Headers["Authorization"] = "Bearer " + _apiKey;

            byte[] bodyBytes = Encoding.UTF8.GetBytes(requestBody);
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(bodyBytes, 0, bodyBytes.Length);
            }

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                return reader.ReadToEnd();
            }
        }

        private string ExtractOutputText(string responseJson)
        {
            if (string.IsNullOrWhiteSpace(responseJson))
            {
                return null;
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> response = serializer.Deserialize<Dictionary<string, object>>(responseJson);

            object outputText;
            if (response != null && response.TryGetValue("output_text", out outputText))
            {
                return outputText as string;
            }

            return null;
        }

        private OpenAiAlarmResponse ParseStructuredOutput(string outputJson)
        {
            if (string.IsNullOrWhiteSpace(outputJson))
            {
                return null;
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(outputJson);
            if (data == null)
            {
                return null;
            }

            object humanReadableText;
            object normalizedCamera;
            object containsOnlyInputFacts;

            if (!data.TryGetValue("human_readable_text", out humanReadableText))
            {
                return null;
            }

            if (!data.TryGetValue("normalized_camera", out normalizedCamera))
            {
                return null;
            }

            if (!data.TryGetValue("contains_only_input_facts", out containsOnlyInputFacts))
            {
                return null;
            }

            return new OpenAiAlarmResponse
            {
                HumanReadableText = humanReadableText as string,
                NormalizedCamera = normalizedCamera as string,
                ContainsOnlyInputFacts = containsOnlyInputFacts is bool && (bool)containsOnlyInputFacts
            };
        }

        private bool IsAcceptedResponse(AlarmInputPayload inputPayload, OpenAiAlarmResponse response)
        {
            if (response == null)
            {
                return false;
            }

            if (!response.ContainsOnlyInputFacts)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(response.HumanReadableText))
            {
                return false;
            }

            string text = response.HumanReadableText.Trim();
            if (text.Length > 120)
            {
                return false;
            }

            if (text.Contains("\r") || text.Contains("\n"))
            {
                return false;
            }

            if (ContainsSuspiciousTerms(text))
            {
                return false;
            }

            if (!ValidateCamera(inputPayload, response, text))
            {
                return false;
            }

            if (!ValidateNumbers(inputPayload, text))
            {
                return false;
            }

            return true;
        }

        private bool ValidateCamera(AlarmInputPayload inputPayload, OpenAiAlarmResponse response, string text)
        {
            string expectedCamera = string.IsNullOrWhiteSpace(inputPayload.CameraNumber)
                ? null
                : "camera " + inputPayload.CameraNumber;

            if (expectedCamera == null)
            {
                if (Regex.IsMatch(text, @"camera\s+\d+", RegexOptions.IgnoreCase))
                {
                    return false;
                }

                return true;
            }

            if (!string.Equals(response.NormalizedCamera, expectedCamera, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return text.IndexOf(expectedCamera, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool ValidateNumbers(AlarmInputPayload inputPayload, string text)
        {
            MatchCollection matches = Regex.Matches(text, @"\d+");
            if (matches.Count == 0)
            {
                return true;
            }

            HashSet<string> allowedNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(inputPayload.CameraNumber))
            {
                allowedNumbers.Add(inputPayload.CameraNumber);
            }

            foreach (Match match in matches)
            {
                if (!allowedNumbers.Contains(match.Value))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ContainsSuspiciousTerms(string text)
        {
            string lowered = text.ToLowerInvariant();
            string[] suspiciousTerms = new[]
            {
                "người",
                "xe",
                "cháy",
                "khói",
                "vũ khí",
                "đột nhập",
                "xâm nhập",
                "té ngã",
                "âm thanh",
                "biển số"
            };

            foreach (string term in suspiciousTerms)
            {
                if (lowered.Contains(term))
                {
                    return true;
                }
            }

            return false;
        }

        private string Fallback(string rawText)
        {
            if (_fallbackService == null)
            {
                return rawText;
            }

            return _fallbackService.ConvertToHumanText(rawText);
        }

        private string ReadErrorBody(WebException ex)
        {
            if (ex == null || ex.Response == null)
            {
                return "No response body.";
            }

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)ex.Response)
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch
            {
                return "Unable to read error response.";
            }
        }

        private void Log(bool error, string message, Exception exception = null)
        {
            try
            {
                if (exception == null)
                {
                    EnvironmentManager.Instance.Log(error, "AlramToSpeak_Plugin OpenAI", message);
                }
                else
                {
                    EnvironmentManager.Instance.Log(
                        error,
                        "AlramToSpeak_Plugin OpenAI",
                        "{0} Exception: {1}",
                        new object[] { message, exception });
                }
            }
            catch
            {
            }
        }

        private class AlarmInputPayload
        {
            public string RawText { get; set; }

            public int? RuleId { get; set; }

            public string CameraCode { get; set; }

            public string CameraNumber { get; set; }

            public string EventKeyword { get; set; }
        }

        private class OpenAiAlarmResponse
        {
            public string HumanReadableText { get; set; }

            public string NormalizedCamera { get; set; }

            public bool ContainsOnlyInputFacts { get; set; }
        }
    }
}
