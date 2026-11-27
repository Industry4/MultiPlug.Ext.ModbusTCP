using MultiPlug.Ext.ModbusTCP.Models.Exchange;
using System.Runtime.Serialization;

namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveCoilInputProperties
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public ushort? Address { get; set; }
        [DataMember]
        public BoolSubscription[] Subscriptions { get; set; } = new BoolSubscription[0];
    }
}
