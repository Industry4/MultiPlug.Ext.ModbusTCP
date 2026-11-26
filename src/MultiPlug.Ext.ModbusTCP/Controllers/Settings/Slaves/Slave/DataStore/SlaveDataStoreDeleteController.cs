using System.Linq;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore
{
    [Route("slaves/slave/datastore/delete")]
    public class SlaveDataStoreDeleteController : SettingsApp
    {
        public Response Post(string id, ushort? ad)
        {
            var Search = Core.Instance.Slaves.FirstOrDefault(s => s.Guid == id);

            if (Search != null)
            {
                if(Search.Delete(new ModbusSlaveDataStore { Address = Conversions.UshortToByte(ad) }))
                {
                    return new Response
                    {
                        StatusCode = System.Net.HttpStatusCode.Moved,
                        Location = Context.Referrer
                    };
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
