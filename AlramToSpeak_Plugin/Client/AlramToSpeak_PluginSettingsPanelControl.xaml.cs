using System.Windows;
using System.Windows.Controls;

namespace AlramToSpeak_Plugin.Client
{
    public partial class AlramToSpeak_PluginSettingsPanelControl : UserControl
    {
        private readonly AlramToSpeak_PluginSettingsPanelPlugin _plugin;
        private const string _propertyId = "aSettingId";
        public AlramToSpeak_PluginSettingsPanelControl(AlramToSpeak_PluginSettingsPanelPlugin plugin)
        {
            _plugin = plugin;

            InitializeComponent();

            _aSettingTextBox.Text = _plugin.GetProperty(_propertyId);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _plugin.SetProperty(_propertyId, _aSettingTextBox.Text);
            string errorMessage;
            if (!_plugin.TrySaveChanges(out errorMessage))
            {
                MessageBox.Show(errorMessage);
            }
        }
    }
}
