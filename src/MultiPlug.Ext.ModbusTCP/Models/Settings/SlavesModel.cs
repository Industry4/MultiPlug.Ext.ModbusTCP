using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;

namespace MultiPlug.Ext.ModbusTCP.Models.Settings
{
    public class SlavesModel
    {
        public string SlavesCount { get; internal set; }
        public ModbusSlaveComponent[] Slaves { get; internal set; }
    }
}
