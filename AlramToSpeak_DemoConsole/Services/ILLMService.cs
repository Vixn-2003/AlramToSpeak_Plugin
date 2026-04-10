namespace AlramToSpeak.DemoConsole.Services
{
    public interface ILLMService
    {
        string ConvertToHumanText(string rawText);
    }
}
