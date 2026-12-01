using System.Runtime.Serialization;
using MultiPlug.Base.Exchange;
using MultiPlug.Ext.ModbusTCP.Models.Exchange;

namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveHoldingRegisterProperties
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public ushort? Address { get; set; }
        [DataMember]
        public ushort? Points { get; set; }

        [DataMember]
        public Event Event { get; set; }

        [DataMember]
        public Subscription[] Subscriptions { get; set; } = new Subscription[0];
    }
}
