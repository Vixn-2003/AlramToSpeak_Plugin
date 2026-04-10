using System;
using VideoOS.Platform.Client;
using VideoOS.Platform.UI.Controls;

namespace AlramToSpeak_Plugin.Client
{
    public class AlramToSpeak_PluginWorkSpaceViewItemPlugin : ViewItemPlugin
    {
        public AlramToSpeak_PluginWorkSpaceViewItemPlugin()
        {
        }

        public override Guid Id
        {
            get { return AlramToSpeak_PluginDefinition.AlramToSpeak_PluginWorkSpaceViewItemPluginId; }
        }

        public override VideoOSIconSourceBase IconSource { get => AlramToSpeak_PluginDefinition.PluginIcon; protected set => base.IconSource = value; }

        public override string Name
        {
            get { return "WorkSpace Plugin View Item"; }
        }

        public override bool HideSetupItem
        {
            get
            {
                return false;
            }
        }

        public override ViewItemManager GenerateViewItemManager()
        {
            return new AlramToSpeak_PluginWorkSpaceViewItemManager();
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }


    }
}
