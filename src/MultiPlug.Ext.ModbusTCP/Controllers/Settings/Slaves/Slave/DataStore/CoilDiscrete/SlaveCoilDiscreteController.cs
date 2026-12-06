using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings.Slave;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.CoilDiscrete
{
    [Route("slaves/slave/datastore/coildiscrete")]
    public class SlaveCoilDiscreteController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveCoilDiscrete CoilDiscrete = null;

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

            if (id2 != null)
            {
                CoilDiscrete = DataStore.CoilDiscretes.FirstOrDefault(cd => cd.Id == id2);

                if (CoilDiscrete == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.OK,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveCoilDiscreteModel model;

            if (CoilDiscrete != null)
            {
                model = new SlaveCoilDiscreteModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = CoilDiscrete.Id,
                    Address = CoilDiscrete.Address,
                    EventId = CoilDiscrete.Event.Id,
                    EventDescription = CoilDiscrete.Event.Description,
                    EventSubject = CoilDiscrete.Event.Subjects.Length > 0 ? CoilDiscrete.Event.Subjects[0] : string.Empty,
                    EventTrueValue = CoilDiscrete.Event.TrueValue,
                    EventFalseValue = CoilDiscrete.Event.FalseValue,
                    SubscriptionGuid = CoilDiscrete.Subscriptions.Select(s => s.Guid).ToArray(),
                    SubscriptionId = CoilDiscrete.Subscriptions.Select(s => s.Id).ToArray(),
                    SubscriptionTrueValue = CoilDiscrete.Subscriptions.Select(s => s.TrueValue).ToArray(),
                    SubscriptionFalseValue = CoilDiscrete.Subscriptions.Select(s => s.FalseValue).ToArray(),
                    SubscriptionConnected = CoilDiscrete.Subscriptions.Select(s => s.Connected).ToArray(),
                    CurrentValue = DataStore.ReadCoilDiscrete(CoilDiscrete.Address)
                };
            }
            else
            {
                model = new SlaveCoilDiscreteModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = string.Empty,
                    Address = null,
                    EventId = "Modbus-CoilDiscrete-" + Guid.NewGuid().ToString().Substring(0, 8),
                    EventDescription = "Coil Discrete",
                    EventSubject = "value",
                    EventTrueValue = "true",
                    EventFalseValue = "false",
                    SubscriptionGuid = new string[0],
                    SubscriptionId = new string[0],
                    SubscriptionTrueValue = new string[0],
                    SubscriptionFalseValue = new string[0],
                    SubscriptionConnected = new bool[0],
                };
            }

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveCoilDiscrete,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        public Response Post(SlaveCoilDiscreteModel theModel)
        {
            if (theModel != null)
            {
               string CoilDiscreteGuid = string.IsNullOrEmpty(theModel.Guid) ? Guid.NewGuid().ToString().Substring(0, 8) : theModel.Guid;

                var NewSubscriptions = new List<Models.Exchange.BoolSubscription>();

                if (theModel.SubscriptionId != null)
                {
                    for (int i = 0; i < theModel.SubscriptionId.Length; i++)
                    {
                        NewSubscriptions.Add(new Models.Exchange.BoolSubscription
                        {
                            Guid = string.Empty,
                            Id = theModel.SubscriptionId[i],
                            TrueValue = theModel.SubscriptionTrueValue[i],
                            FalseValue = theModel.SubscriptionFalseValue[i],
                        });
                    }
                }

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
                                    Id = CoilDiscreteGuid,
                                    Address = theModel.Address,
                                    Event = new Models.Exchange.BoolEvent
                                    {
                                        Guid = theModel.Guid,
                                        Id = theModel.EventId,
                                        Description = theModel.EventDescription,
                                        Subjects = new string[]{ theModel.EventSubject },
                                        TrueValue = theModel.EventTrueValue,
                                        FalseValue = theModel.EventFalseValue,

                                    },
                                    Subscriptions = NewSubscriptions.ToArray()
                                }
                            },
                        }
                    }

                } });

                return new Response
                {
                    StatusCode = HttpStatusCode.Moved,
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + theModel.Slave + "&ad=" + theModel.DataStore.ToString() + "&id2=" + CoilDiscreteGuid)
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
