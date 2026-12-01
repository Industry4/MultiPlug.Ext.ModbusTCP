using System.Linq;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.HoldingRegister.Subscription
{
    [Route("slaves/slave/datastore/holdingregister/subscription/delete")]
    public class HoldingRegisterSubscriptionDeleteController : SettingsApp
    {
        public Response Post(string id, ushort? ad, string id2, string sub)
        {
            var Search = Core.Instance.Slaves.FirstOrDefault(s => s.Guid == id);

            if (Search != null)
            {
                ModbusSlaveDataStore DataStore = Search.DataStores.FirstOrDefault(ds => ds.Address == Conversions.UshortToByte(ad));

                if (DataStore != null)
                {
                    var HoldingRegister = DataStore.HoldingRegisters.FirstOrDefault(ci => ci.Id == id2);

                    if (HoldingRegister != null)
                    {
                        if (HoldingRegister.Delete(sub))
                        {
                            return new Response
                            {
                                StatusCode = System.Net.HttpStatusCode.Moved,
                                Location = Context.Referrer
                            };
                        }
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