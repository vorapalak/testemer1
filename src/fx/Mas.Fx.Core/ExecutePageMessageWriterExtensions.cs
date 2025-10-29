using Mas.Fx.Core.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Mas.Fx.Core
{
    public static class ExecutePageMessageWriterExtensions
    {
        // ----- LOG HELPERS -----

        // log to a specific work unit's logs
        public static async Task LogAsync(
            this ChannelWriter<ExecutePageMessage> writer,
            ObservableCollection<string> logs,
            string text,
            string[,]? table = null,
            CancellationToken ct = default)
            {
                var msg = ExecutePageMessage.Log(text, logs, table);
                await writer.WriteAsync(msg, ct).ConfigureAwait(false);
            }


        // ----- CONFIRM HELPERS (BLOCK UNTIL OPERATOR RESPONDS) -----

        // work-unit confirm; blocks until operator confirms
        public static async Task ConfirmAsync(
            this ChannelWriter<ExecutePageMessage> writer,
            WorkUnitExecutionContext wu,
            string text,
            string[,]? table = null,
            CancellationToken ct = default)
        {
            var msg = ExecutePageMessage.Confirm(text, wu, table);
            await writer.WriteAsync(msg, ct).ConfigureAwait(false);
            // block until operator confirms via UI (Confirm* command calls TrySetResult)
            await msg.Completion!.Task.ConfigureAwait(false);
        }

        // resource-level confirm (no specific work unit); blocks until operator confirms
        public static async Task ConfirmResourceAsync(
            this ChannelWriter<ExecutePageMessage> writer,
            string text,
            string[,]? table = null,
            CancellationToken ct = default)
        {
            var msg = ExecutePageMessage.Confirm(text, targetWorkUnit: null, table);
            await writer.WriteAsync(msg, ct).ConfigureAwait(false);
            await msg.Completion!.Task.ConfigureAwait(false);
        }

        // ----- CHOICE HELPERS (BLOCK UNTIL OPERATOR RESPONDS) -----

        // work-unit choice prompt; blocks until operator chooses
        public static async Task<string?> ChoiceAsync(
            this ChannelWriter<ExecutePageMessage> writer,
            WorkUnitExecutionContext wu,
            string text,
            IReadOnlyList<string> choices,
            string[,]? table = null,
            CancellationToken ct = default)
        {
            var msg = ExecutePageMessage.Choice(text, choices, wu, table);
            await writer.WriteAsync(msg, ct).ConfigureAwait(false);
            return await msg.Completion!.Task.ConfigureAwait(false);
        }

        // resource-level choice prompt; blocks until operator chooses
        public static async Task<string?> ChoiceResourceAsync(
            this ChannelWriter<ExecutePageMessage> writer,
            string text,
            IReadOnlyList<string> choices,
            string[,]? table = null,
            CancellationToken ct = default)
        {
            var msg = ExecutePageMessage.Choice(text, choices, targetWorkUnit: null, table);
            await writer.WriteAsync(msg, ct).ConfigureAwait(false);
            return await msg.Completion!.Task.ConfigureAwait(false);
        }
    }
}
