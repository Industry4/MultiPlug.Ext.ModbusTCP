
namespace MultiPlug.Ext.ModbusTCP.Diagnostics
{
    internal enum EventLogEntryCodes : uint
    {
        Reserved = 0,
        SourceModbusSlave = 1,


        ModbusSlaveLocalIPAddressUpdated = 21,
        ModbusSlaveLocalIPAddressUpdateFailed = 22,
        ModbusSlaveLocalIPAddressParse = 23,
        ModbusSlaveSocketBindException = 24,

        CoilInputStorageOperationOccurredRead = 100,
        CoilInputStorageOperationOccurredWrite = 101,

        CoilDiscreteStorageOperationOccurredRead = 102,
        CoilDiscreteStorageOperationOccurredWrite = 103,

        HoldingRegisterStorageOperationOccurredWrite = 104,
        HoldingRegisterStorageOperationOccurredRead = 105,

        InputRegisterStorageOperationOccurredWrite = 106,
        InputRegisterStorageOperationOccurredRead = 107,

        ModbusSlaveInputRegisterWriteTooLarge = 108,
        ModbusSlaveInputRegisterWriteTooLargeValue = 109,

        ModbusSlaveHoldingRegisterWriteTooLarge = 110,
        ModbusSlaveHoldingRegisterWriteTooLargeValue = 111,

        ModbusSlaveHoldingRegisterExternalWrite = 112,
        ModbusSlaveHoldingRegisterValue = 113,

        ModbusSlaveCoilDiscreteExternalWrite = 114,
        ModbusSlaveCoilDiscreteValue = 115


    }
}
