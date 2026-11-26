using System;
using System.Collections.Generic;
using System.Linq;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveDataStore : ModbusSlaveDataStoreProperties
    {
        private ModbusSlaveConnection m_Connection;

        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        internal ModbusSlaveStorage Storage { get; private set; }

        public ModbusSlaveDataStore()
        {
            // For Serialization
        }

        internal ModbusSlaveDataStore(byte? theAddress, ModbusSlaveConnection theConnection)
        {
            Address = theAddress;
            m_Connection = theConnection;
            CoilDiscretes = new ModbusSlaveCoilDiscrete[0];
            CoilInputs = new ModbusSlaveCoilInput[0];
            HoldingRegisters = new ModbusSlaveHoldingRegister[0];
            InputRegisters = new ModbusSlaveInputRegister[0];
            Storage = new ModbusSlaveStorage();
            Storage.CoilDiscretes.StorageOperationOccurred += (sender, args) =>
            {
                if (args.Operation == PointOperation.Write)
                {
                    var CoilDiscrete = CoilDiscretes.FirstOrDefault(cd => cd.Address == args.StartingAddress);

                    if (CoilDiscrete != null)
                    {
                        CoilDiscrete.SetValue(args.Points[0]);
                    }
                }
            };
            Storage.HoldingRegisters.StorageOperationOccurred += (sender, args) =>
            {
                if (args.Operation == PointOperation.Write)
                {
                    var HoldingRegister = HoldingRegisters.FirstOrDefault(cd => cd.Address == args.StartingAddress);

                    if (HoldingRegister != null)
                    {
                        HoldingRegister.SetValue(args.Points);
                    }
                }
            };
        }

        internal void UpdateProperties(ModbusSlaveDataStore theNewProperties)
        {
            bool EventsUpdatedFlag = false;
            bool SubsUpdatedFlag = false;

            if (theNewProperties.CoilDiscretes != null)
            {
                List<ModbusSlaveCoilDiscrete> NewCoilDiscretes = new List<ModbusSlaveCoilDiscrete>();

                foreach (ModbusSlaveCoilDiscrete CoilDiscrete in theNewProperties.CoilDiscretes)
                {
                    ModbusSlaveCoilDiscrete Search = CoilDiscretes.FirstOrDefault(ds => ds.Id == CoilDiscrete.Id);

                    if (Search == null)
                    {
                        if (CoilDiscrete.Address == null)
                        {
                            continue;
                        }

                        Search = new ModbusSlaveCoilDiscrete(CoilDiscrete.Id);
                        Search.EventsUpdated += OnEventsUpdated;
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        Search.BoolValueUpdated += OnCoilDiscreteBoolValueUpdated;
                        NewCoilDiscretes.Add(Search);
                    }

                    Search.UpdateProperties(CoilDiscrete);
                }

                if (NewCoilDiscretes.Count() > 0)
                {
                    var list = CoilDiscretes.ToList();
                    list.AddRange(NewCoilDiscretes);
                    CoilDiscretes = list.ToArray();
                    EventsUpdatedFlag = true;
                    SubsUpdatedFlag = true;
                }
            }

            if (theNewProperties.CoilInputs != null)
            {
                List<ModbusSlaveCoilInput> NewCoilInputs = new List<ModbusSlaveCoilInput>();

                foreach (ModbusSlaveCoilInput CoilInput in theNewProperties.CoilInputs)
                {
                    ModbusSlaveCoilInput Search = CoilInputs.FirstOrDefault(ds => ds.Id == CoilInput.Id);

                    if (Search == null)
                    {
                        if (CoilInput.Address == null)
                        {
                            continue;
                        }

                        Search = new ModbusSlaveCoilInput(CoilInput.Id);
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        Search.BoolValueUpdated += OnCoilInputBoolValueUpdated;
                        NewCoilInputs.Add(Search);
                    }

                    Search.UpdateProperties(CoilInput);
                }

                if (NewCoilInputs.Count() > 0)
                {
                    var list = CoilInputs.ToList();
                    list.AddRange(NewCoilInputs);
                    CoilInputs = list.ToArray();
                    EventsUpdatedFlag = true;
                }
            }

            if(EventsUpdatedFlag)
            {
                OnEventsUpdated();
            }

            if(SubsUpdatedFlag)
            {
                OnSubscriptionsUpdated();
            }
        }

        private void OnCoilInputBoolValueUpdated(ushort theStartAddress, bool isTrue)
        {
            Storage.CoilInputs.WritePoints(theStartAddress, new bool[] { isTrue });
        }

        private void OnCoilDiscreteBoolValueUpdated(ushort theStartAddress, bool isTrue)
        {
            Storage.CoilDiscretes.WritePoints(theStartAddress, new bool[] { isTrue });
        }

        private void OnSubscriptionsUpdated()
        {
            SubscriptionsUpdated?.Invoke();
        }

        private void OnEventsUpdated()
        {
            EventsUpdated?.Invoke();
        }

        internal bool ReadCoilDiscrete(ushort? thePointAddress)
        {
            if(Address != null && thePointAddress != null)
            {
                return m_Connection.ReadCoilDiscretesPoint(Address.Value, thePointAddress.Value);
            }
            else
            {
                return false;
            }
        }

        internal bool ReadCoilInput(ushort? thePointAddress)
        {
            if (Address != null && thePointAddress != null)
            {
                return m_Connection.ReadCoilInputPoint(Address.Value, thePointAddress.Value);
            }
            else
            {
                return false;
            }
        }

        internal bool Delete(ModbusSlaveCoilDiscrete theModbusSlaveCoilDiscrete)
        {
            ModbusSlaveCoilDiscrete CoilDiscrete = CoilDiscretes.FirstOrDefault(c => c.Id == theModbusSlaveCoilDiscrete.Id);

            if (CoilDiscrete != null)
            {
                CoilDiscrete.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                CoilDiscrete.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                CoilDiscrete.BoolValueUpdated -= OnCoilDiscreteBoolValueUpdated;
                var cd = CoilDiscretes.ToList();
                cd.Remove(CoilDiscrete);
                CoilDiscretes = cd.ToArray();
                OnEventsUpdated();
                OnSubscriptionsUpdated();
                return true;
            }
            else
            {
                return false;
            }
        }

        internal bool Delete(ModbusSlaveCoilInput theModbusSlaveCoilInput)
        {
            ModbusSlaveCoilInput CoilInput = CoilInputs.FirstOrDefault(c => c.Id == theModbusSlaveCoilInput.Id);

            if (CoilInput != null)
            {
                CoilInput.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                var ci = CoilInputs.ToList();
                ci.Remove(CoilInput);
                CoilInputs = ci.ToArray();
                OnSubscriptionsUpdated();
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
