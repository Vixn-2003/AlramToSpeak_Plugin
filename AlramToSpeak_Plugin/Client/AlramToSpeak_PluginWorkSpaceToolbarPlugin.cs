using System;
using System.Collections.Generic;
using VideoOS.Platform;
using VideoOS.Platform.Client;

namespace AlramToSpeak_Plugin.Client
{
    internal class AlramToSpeak_PluginWorkSpaceToolbarPluginInstance : WorkSpaceToolbarPluginInstance
    {
        private Item _window;

        public AlramToSpeak_PluginWorkSpaceToolbarPluginInstance()
        {
        }

        public override void Init(Item window)
        {
            _window = window;

            Title = "AlramToSpeak_Plugin";
        }

        public override void Activate()
        {
            // Here you should put whatever action that should be executed when the toolbar button is pressed
        }

        public override void Close()
        {
        }

    }

    internal class AlramToSpeak_PluginWorkSpaceToolbarPlugin : WorkSpaceToolbarPlugin
    {
        public AlramToSpeak_PluginWorkSpaceToolbarPlugin()
        {
        }

        public override Guid Id
        {
            get { return AlramToSpeak_PluginDefinition.AlramToSpeak_PluginWorkSpaceToolbarPluginId; }
        }

        public override string Name
        {
            get { return "AlramToSpeak_Plugin"; }
        }

        public override void Init()
        {
            // TODO: remove below check when AlramToSpeak_PluginDefinition.AlramToSpeak_PluginWorkSpaceToolbarPluginId has been replaced with proper GUID
            if (Id == new Guid("22222222-2222-2222-2222-222222222222"))
            {
                System.Windows.MessageBox.Show("Default GUID has not been replaced for AlramToSpeak_PluginWorkSpaceToolbarPluginId!");
            }

            WorkSpaceToolbarPlaceDefinition.WorkSpaceIds = new List<Guid>() { ClientControl.LiveBuildInWorkSpaceId, ClientControl.PlaybackBuildInWorkSpaceId, AlramToSpeak_PluginDefinition.AlramToSpeak_PluginWorkSpacePluginId };
            WorkSpaceToolbarPlaceDefinition.WorkSpaceStates = new List<WorkSpaceState>() { WorkSpaceState.Normal };
        }

        public override void Close()
        {
        }

        public override WorkSpaceToolbarPluginInstance GenerateWorkSpaceToolbarPluginInstance()
        {
            return new AlramToSpeak_PluginWorkSpaceToolbarPluginInstance();
        }
    }
}
