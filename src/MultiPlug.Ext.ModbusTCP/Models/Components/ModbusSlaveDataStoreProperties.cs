using System.Runtime.Serialization;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;

namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveDataStoreProperties
    {
        [DataMember]
        public byte? Address { get; set; }
        [DataMember]
        public ModbusSlaveCoilDiscrete[] CoilDiscretes { get; set; }
        [DataMember]
        public ModbusSlaveCoilInput[] CoilInputs { get; set; }
        [DataMember]
        public ModbusSlaveHoldingRegister[] HoldingRegisters { get; set; }
        [DataMember]
        public ModbusSlaveInputRegister[] InputRegisters { get; set; }
    }
}
