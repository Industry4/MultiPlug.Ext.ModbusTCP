using System;
using System.Linq;
using System.Net;
using MultiPlug.Base.Attribute;
using MultiPlug.Base.Http;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;
using MultiPlug.Ext.ModbusTCP.Models.Settings.Slave;

namespace MultiPlug.Ext.ModbusTCP.Controllers.Settings.Slaves.Slave.DataStore
{
    [Route("slaves/slave/datastore")]
    public class SlaveDataStoreController : SettingsApp
    {
        public Response Get(string id, ushort? ad)
        {
            ModbusSlaveComponent Slave = null;
            ModbusSlaveDataStore DataStore = null;

            Slave = Core.Instance.Slaves.FirstOrDefault(s => s.Guid == id);

            if (Slave == null)
            {
                return new Response
                {
                    StatusCode = HttpStatusCode.OK,
                    Template = Templates.SettingsNotFound
                };
            }

            if (ad != null)
            {
                DataStore = Slave.DataStores.FirstOrDefault(ds => ds.Address == Conversions.UshortToByte(ad));

                if (DataStore == null)
                {
                    return new Response
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Template = Templates.SettingsNotFound
                    };
                }
            }

            SlaveDataStoreModel model;

            if (DataStore != null)
            {
                model = new SlaveDataStoreModel
                {
                    Guid = Slave.Guid,
                    Address = DataStore.Address,
                    CoilDiscretes = DataStore.CoilDiscretes,
                    CoilInputs = DataStore.CoilInputs,
                    HoldingRegisters = DataStore.HoldingRegisters,
                    InputRegisters = DataStore.InputRegisters
                };
            }
            else
            {
                model = new SlaveDataStoreModel
                {
                    Guid = id,
                    Address = null,
                    NextAvailableAddress = GetAvailableAddress(Slave),
                    CoilDiscretes = new ModbusSlaveCoilDiscrete[0],
                    CoilInputs = new ModbusSlaveCoilInput[0],
                    HoldingRegisters = new ModbusSlaveHoldingRegister[0],
                    InputRegisters = new ModbusSlaveInputRegister[0],
                };
            }

            return new Response
            {
                Model = model,
                Template = Templates.SettingsSlaveDataStore,
                HeadMarkUp = Templates.SettingsCss
            };
        }

        private ushort? GetAvailableAddress(ModbusSlaveComponent Slave)
        {
            for(ushort i = 1; i < 248; i++) // Address Range 1 to 247
            {
                var DataStore = Slave.DataStores.FirstOrDefault(Endpoint => Endpoint.Address == i);

                if (DataStore == null)
                {
                    return i;
                }
            }

            return null;
        }

        public Response Post(SlaveDataStoreModel theModel)
        {
            if (theModel != null)
            {
                string SlaveGuid = string.IsNullOrEmpty(theModel.Guid) ? Guid.NewGuid().ToString() : theModel.Guid;

                Core.Instance.Update(new ModbusSlaveProperties[] {

                new ModbusSlaveProperties
                {
                    Guid = SlaveGuid,
                    DataStores = new ModbusSlaveDataStore[]
                    {
                        new ModbusSlaveDataStore()
                        {
                            Address = Conversions.UshortToByte(theModel.Address) 
                        }
                    }
                } });

                return new Response
                {
                    StatusCode = HttpStatusCode.Moved,
                    Location = new Uri(Context.Referrer, Context.Referrer.AbsolutePath + "?id=" + SlaveGuid + "&ad=" + theModel.Address)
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
