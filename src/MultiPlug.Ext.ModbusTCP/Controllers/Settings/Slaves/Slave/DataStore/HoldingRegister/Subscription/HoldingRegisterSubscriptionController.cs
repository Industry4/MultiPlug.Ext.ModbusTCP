using System;
using System.Linq;
using System.Net;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.HoldingRegister.Subscription
{
    [Route("slaves/slave/datastore/holdingregister/subscription")]
    public class HoldingRegisterSubscriptionController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2, string sub)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveHoldingRegister HoldingRegister = null;
            Base.Exchange.Subscription Subscription = null;

            Slave = Core.Instance.Slaves.FirstOrDefault(Endpoint => Endpoint.Guid == id);

            if (Slave == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            DataStore = Slave.DataStores.FirstOrDefault(ds => ds.Address == Conversions.UshortToByte(ad));

            if (DataStore == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            HoldingRegister = DataStore.HoldingRegisters.FirstOrDefault(cd => cd.Id == id2);

            if (HoldingRegister == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            Subscription = HoldingRegister.Subscriptions.FirstOrDefault(cd => cd.Guid == sub);

            if (Subscription == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            SubscriptionModel model = new SubscriptionModel
            {
                Slave = Slave.Guid,
                DataStore = DataStore.Address,
                Parent = HoldingRegister.Id,
                Guid = Subscription.Guid,
                SubscriptionId = Subscription.Id,
                Connected = Subscription.Connected
            };

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveHoldingRegisterSubscription,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        public Response Post(SubscriptionModel theModel)
        {
            if (theModel != null)
            {
                Core.Instance.Update(new ModbusSlaveProperties[] {

                new ModbusSlaveProperties
                {
                    Guid = theModel.Slave,
                    DataStores = new ModbusSlaveDataStore[]
                    {
                        new ModbusSlaveDataStore()
                        {
                            Address = Conversions.UshortToByte(theModel.DataStore),
                            HoldingRegisters = new ModbusSlaveHoldingRegister[]
                            {
                                new ModbusSlaveHoldingRegister()
                                {
                                    Id = theModel.Parent,
                                    Subscriptions = new Base.Exchange.Subscription[]
                                    {
                                        new Base.Exchange.Subscription
                                        {
                                            Guid = theModel.Guid,
                                            Id = theModel.SubscriptionId
                                        }
                                    }
                                }
                            },
                        }
                    }

                } });

                return new Response
                {
                    StatusCode = HttpStatusCode.Moved,
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + theModel.Slave + "&ad=" + theModel.DataStore.ToString() + "&id2=" + theModel.Parent + "&sub=" + theModel.Guid)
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