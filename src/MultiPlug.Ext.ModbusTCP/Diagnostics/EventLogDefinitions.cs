using MultiPlug.Base.Diagnostics;

namespace MultiPlug.Ext.ModbusTCP.Diagnostics
{
    internal class EventLogDefinitions
    {
        internal const string DefinitionsId = "MultiPlug.Ext.ModbusTCP.EN";

        internal static EventLogDefinition[] Definitions { get; set; } = new EventLogDefinition[]
        {
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.SourceModbusSlave, Source = (uint) EventLogEntryCodes.Reserved,  StringFormat = "ModbusSlave", Type = EventLogEntryType.Information },

            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilInputStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Input Storage Operation Occurred. Operation: Read.", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilInputStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Input Storage Operation Occurred. Operation: Write. Value: {0}", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilDiscreteStorageOperationOccurredRead, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete Storage Operation Occurred. Operation: Read.", Type = EventLogEntryType.Information },
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.CoilDiscreteStorageOperationOccurredWrite, Source = (uint) EventLogEntryCodes.SourceModbusSlave,  StringFormat = "Coil Discrete Storage Operation Occurred. Operation: Write. Value: {0}", Type = EventLogEntryType.Information },

        };
    }
}
