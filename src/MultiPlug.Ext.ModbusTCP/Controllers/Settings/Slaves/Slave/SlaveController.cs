using MultiPlug.Base.Attribute;
using MultiPlug.Base.Exchange;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings.Slave;
using System;
using System.Linq;
using System.Net;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave
{
    [Route("slaves/slave")]
    public class SlaveController : SettingsApp
    {
        public Response Get(string id)
        {
            ModbusSlaveComponent Slave = null;

            if (!string.IsNullOrEmpty(id))
            {
                Slave = Core.Instance.Slaves.FirstOrDefault(Endpoint => Endpoint.Guid == id);

                if (Slave == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.OK,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveSetupModel model;

            if (Slave != null)
            {
                model = new SlaveSetupModel
                {
                    Guid = Slave.Guid,
                    IPAddressList = LocalIPAddressList.Get(),
                    Port = Slave.Port.Value,
                    NICIndex = Slave.NICIndex.Value,
                    Datastores = Slave.DataStores,
                    LoggingLevel = Slave.LoggingLevel.Value,
                    Log = Slave.Log
                };
            }
            else
            {
                string Guid = System.Guid.NewGuid().ToString();

                model = new SlaveSetupModel
                {
                    Guid = string.Empty,
                    IPAddressList = LocalIPAddressList.Get(),
                    Port = 512,
                    NICIndex = 0,
                    Datastores = new ModbusSlaveDataStore[0],
                    LoggingLevel = 0,
                    Log = string.Empty
                };
            }

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveSetup,
                HeadMarkUp = Templates.SettingsCss,
                Subscriptions = Slave == null ? new Subscription[0] : new Subscription[]
                {
                    new Subscription { Guid = "LogEventId", Id = Slave.LogEventId },
                }
            };
        }

        public Response Post(SlaveSetupModel theModel)
        {
            if (theModel != null && theModel.Port != null && theModel.NICIndex != null)
            {
                string SlaveGuid = string.IsNullOrEmpty(theModel.Guid) ? Guid.NewGuid().ToString().Substring(0, 8) : theModel.Guid;

                Core.Instance.Update(new ModbusSlaveProperties[] {

                new ModbusSlaveProperties
                {
                    Guid = SlaveGuid,
                    IPAddress = LocalIPAddressList.Get()[theModel.NICIndex.Value],
                    NICIndex = theModel.NICIndex,
                    Port = theModel.Port,
                    LoggingLevel = theModel.LoggingLevel
                } });

                return new Response
                {
                    StatusCode = HttpStatusCode.Moved,
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + SlaveGuid)
                };
            }

            return new Response
            {
                StatusCode = System.Net.HttpStatusCode.Moved,
                Location = Context.Referrer
            };
        }
    }
}
