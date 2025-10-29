using Mas.Common.DllWrap;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mas.Logging.Poc.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class NicDaqPage : Page
    {
        private nint _taskHandle;
        public NicDaqPage()
        {
            InitializeComponent();
        }

        private void ResetDeviceButton_Click(object sender, RoutedEventArgs e)
        {
            //var deviceName = DeviceNameTextBox.Text;

            //if (string.IsNullOrWhiteSpace(deviceName))
            //{
            //    // Show an error message or handle the case where the channel name is empty
            //    deviceName = "cDAQ1Mod1/port0/line0:3";
            //}
            ////NIcWrapper.ResetDevice(deviceName);

            Switch0.IsOn = false;
            Switch1.IsOn = false;
            Switch2.IsOn = false;
            Switch3.IsOn = false;
            Switch4.IsOn = false;
            Switch5.IsOn = false;
            Switch6.IsOn = false;
            Switch7.IsOn = false;
        }

        private void StartTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var taskName = TaskNameTextBox.Text;
            if (string.IsNullOrWhiteSpace(taskName))
            {
                taskName = "ConfigureNI9482";
            }

            var deviceName = DeviceNameTextBox.Text;

            if (string.IsNullOrWhiteSpace(deviceName))
            {
                deviceName = "cDAQ1Mod1/port0/line0:3";
            }

            var byteArray = new List<byte>
            {
                ConvertDoubleToByte(Switch0.IsOn),
                ConvertDoubleToByte(Switch1.IsOn),
                ConvertDoubleToByte(Switch2.IsOn),
                ConvertDoubleToByte(Switch3.IsOn),
                ConvertDoubleToByte(Switch4.IsOn),
                ConvertDoubleToByte(Switch5.IsOn),
                ConvertDoubleToByte(Switch6.IsOn),
                ConvertDoubleToByte(Switch7.IsOn)
            };
            

            var autoStart = true;

            var timeout = 10.0;

            _taskHandle = NIcWrapper.CreateTask(taskName);

            if (_taskHandle == System.IntPtr.Zero)
            {
                // Handle the error case where the task creation failed
                return;
            }

            _taskHandle.CreateChannel(deviceName, "", 0);
            _taskHandle.StartTask();
            _taskHandle.WriteDigitalLines(1, autoStart, timeout, true, byteArray.ToArray());

            StartTaskButton.IsEnabled = false;
            StopTaskButton.IsEnabled = true;
        }

        private void StopTaskButton_Click(object sender, RoutedEventArgs e)
        {
            _taskHandle.StopTask();
            _taskHandle.ClearTask();
            StartTaskButton.IsEnabled = true;
            StopTaskButton.IsEnabled = false;
        }

        private static byte ConvertDoubleToByte(bool value)
        {
            // Convert a double value to a byte
            // Ensure the value is within the byte range (0-255)
            return Convert.ToByte(value ? 1 : 0);
        }
    }
}
