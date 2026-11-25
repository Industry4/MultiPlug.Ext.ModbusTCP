using MultiPlug.Ext.ModbusTCP.Components.ModbusMaster;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MultiPlug.Ext.ModbusTCP.Models.Load
{
    public class LoadModel
    {
        [DataMember]
        public ModbusMasterProperties[] Masters { get; set; } = new ModbusMasterProperties[0];
        [DataMember]
        public ModbusSlaveProperties[] Slaves { get; set; } = new ModbusSlaveProperties[0];
    }
}
