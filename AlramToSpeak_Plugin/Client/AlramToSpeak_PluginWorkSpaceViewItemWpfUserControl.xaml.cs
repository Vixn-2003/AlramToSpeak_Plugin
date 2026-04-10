using System;
using VideoOS.Platform.Client;

namespace AlramToSpeak_Plugin.Client
{
    /// <summary>
    /// Interaction logic for AlramToSpeak_PluginWorkSpaceViewItemWpfUserControl.xaml
    /// </summary>
    public partial class AlramToSpeak_PluginWorkSpaceViewItemWpfUserControl : ViewItemWpfUserControl
    {
        public AlramToSpeak_PluginWorkSpaceViewItemWpfUserControl()
        {
            InitializeComponent();
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }

        /// <summary>
        /// Do not show the sliding toolbar!
        /// </summary>
        public override bool ShowToolbar
        {
            get { return false; }
        }

        private void ViewItemWpfUserControl_ClickEvent(object sender, EventArgs e)
        {
            FireClickEvent();
        }

        private void ViewItemWpfUserControl_DoubleClickEvent(object sender, EventArgs e)
        {
            FireDoubleClickEvent();
        }
    }
}
