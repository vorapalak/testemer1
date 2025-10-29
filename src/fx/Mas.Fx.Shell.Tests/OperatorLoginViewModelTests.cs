using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;   // ✅ for NotificationMessage
using Mas.Fx.Core.Models;
using Mas.Fx.Shell.ViewModels;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace Mas.Fx.Shell.Tests.ViewModels
{
    public class OperatorLoginViewModelTests
    {
        public OperatorLoginViewModelTests()
        {
            // reset messenger between tests to avoid cross-talk
            WeakReferenceMessenger.Default.Reset();
        }

        [Fact]
        public void Constructor_ShouldInitializeWithNormalState()
        {
            var vm = new OperatorLoginViewModel();

            Assert.Equal("Normal", vm.TextBoxVisualState);
            Assert.False(vm.IsInValid);
            Assert.Equal(string.Empty, vm.ErrorMessage);
        }

        [Fact]
        public async Task ValidateInput_ShouldMarkInvalid_WhenOperatorIdIsEmpty()
        {
            var vm = new OperatorLoginViewModel();
            vm.OperatorId = "";

            var changedProps = new List<string>();
            vm.PropertyChanged += (_, e) => changedProps.Add(e.PropertyName!);

            var validateMethod = typeof(OperatorLoginViewModel)
                .GetMethod("ValidateInput", BindingFlags.NonPublic | BindingFlags.Instance);
            var task = (Task)validateMethod.Invoke(vm, null);
            await task;

            Assert.True(vm.IsInValid);
            Assert.Equal("Error", vm.TextBoxVisualState);
            Assert.Equal("Invalid employee ID. Please re-enter and try again.", vm.ErrorMessage);
            Assert.Null(vm.Model.SelectedOperatorId);

            Assert.Contains(nameof(OperatorLoginViewModel.IsInValid), changedProps);
            Assert.Contains(nameof(OperatorLoginViewModel.ErrorMessage), changedProps);
            Assert.Contains(nameof(OperatorLoginViewModel.TextBoxVisualState), changedProps);
        }

        [Fact]
        public void ValidateInput_ShouldMarkValid_WhenOperatorIdIsProvided()
        {
            var vm = new OperatorLoginViewModel();
            vm.Model.ValidOperatorIds = new List<string>() { "12345", "345" };
            vm.OperatorId = "345"; // valid

            var validateMethod = typeof(OperatorLoginViewModel)
                .GetMethod("ValidateInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            validateMethod.Invoke(vm, null);

            Assert.False(vm.IsInValid);
            Assert.Equal("Normal", vm.TextBoxVisualState);
            Assert.Equal(string.Empty, vm.ErrorMessage);
        }

        [Fact]
        public async Task ProceedCommand_ShouldNotSendMessage_WhenInvalid()
        {
            var vm = new OperatorLoginViewModel();
            vm.Model.ValidOperatorIds = new List<string>() { "12345", "345" };
            vm.OperatorId = "3415"; // invalid

            bool messageReceived = false;
            WeakReferenceMessenger.Default.Register<NotificationMessage>(this, (_, msg) =>
            {
                messageReceived = true;
            });

            await vm.ProceedCommand.ExecuteAsync(null);

            Assert.True(vm.IsInValid);
            Assert.False(messageReceived);
        }

        [Fact]
        public async Task ProceedCommand_ShouldSendMessage_WhenValid()
        {
            var vm = new OperatorLoginViewModel();
            vm.Model.ValidOperatorIds = new List<string>() { "12345", "345" };
            vm.OperatorId = "345";// valid

            NotificationMessage? received = null;
            WeakReferenceMessenger.Default.Register<NotificationMessage>(this, (_, msg) =>
            {
                received = msg;
            });

            await vm.ProceedCommand.ExecuteAsync(null);

            Assert.False(vm.IsInValid);
            Assert.NotNull(received);

            var header = (MessageHeader)received.Value;
            Assert.Equal("Operator Login", header.EventName);
            Assert.False(header.IsPrevClick);
        }
    }
}
