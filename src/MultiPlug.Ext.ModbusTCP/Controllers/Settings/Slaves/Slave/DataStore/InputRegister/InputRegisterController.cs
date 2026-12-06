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

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.InputRegister
{
    [Route("slaves/slave/datastore/inputregister")]
    public class InputRegisterController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveInputRegister InputRegister = null;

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
                InputRegister = DataStore.InputRegisters.FirstOrDefault(cd => cd.Id == id2);

                if (InputRegister == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.OK,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveInputRegisterModel model;

            if (InputRegister != null)
            {
                model = new SlaveInputRegisterModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = InputRegister.Id,
                    Description = InputRegister.Description,
                    Address = InputRegister.Address,
                    Points = InputRegister.Points,
                    SubscriptionGuid = InputRegister.Subscriptions.Select(s => s.Guid).ToArray(),
                    SubscriptionId = InputRegister.Subscriptions.Select(s => s.Id).ToArray(),
                    SubscriptionConnected = InputRegister.Subscriptions.Select(s => s.Connected).ToArray(),
                    CurrentValue = InputRegister.CurrentValue
                };
            }
            else
            {
                model = new SlaveInputRegisterModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = string.Empty,
                    Description = "Input Register",
                    Address = null,
                    Points = null,
                    SubscriptionGuid = new string[0],
                    SubscriptionId = new string[0],
                    SubscriptionConnected = new bool[0],
                    CurrentValue = string.Empty
                };
            }

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveInputRegister,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        public Response Post(SlaveInputRegisterModel theModel)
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
                            InputRegisters = new ModbusSlaveInputRegister[]
                            {
                                new ModbusSlaveInputRegister()
                                {
                                    Id = CoilHoldingRegisterGuid,
                                    Description = theModel.Description,
                                    Address = theModel.Address,
                                    Points = theModel.Points,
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
