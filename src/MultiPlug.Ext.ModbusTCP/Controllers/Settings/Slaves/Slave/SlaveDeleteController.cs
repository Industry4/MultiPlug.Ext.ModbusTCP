using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave
{
    [Route("slaves/slave/delete")]
    public class SlaveDeleteController : SettingsApp
    {
        public Response Post(string id)
        {
            if( Core.Instance.Delete(new ModbusSlaveComponent() { Guid = id }))
            {
                return new Response
                {
                    StatusCode = System.Net.HttpStatusCode.Moved,
                    Location = Context.Referrer
                };
            }

            return new Response
            {
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Location = Context.Referrer
            };
        }
    }
}
