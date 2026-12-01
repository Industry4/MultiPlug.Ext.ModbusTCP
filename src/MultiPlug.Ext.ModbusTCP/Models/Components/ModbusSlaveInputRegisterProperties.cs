using MultiPlug.Base.Exchange;

using System.Runtime.Serialization;


namespace MultiPlug.Ext.ModbusTCP.Models.Components
{
    public class ModbusSlaveInputRegisterProperties
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public ushort? Address { get; set; }
        [DataMember]
        public ushort? Points { get; set; }

        [DataMember]
        public Subscription[] Subscriptions { get; set; } = new Subscription[0];
    }
}
