using System;
using System.Linq;
using System.Net;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Exchange;
using MultiPlug.Ext.ModbusTCP.Models.Settings;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.CoilDiscrete.Subscription
{
    [Route("slaves/slave/datastore/coildiscrete/subscription")]
    public class SlaveCoilDiscreteSubscriptionController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2, string sub)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveCoilDiscrete CoilDiscrete = null;
            BoolSubscription Subscription = null;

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

            CoilDiscrete = DataStore.CoilDiscretes.FirstOrDefault(cd => cd.Id == id2);

            if (CoilDiscrete == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            Subscription = CoilDiscrete.Subscriptions.FirstOrDefault(cd => cd.Guid == sub);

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
                Parent = CoilDiscrete.Id,
                Guid = Subscription.Guid,
                SubscriptionId = Subscription.Id,
                TrueValue = Subscription.TrueValue,
                FalseValue = Subscription.FalseValue,
                Connected = Subscription.Connected
            };

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveCoilDiscreteSubscription,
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
                            CoilDiscretes = new ModbusSlaveCoilDiscrete[]
                            {
                                new ModbusSlaveCoilDiscrete()
                                {
                                    Id = theModel.Parent,
                                    Subscriptions = new BoolSubscription[]
                                    {
                                        new BoolSubscription
                                        {
                                            Guid = theModel.Guid,
                                            Id = theModel.SubscriptionId,
                                            TrueValue = theModel.TrueValue,
                                            FalseValue = theModel.FalseValue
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