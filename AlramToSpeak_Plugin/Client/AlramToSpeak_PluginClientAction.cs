using System;
using System.Windows;
using System.Windows.Media.Imaging;
using VideoOS.Platform.Client;
using VideoOS.Platform.UI.Controls;

namespace AlramToSpeak_Plugin.Client
{
    public class AlramToSpeak_PluginClientAction : ClientAction
    {
        public override Guid Id
        {
            get => AlramToSpeak_PluginDefinition.AlramToSpeak_PluginClientActionId;
        }

        public override string Name
        {
            get => "AlramToSpeak_Plugin Client Action"; //Note that the action name should be localized (unless it contains a name of an Item or similar).
        }

        public override VideoOSIconSourceBase Icon
        {
            get => AlramToSpeak_PluginDefinition.PluginIcon;
        }

        public override void Init()
        {
            // TODO: remove below check when AlramToSpeak_PluginDefinition.AlramToSpeak_PluginClientActionId has been replaced with proper GUID
            if (Id == new Guid("55555555-5555-5555-5555-555555555550"))
            {
                System.Windows.MessageBox.Show("Default GUID has not been replaced for AlramToSpeak_PluginClientActionId!");
            }
        }

        public override void Close()
        {
        }

        public override void Activated()
        {
            MessageBox.Show("AlramToSpeak_Plugin Client Action activated.");
        }
    }
}