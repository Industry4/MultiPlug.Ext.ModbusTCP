
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;

namespace MultiPlug.Ext.ModbusTCP.Models.Settings.Slave
{
    public class SlaveSetupModel
    {
        public string Guid { get; internal set; }
        public string[] IPAddressList { get; internal set; }
        public int? Port { get; internal set; }
        public int? NICIndex { get; internal set; }
        public ModbusSlaveDataStore[] Datastores { get; internal set; }
        public int LoggingLevel { get; internal set; }
        public string Log { get; internal set; }
    }
}
