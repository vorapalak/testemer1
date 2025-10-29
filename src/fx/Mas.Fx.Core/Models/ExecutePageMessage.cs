using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Models
{
    public enum MessageType
    {
        LogMessage,
        ConfirmationPrompt,
        ChoicePrompt,
        HardwareStatus
    }

    public partial class ExecutePageMessage : ObservableObject
    {
        public MessageType Type { get; set; }
        public string Text { get; set; }
        public IReadOnlyList<string>? Choices { get; set; }
        [ObservableProperty]
        private string selectedChoice;
        public string[,]? Table { get; set; }
        public TaskCompletionSource<string?>? Completion { get; set; }
        public DateTime Timestamp { get; set;  }  // in UTC
        public ObservableCollection<string>? TargetLogs { get; set; }
        public WorkUnitExecutionContext? TargetWorkUnit { get; set; }

        public ExecutePageMessage() { }    // adding for unit test convenience

        private ExecutePageMessage(
            MessageType type,
            string text,
            ObservableCollection<string>? targetLogs = null,
            WorkUnitExecutionContext? targetWorkUnit = null,
            IReadOnlyList<string>? choices = null,
            string[,]? table = null,
            bool waitForResponse = false)
        {
            Type = type;
            Text = text;
            TargetLogs = targetLogs;
            TargetWorkUnit = targetWorkUnit;
            Choices = choices;
            Table = table;
            Timestamp = DateTime.UtcNow;

            if (waitForResponse)
                Completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

            if (type == MessageType.ChoicePrompt)
                SelectedChoice = Choices[0];             //TODO - validate!
        }

        public override string ToString() => $"{Timestamp:O}: {Text}";

        // factory methods

        public static ExecutePageMessage Log(string text, ObservableCollection<string> targetLogs, string[,]? table = null)
            => new(MessageType.LogMessage, text, targetLogs, null, null, table, waitForResponse: false);

        public static ExecutePageMessage Confirm(string text, WorkUnitExecutionContext? targetWorkUnit = null, string[,]? table = null)
            => new(MessageType.ConfirmationPrompt, text, null, targetWorkUnit, null, table, waitForResponse: true);

        public static ExecutePageMessage Choice(string text, IReadOnlyList<string> choices, WorkUnitExecutionContext? targetWorkUnit = null, string[,]? table = null)
            => new(MessageType.ChoicePrompt, text, null, targetWorkUnit, choices, table, waitForResponse: true);
    }
}
