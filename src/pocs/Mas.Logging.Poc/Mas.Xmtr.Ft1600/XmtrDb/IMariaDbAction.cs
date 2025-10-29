namespace Mas.Xmtr.Ft1600.XmtrDb
{
    internal interface IMariaDbAction
    {
        int GetCommStatusByDisplayName(string displayName);
        void SetFieldValueByDisplayNameMBUS(string displayName, int fpMBusStartAddr, string fpMBusRegOrCoil, string fpNewValue, bool fpBlock, bool fpRaiseExceptionOnRejection);
    }
}
