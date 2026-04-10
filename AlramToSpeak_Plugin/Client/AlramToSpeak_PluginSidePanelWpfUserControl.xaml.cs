using System;
using System.Collections.Generic;
using System.Windows;
using AlramToSpeak_Plugin.Models;
using AlramToSpeak_Plugin.Services;
using VideoOS.Platform.Client;

namespace AlramToSpeak_Plugin.Client
{
    public partial class AlramToSpeak_PluginSidePanelWpfUserControl : SidePanelWpfUserControl
    {
        private readonly AlarmProcessor _alarmProcessor;

        public AlramToSpeak_PluginSidePanelWpfUserControl()
        {
            _alarmProcessor = new AlarmProcessor(new AlarmRuleEngine(), LlmServiceFactory.Create());
            InitializeComponent();
        }

        public override void Init()
        {
            ResultsListBox.Items.Clear();
        }

        public override void Close()
        {
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            AlarmEvent alarmEvent = BuildAlarmEventFromInput();
            AlarmResult result = _alarmProcessor.Process(alarmEvent);

            ResultsListBox.Items.Insert(0, result);
        }

        private void LoadDemoButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDemoResults();
        }

        private AlarmEvent BuildAlarmEventFromInput()
        {
            int ruleId;
            if (!int.TryParse(RuleIdTextBox.Text, out ruleId))
            {
                ruleId = 0;
            }

            return new AlarmEvent
            {
                RuleId = ruleId,
                CameraName = CameraNameTextBox.Text,
                EventType = "Triggered",
                Timestamp = DateTime.Now,
                RawText = RawAlarmTextBox.Text
            };
        }

        private void LoadDemoResults()
        {
            List<AlarmEvent> demoAlarms = DemoAlarmFactory.Create();

            ResultsListBox.Items.Clear();
            foreach (AlarmEvent alarmEvent in demoAlarms)
            {
                try
                {
                    ResultsListBox.Items.Add(_alarmProcessor.Process(alarmEvent));
                }
                catch (Exception ex)
                {
                    ResultsListBox.Items.Add("Load demo failed: " + ex.Message);
                }
            }
        }
    }
}
