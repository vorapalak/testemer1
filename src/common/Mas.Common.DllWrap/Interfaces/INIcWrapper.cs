namespace Mas.Common.DllWrap.Interfaces
{
    public interface INIcWrapper
    {
        int ResetDevice(string deviceName);
        void ClearTask();
        void StopTask();
        void StartTask();
        int WriteDigitalLines(int numberSampsPerChannel, bool autoStart, double timeout, bool dataLayout, IEnumerable<byte> writeArray);
        void CreateChannel(string switchName, string ansiString, int lineGrouping);
        nint CreateTask(string taskName);

    }
}
