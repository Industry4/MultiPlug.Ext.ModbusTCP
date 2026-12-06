using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MultiPlug.Base.Http;
using MultiPlug.Base.Attribute;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings.Slave;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.HoldingRegister
{
    [Route("slaves/slave/datastore/holdingregister")]
    public class HoldingRegisterController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveHoldingRegister HoldingRegister = null;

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
                HoldingRegister = DataStore.HoldingRegisters.FirstOrDefault(cd => cd.Id == id2);

                if (HoldingRegister == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.OK,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveHoldingRegisterModel model;

            if (HoldingRegister != null)
            {
                model = new SlaveHoldingRegisterModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = HoldingRegister.Id,
                    Address = HoldingRegister.Address,
                    Points = HoldingRegister.Points,
                    EventId = HoldingRegister.Event.Id,
                    EventDescription = HoldingRegister.Event.Description,
                    EventSubject = HoldingRegister.Event.Subjects.Length > 0 ? HoldingRegister.Event.Subjects[0] : string.Empty,
                    SubscriptionGuid = HoldingRegister.Subscriptions.Select(s => s.Guid).ToArray(),
                    SubscriptionId = HoldingRegister.Subscriptions.Select(s => s.Id).ToArray(),
                    SubscriptionConnected = HoldingRegister.Subscriptions.Select(s => s.Connected).ToArray(),
                    CurrentValue = HoldingRegister.CurrentValue
                };
            }
            else
            {
                model = new SlaveHoldingRegisterModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = string.Empty,
                    Address = null,
                    Points = null,
                    EventId = "Modbus-HoldingRegister-" + Guid.NewGuid().ToString().Substring(0, 8),
                    EventDescription = "Holding Register",
                    EventSubject = "value",
                    SubscriptionGuid = new string[0],
                    SubscriptionId = new string[0],
                    SubscriptionConnected = new bool[0],
                    CurrentValue = string.Empty
                };
            }

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveHoldingRegister,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        public Response Post(SlaveHoldingRegisterModel theModel)
        {
            if (theModel != null)
            {
                string CoilHoldingRegisterGuid = string.IsNullOrEmpty(theModel.Guid) ? Guid.NewGuid().ToString().Substring(0, 8) : theModel.Guid;

                var NewSubscriptions = new List<Base.Exchange.Subscription>();

                if (theModel.SubscriptionId != null)
                {
                    for (int i = 0; i < theModel.SubscriptionId.Length; i++)
                    {
                        NewSubscriptions.Add(new Base.Exchange.Subscription
                        {
                            Guid = string.Empty,
                            Id = theModel.SubscriptionId[i],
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
                            HoldingRegisters = new ModbusSlaveHoldingRegister[]
                            {
                                new ModbusSlaveHoldingRegister()
                                {
                                    Id = CoilHoldingRegisterGuid,
                                    Address = theModel.Address,
                                    Points = theModel.Points,
                                    Event = new Models.Exchange.BoolEvent
                                    {
                                        Guid = theModel.Guid,
                                        Id = theModel.EventId,
                                        Description = theModel.EventDescription,
                                        Subjects = new string[]{ theModel.EventSubject }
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
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + theModel.Slave + "&ad=" + theModel.DataStore.ToString() + "&id2=" + CoilHoldingRegisterGuid)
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
