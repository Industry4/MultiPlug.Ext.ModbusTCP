using MultiPlug.Base.Diagnostics;

namespace MultiPlug.Ext.ModbusTCP.Diagnostics
{
    internal class EventLogDefinitions
    {
        internal const string DefinitionsId = "MultiPlug.Ext.ModbusTCP.EN";

        internal static EventLogDefinition[] Definitions { get; set; } = new EventLogDefinition[]
        {
            new EventLogDefinition { Code = (uint) EventLogEntryCodes.SourceModbusSlave, Source = (uint) EventLogEntryCodes.Reserved,  StringFormat = "ModbusSlave", Type = EventLogEntryType.Information },
        };
    }
}
