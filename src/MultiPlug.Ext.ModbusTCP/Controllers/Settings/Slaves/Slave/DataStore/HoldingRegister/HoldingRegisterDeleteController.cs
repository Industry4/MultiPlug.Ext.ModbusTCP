using System.Linq;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.HoldingRegister
{
    [Route("slaves/slave/datastore/holdingregister/delete")]
    public class HoldingRegisterDeleteController : SettingsApp
    {
        public Response Post(string id, ushort? ad, string id2)
        {
            var Search = Core.Instance.Slaves.FirstOrDefault(s => s.Guid == id);

            if (Search != null)
            {
                ModbusSlaveDataStore DataStore = Search.DataStores.FirstOrDefault(ds => ds.Address == Conversions.UshortToByte(ad));

                if (DataStore != null)
                {
                    if (DataStore.Delete(new ModbusSlaveHoldingRegister { Id = id2 }))
                    {
                        return new Response
                        {
                            StatusCode = System.Net.HttpStatusCode.Moved,
                            Location = Context.Referrer
                        };
                    }
                }
            }

            return new Response
            {
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Location = Context.Referrer
            };
        }
    }
}