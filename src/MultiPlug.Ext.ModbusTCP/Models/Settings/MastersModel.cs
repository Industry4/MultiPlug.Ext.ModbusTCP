
using MultiPlug.Ext.ModbusTCP.Components.ModbusMaster;

namespace MultiPlug.Ext.ModbusTCP.Models.Settings
{
    public class MastersModel
    {
        public string MastersCount { get; set; }
        public ModbusMasterComponent[] Masters { get; internal set; }
    }
}
