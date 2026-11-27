
namespace MultiPlug.Ext.ModbusTCP.Diagnostics
{
    internal enum EventLogEntryCodes : uint
    {
        Reserved = 0,
        SourceModbusSlave = 1,

        CoilInputStorageOperationOccurredRead = 100,
        CoilInputStorageOperationOccurredWrite = 101,

        CoilDiscreteStorageOperationOccurredRead = 102,
        CoilDiscreteStorageOperationOccurredWrite = 103,
    }
}
