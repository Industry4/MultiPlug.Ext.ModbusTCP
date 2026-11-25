using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveInputRegister
    {
        [DataMember]
        public ushort Address { get; set; }
        [DataMember]
        public ushort Points { get; set; }
    }
}
