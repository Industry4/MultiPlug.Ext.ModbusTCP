
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;

namespace MultiPlug.Ext.ModbusTCP.Models.Settings.Slave
{
    public class SlaveDataStoreModel
    {
        public string Guid { get; internal set; }
        public ushort? Address { get; set; }
        public ModbusSlaveCoilDiscrete[] CoilDiscretes { get; internal set; }
        public ModbusSlaveCoilInput[] CoilInputs { get; internal set; }
        public ModbusSlaveHoldingRegister[] HoldingRegisters { get; internal set; }
        public ModbusSlaveInputRegister[] InputRegisters { get; internal set; }
        public ushort? NextAvailableAddress { get; internal set; }
    }
}
