using System.Runtime.Serialization;
using MultiPlug.Ext.ModbusTCP.Models.Exchange;

namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveCoilDiscreteProperties
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public ushort? Address { get; set; }

        [DataMember]
        public BoolEvent Event { get; set; }

        [DataMember]
        public BoolSubscription[] Subscriptions { get; set; } = new BoolSubscription[0];
    }
}
