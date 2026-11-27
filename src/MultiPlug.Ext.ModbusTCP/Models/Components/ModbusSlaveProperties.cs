using MultiPlug.Base;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveProperties : MultiPlugBase
    {
        [DataMember]
        public string Guid { get; set; }
        [DataMember]
        public int? Port { get; set; }
        [DataMember]
        public string IPAddress { get; set; }
        [DataMember]
        public int? NICIndex { get; set; }
        [DataMember]
        public int? LoggingLevel { get; set; }
        [DataMember]
        public ModbusSlaveDataStore[] DataStores { get; set; }
    }
}
