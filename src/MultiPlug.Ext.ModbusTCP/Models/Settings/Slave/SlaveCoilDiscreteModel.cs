
namespace MultiPlug.Ext.ModbusTCP.Models.Settings.Slave
{
    public class SlaveCoilDiscreteModel
    {
        public string Slave { get; internal set; }
        public ushort? DataStore { get; internal set; }
        public string Guid { get; internal set; }
        public ushort? Address { get; internal set; }
        public string EventId { get; internal set; }
        public string EventDescription { get; internal set; }
        public string EventSubject { get; internal set; }
        public string EventTrueValue { get; internal set; }
        public string EventFalseValue { get; internal set; }
        public string[] SubscriptionGuid { get; internal set; }
        public string[] SubscriptionId { get; internal set; }
        public string[] SubscriptionTrueValue { get; internal set; }
        public string[] SubscriptionFalseValue { get; internal set; }
        public bool[] SubscriptionConnected { get; internal set; }
        public bool CurrentValue { get; internal set; }
    }
}
