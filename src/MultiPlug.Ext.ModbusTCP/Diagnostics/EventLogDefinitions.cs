using MultiPlug.Base.Diagnostics;

namespace MultiPlug.Ext.ModbusTCP.Diagnostics
{
    internal class EventLogDefinitions
    {
        internal const string DefinitionsId = "MultiPlug.Ext.ModbusTCP.EN";

        internal static EventLogDefinition[] Definitions { get; set; } = new EventLogDefinition[]
        {
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.SourceModbusSlave, Source = (uint) EventLogEntryCodes.Reserved,  StringFormat = "ModbusSlave", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveLocalIPAddressUpdated, Source = (uint) EventLogEntryCodes.SourceModbusSlave, StringFormat = "Local NIC IP updated to: {0}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveLocalIPAddressUpdateFailed, Source = (uint) EventLogEntryCodes.SourceModbusSlave, StringFormat = "No Local NIC IP Address of: {0}", Type = EventLogEntryType.Warning },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveLocalIPAddressParse, Source = (uint) EventLogEntryCodes.SourceModbusSlave, StringFormat = "Connection aborted: Could not parse local NIC IP Address", Type = EventLogEntryType.Warning },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveSocketBindException, Source = (uint) EventLogEntryCodes.SourceModbusSlave, StringFormat = "Socket Bind Exception. {0}", Type = EventLogEntryType.Error },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilInputStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Input Storage Operation Occurred. Operation: Read. Address: {1}. Size: {2}. Value: {0},", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilInputStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Input Storage Operation Occurred. Operation: Write. Address: {1}. Size: {2}. Value: {0}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilDiscreteStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete Storage Operation Occurred. Operation: Read. Address: {1}. Size: {2}. Value: {0}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilDiscreteStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete Storage Operation Occurred. Operation: Write. Address: {1}. Size: {2}. Value: {0}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.HoldingRegisterStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register Storage Operation Occurred. Operation: Read. Address: {0}. Size: {1}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.HoldingRegisterStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register Storage Operation Occurred. Operation: Write. Address: {0}. Size: {1}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.InputRegisterStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Input Register Storage Operation Occurred. Operation: Read. Address: {0}. Size: {1}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.InputRegisterStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Input Register Storage Operation Occurred. Operation: Write. Address: {0}. Size: {1}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveInputRegisterWriteTooLarge, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Input Register Write Too Large Operation: Storage Size: {0}. Write Size: {1}", Type = EventLogEntryType.Error },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveInputRegisterWriteTooLargeValue, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Input Register Write Value: {0}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveHoldingRegisterWriteTooLarge, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register Write Too Large Operation: Storage Size: {0}. Write Size: {1}", Type = EventLogEntryType.Error },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveHoldingRegisterWriteTooLargeValue, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register Write Value: {0}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveHoldingRegisterExternalWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register External Write: Start Address: {0}. Storage Size: {1}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveHoldingRegisterValue, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Holding Register Address: {0}. Value: {0}", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveCoilDiscreteExternalWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete External Write: Address: {0}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.ModbusSlaveCoilDiscreteValue, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete Address: {0}. Value: {1}. ", Type = EventLogEntryType.Information },
        };
    }
}
