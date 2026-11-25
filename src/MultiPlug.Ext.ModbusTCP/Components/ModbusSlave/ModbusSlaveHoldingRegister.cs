using System.Runtime.Serialization;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveHoldingRegister
    {
        [DataMember]
        public ushort Address { get; set; }
        [DataMember]
        public ushort Points { get; set; }

        internal void SetValue(ushort[] points)
        {

        }
    }
}
