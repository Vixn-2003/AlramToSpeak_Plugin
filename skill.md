# SKILL: Milestone Alarm → Human Readable Text (LLM + Rule Engine)

## 🎯 Goal
Chuyển đổi alarm raw từ Milestone thành câu dễ hiểu cho operator.

Example:
Raw:
Rule 17 triggered CAM-3

Output:
"Phát hiện chuyển động tại camera 3"

---

## 🧠 Architecture Overview

Milestone Event → Alarm Processor → Rule Engine → LLM (optional) → Output Text

---

## 🧩 Components

### 1. Milestone Integration Layer
- Sử dụng Milestone MIP SDK
- Subscribe event/alarm
- Extract:
  - RuleId
  - CameraName
  - EventType
  - Timestamp

---

### 2. Alarm DTO

```csharp
public class AlarmEvent
{
    public string RuleId { get; set; }
    public string CameraName { get; set; }
    public string EventType { get; set; }
    public DateTime Timestamp { get; set; }
}


3. Output DTO
public class AlarmResult
{
    public string RawText { get; set; }
    public string HumanReadableText { get; set; }
}

4. Rule Engine (Priority: HIGH)
Purpose:

Xử lý nhanh, không phụ thuộc AI
Example:
public class AlarmRuleEngine
{
    public string Process(AlarmEvent alarm)
    {
        if (alarm.RuleId == "17")
        {
            return $"Phát hiện chuyển động tại {alarm.CameraName}";
        }

        return null;
    }
}

5. LLM Adapter (Fallback)
Purpose:

Xử lý khi rule engine không match

Interface:
public interface ILLMService
{
    string ConvertToHumanText(string rawText);
}
6. Alarm Processor
public class AlarmProcessor
{
    private readonly AlarmRuleEngine _ruleEngine;
    private readonly ILLMService _llmService;

    public AlarmProcessor(AlarmRuleEngine ruleEngine, ILLMService llmService)
    {
        _ruleEngine = ruleEngine;
        _llmService = llmService;
    }

    public AlarmResult Process(AlarmEvent alarm)
    {
        string raw = $"{alarm.RuleId} triggered {alarm.CameraName}";

        string humanText = _ruleEngine.Process(alarm);

        if (string.IsNullOrEmpty(humanText))
        {
            humanText = _llmService.ConvertToHumanText(raw);
        }

        return new AlarmResult
        {
            RawText = raw,
            HumanReadableText = humanText
        };
    }
}
🔄 Flow
Step 1

Milestone trigger event

Step 2

Convert → AlarmEvent

Step 3

Run Rule Engine

Step 4

IF rule match:
→ return result

ELSE:
→ call LLM

Step 5

Return HumanReadableText

⚡ Optimization Strategy
1. Rule-first (MANDATORY)
80% alarm xử lý bằng rule
giảm cost + latency
2. LLM only fallback
chỉ gọi khi không match
3. Cache kết quả LLM
Dictionary<string, string>
⚠️ Guardrails
Không cho LLM tự tạo dữ liệu
Chỉ rewrite text
Max length: 20 words
Không thêm thông tin không có
