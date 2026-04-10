using VideoOS.Platform.Client;

namespace AlramToSpeak_Plugin.Client
{
    public class AlramToSpeak_PluginWorkSpaceViewItemManager : ViewItemManager
    {
        public AlramToSpeak_PluginWorkSpaceViewItemManager() : base("AlramToSpeak_PluginWorkSpaceViewItemManager")
        {
        }

        public override ViewItemWpfUserControl GenerateViewItemWpfUserControl()
        {
            return new AlramToSpeak_PluginWorkSpaceViewItemWpfUserControl();
        }
    }
}
