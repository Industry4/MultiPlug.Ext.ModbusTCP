using System;
using System.Linq;
using System.Net;
using System.Collections.Generic;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings.Slave;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore.CoilInput
{
    [Route("slaves/slave/datastore/coilinput")]
    public class SlaveCoilInputController : SettingsApp
    {
        public Response Get(string id, ushort? ad, string id2)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;
            ModbusSlaveCoilInput CoilInput = null;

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
                CoilInput = DataStore.CoilInputs.FirstOrDefault(cd => cd.Id == id2);

                if (CoilInput == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.OK,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveCoilInputModel model;

            if (CoilInput != null)
            {
                model = new SlaveCoilInputModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = CoilInput.Id,
                    Address = CoilInput.Address,
                    Description = CoilInput.Description,
                    SubscriptionGuid = CoilInput.Subscriptions.Select(s => s.Guid).ToArray(),
                    SubscriptionId = CoilInput.Subscriptions.Select(s => s.Id).ToArray(),
                    SubscriptionTrueValue = CoilInput.Subscriptions.Select(s => s.TrueValue).ToArray(),
                    SubscriptionFalseValue = CoilInput.Subscriptions.Select(s => s.FalseValue).ToArray(),
                    SubscriptionConnected = CoilInput.Subscriptions.Select(s => s.Connected).ToArray(),
                    CurrentValue = DataStore.ReadCoilInput(CoilInput.Address)
                };
            }
            else
            {
                model = new SlaveCoilInputModel
                {
                    Slave = Slave.Guid,
                    DataStore = DataStore.Address,
                    Guid = string.Empty,
                    Address = null,
                    Description = string.Empty,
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
                Template = Templates.SettingsSlaveCoilInput,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        public Response Post(SlaveCoilInputModel theModel)
        {
            if (theModel != null)
            {
                string CoilInputGuid = string.IsNullOrEmpty(theModel.Guid) ? Guid.NewGuid().ToString().Substring(0, 8) : theModel.Guid;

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
                            CoilInputs = new ModbusSlaveCoilInput[]
                            {
                                new ModbusSlaveCoilInput()
                                {
                                    Id = CoilInputGuid,
                                    Description = theModel.Description,
                                    Address = theModel.Address,
                                    Subscriptions = NewSubscriptions.ToArray()
                                }
                            },
                        }
                    }

                } });

                return new Response
                {
                    StatusCode = HttpStatusCode.Moved,
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + theModel.Slave + "&ad=" + theModel.DataStore.ToString() + "&id2=" + CoilInputGuid)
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
