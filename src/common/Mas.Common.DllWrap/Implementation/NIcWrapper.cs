using Mas.Common.DllWrap.Exceptions;
using Mas.Common.DllWrap.Interfaces;
using System.Runtime.InteropServices;

namespace Mas.Common.DllWrap.Implementation;

/// <summary>
/// Wrapper class for unmanaged NIAUI.dll
/// </summary>
public class NIcWrapper : INIcWrapper
{
    private const string DllName = "nicaiu.dll"; // Ensure matches the actual DLL name
    private nint _handle;

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxCreateTask(string taskName, out nint taskHandle);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxStartTask(nint taskHandle);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxStopTask(nint taskHandle);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxClearTask(nint taskHandle);

    // call DAQmxCreateDOChan
    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxCreateDOChan(
        nint taskHandle,
        string lines,
        string nameToAssignToLines,
        int lineGrouping
    );

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall, EntryPoint = "DAQmxWriteDigitalLines")]
    private static extern int DAQmxWriteDigitalLines(
        nint taskHandle,
        int numSampsPerChan,
        [MarshalAs(UnmanagedType.U1)] bool autoStart,
        double timeout,
        [MarshalAs(UnmanagedType.U1)] bool dataLayout,
        [In] byte[] writeArray,
        out int sampsPerChanWritten,
        nint reserved  // Pass IntPtr.Zero for null pointer
    );

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int DAQmxResetDevice(string deviceName);

    // Other existing P/Invoke signatures...

    public nint CreateTask(string taskName)
    {
        nint taskHandle;
        int status = DAQmxCreateTask(taskName, out taskHandle);
        if (status != 0)
        {
            throw new NIcDaqException($"Error creating task: {status}");
        }
        _handle = taskHandle;
        return taskHandle;
    }

    public void CreateChannel(string switchName, string ansiString, int lineGrouping)
    {
        var status = DAQmxCreateDOChan(_handle, switchName, ansiString, lineGrouping);
        if (status != 0)
        {
            throw new NIcDaqException($"Error while creating channal for swtich {switchName}");
        }
    }

    public int WriteDigitalLines(int numberSampsPerChannel, bool autoStart, double timeout, bool dataLayout, IEnumerable<byte> writeArray)
    {
        int numbersampsPerChannelWritten;
        nint reserved = nint.Zero; // Use false for reserved parameter
        var status = DAQmxWriteDigitalLines(_handle, numberSampsPerChannel, autoStart, timeout, dataLayout, [.. writeArray], out numbersampsPerChannelWritten, reserved);
        if (status != 0)
        {
            throw new NIcDaqException($"Error {nameof(WriteDigitalLines)} task: {status}");
        }

        return numbersampsPerChannelWritten;
    }

    public void StartTask()
    {
        int status = DAQmxStartTask(_handle);
        if (status != 0)
        {
            throw new NIcDaqException($"Error starting task: {status}");
        }
    }

    public void StopTask()
    {
        int status = DAQmxStopTask(_handle);
        if (status != 0)
        {
            throw new NIcDaqException($"Error stopping task: {status}");
        }
    }

    public void ClearTask()
    {
        int status = DAQmxClearTask(_handle);
        if (status != 0)
        {
            throw new NIcDaqException($"Error clearing task: {status}");
        }
    }

    public int ResetDevice(string deviceName)
    {
        int status = DAQmxResetDevice(deviceName);
        if (status != 0)
        {
            throw new NIcDaqException($"Error resetting device {deviceName}: {status}");
        }
        return status;
    }
}
