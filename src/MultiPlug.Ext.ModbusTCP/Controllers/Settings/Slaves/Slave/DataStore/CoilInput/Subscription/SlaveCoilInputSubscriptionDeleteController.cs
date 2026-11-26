using System.Linq;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.CoilInput.Subscription
{
    [Route("slaves/slave/datastore/coilinput/subscription/delete")]
    public class SlaveCoilInputSubscriptionDeleteController : SettingsApp
    {
        public Response Post(string id, ushort? ad, string id2, string sub)
        {
            var Search = Core.Instance.Slaves.FirstOrDefault(s => s.Guid == id);

            if (Search != null)
            {
                ModbusSlaveDataStore DataStore = Search.DataStores.FirstOrDefault(ds => ds.Address == Conversions.UshortToByte(ad));

                if (DataStore != null)
                {
                    var CoilInput = DataStore.CoilInputs.FirstOrDefault(ci => ci.Id == id2);

                    if (CoilInput != null)
                    {
                        if(CoilInput.Delete(sub))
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