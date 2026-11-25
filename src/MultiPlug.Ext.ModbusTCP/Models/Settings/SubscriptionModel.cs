
namespace MultiPlug.Ext.ModbusTCP.Models.Settings
{
    public class SubscriptionModel
    {
        public string Slave { get; internal set; }
        public string Parent { get; internal set; }
        public ushort? DataStore { get; internal set; }
        public string Guid { get; internal set; }
        public string SubscriptionId { get; internal set; }
        public string TrueValue { get; internal set; }
        public string FalseValue { get; internal set; }
        public bool Connected { get; internal set; }
    }
}
