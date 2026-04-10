using VideoOS.Platform.Admin;

namespace AlramToSpeak_Plugin.Admin
{
    public partial class AlramToSpeak_PluginToolsOptionDialogUserControl : ToolsOptionsDialogUserControl
    {
        public AlramToSpeak_PluginToolsOptionDialogUserControl()
        {
            InitializeComponent();
        }

        public override void Init()
        {
        }

        public override void Close()
        {
        }

        public string MyPropValue
        {
            set { textBoxPropValue.Text = value ?? ""; }
            get { return textBoxPropValue.Text; }
        }
    }
}
