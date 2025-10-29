using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mas.Fx.Core.Models
{
    public class NotificationMessage : ValueChangedMessage<MessageHeader>
    {
        public NotificationMessage(MessageHeader value) : base(value)
        {
        }
    }
    public class MessageHeader
    {
        public string NextBtnContent { get; set; }
        public string EventName { get; set; }
        public bool? IsPrevClick { get; set; }
    }

    public class NextPrevExecuteMessage : ValueChangedMessage<bool>
    {
        public NextPrevExecuteMessage(bool value) : base(value)
        {
        }
    }

    public class NextContentMessage : ValueChangedMessage<string>
    {
        public NextContentMessage(string value) : base(value)
        {
        }
    }

    public class EditStepLoaded : ValueChangedMessage<string>
    {
        public EditStepLoaded(string value) : base(value)
        {
        }
    }

    public class SelectProcessMessage : ValueChangedMessage<MessageData>
    {
        public SelectProcessMessage(MessageData value) : base(value)
        {
        }
    }
    public class MessageData
    {
        public int ProcessId { get; set; }
    }
}
