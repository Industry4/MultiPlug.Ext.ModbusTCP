using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
                    var WriteStart = args.StartingAddress;
                    var WriteEnd = WriteStart + (args.Points.Length - 1);

                    var Search = CoilDiscretes.Where(HoldingRegister =>
                    {
                        var CoilDiscreteEnd = HoldingRegister.Address/* + HoldingRegister.Points*/;

                        return HoldingRegister.Address <= WriteEnd && WriteStart <= CoilDiscreteEnd;
                    });

                    foreach (var CoilDiscrete in Search)
                    {
                        //CoilDiscrete.Write(Storage);
                        CoilDiscrete.OnExternalWrite(args.Points[0]);
                    }

                    //var CoilDiscrete = CoilDiscretes.FirstOrDefault(cd => cd.Address == args.StartingAddress);

                    //if (CoilDiscrete != null)
                    //{
                    //    CoilDiscrete.SetValue(args.Points[0]);
                    //}
                }
            };
            Storage.HoldingRegisters.StorageOperationOccurred += (sender, args) =>
            {
                if (args.Operation == PointOperation.Write)
                {
                    var WriteStart = args.StartingAddress;
                    var WriteEnd = WriteStart + (args.Points.Length - 1);

                   // Console.WriteLine("WriteStart:" + WriteStart.ToString());
                   // Console.WriteLine("WriteEnd:" + WriteEnd.ToString());

                    // var HoldingRegister = HoldingRegisters.FirstOrDefault(cd => cd.Address == args.StartingAddress);

                    var Search = HoldingRegisters.Where(HoldingRegister =>
                    {
                        var HoldingRegisterEnd = HoldingRegister.Address + (HoldingRegister.Points - 1);

                        return HoldingRegister.Address <= WriteEnd && WriteStart <= HoldingRegisterEnd;
                    });

                    foreach(var HoldingRegister in Search)
                    {
                       // Console.WriteLine("HoldingRegister Address:" + HoldingRegister.Address.ToString());
                      //  Console.WriteLine("HoldingRegister Length:" + HoldingRegister.Points.Value.ToString());

                        Task.Run(() => HoldingRegister.OnExternalWrite());
                    }

                   // Console.WriteLine("----");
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

                        Search = new ModbusSlaveCoilDiscrete(CoilDiscrete.Id, Storage);
                        Search.UpdateProperties(CoilDiscrete);
                        Search.EventsUpdated += OnEventsUpdated;
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        NewCoilDiscretes.Add(Search);
                    }
                    else
                    {
                        Search.UpdateProperties(CoilDiscrete);
                    }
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

                        Search = new ModbusSlaveCoilInput(CoilInput.Id, Storage);
                        Search.UpdateProperties(CoilInput);
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        NewCoilInputs.Add(Search);
                    }
                    else
                    {
                        Search.UpdateProperties(CoilInput);
                    }
                }

                if (NewCoilInputs.Count() > 0)
                {
                    var list = CoilInputs.ToList();
                    list.AddRange(NewCoilInputs);
                    CoilInputs = list.ToArray();
                    EventsUpdatedFlag = true;
                }
            }

            if (theNewProperties.HoldingRegisters != null)
            {
                List<ModbusSlaveHoldingRegister> NewHoldingRegisters = new List<ModbusSlaveHoldingRegister>();

                foreach (ModbusSlaveHoldingRegister HoldingRegister in theNewProperties.HoldingRegisters)
                {
                    ModbusSlaveHoldingRegister Search = HoldingRegisters.FirstOrDefault(ds => ds.Id == HoldingRegister.Id);

                    if (Search == null)
                    {
                        if (HoldingRegister.Address == null || HoldingRegister.Points == null)
                        {
                            continue;
                        }

                        Search = new ModbusSlaveHoldingRegister(HoldingRegister.Id, Storage);
                        Search.UpdateProperties(HoldingRegister);
                        Search.EventsUpdated += OnEventsUpdated;
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        NewHoldingRegisters.Add(Search);
                    }
                    else
                    {
                        Search.UpdateProperties(HoldingRegister);
                    }
                }

                if (NewHoldingRegisters.Count() > 0)
                {
                    var list = HoldingRegisters.ToList();
                    list.AddRange(NewHoldingRegisters);
                    HoldingRegisters = list.ToArray();
                    EventsUpdatedFlag = true;
                    SubsUpdatedFlag = true;
                }
            }

            if (theNewProperties.InputRegisters != null)
            {
                List<ModbusSlaveInputRegister> NewInputRegisters = new List<ModbusSlaveInputRegister>();

                foreach (ModbusSlaveInputRegister InputRegister in theNewProperties.InputRegisters)
                {
                    ModbusSlaveInputRegister Search = InputRegisters.FirstOrDefault(ds => ds.Id == InputRegister.Id);

                    if (Search == null)
                    {
                        if (InputRegister.Address == null || InputRegister.Points == null)
                        {
                            continue;
                        }

                        Search = new ModbusSlaveInputRegister(InputRegister.Id, Storage);
                        Search.UpdateProperties(InputRegister);
                        Search.SubscriptionsUpdated += OnSubscriptionsUpdated;
                        NewInputRegisters.Add(Search);
                    }
                    else
                    {
                        Search.UpdateProperties(InputRegister);
                    }
                }

                if (NewInputRegisters.Count() > 0)
                {
                    var list = InputRegisters.ToList();
                    list.AddRange(NewInputRegisters);
                    InputRegisters = list.ToArray();
                    EventsUpdatedFlag = true;
                }
            }

            if (EventsUpdatedFlag)
            {
                OnEventsUpdated();
            }

            if(SubsUpdatedFlag)
            {
                OnSubscriptionsUpdated();
            }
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
                CoilDiscrete.EventsUpdated -= OnEventsUpdated;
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

        internal bool Delete(ModbusSlaveHoldingRegister theModbusSlaveCoilDiscrete)
        {
            ModbusSlaveHoldingRegister HoldingRegister = HoldingRegisters.FirstOrDefault(c => c.Id == theModbusSlaveCoilDiscrete.Id);

            if (HoldingRegister != null)
            {
                HoldingRegister.EventsUpdated -= OnEventsUpdated;
                HoldingRegister.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                var cd = HoldingRegisters.ToList();
                cd.Remove(HoldingRegister);
                HoldingRegisters = cd.ToArray();
                OnEventsUpdated();
                OnSubscriptionsUpdated();
                return true;
            }
            else
            {
                return false;
            }
        }

        internal bool Delete(ModbusSlaveInputRegister theModbusSlaveCoilDiscrete)
        {
            ModbusSlaveInputRegister InputRegister = InputRegisters.FirstOrDefault(c => c.Id == theModbusSlaveCoilDiscrete.Id);

            if (InputRegister != null)
            {
                InputRegister.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                var cd = InputRegisters.ToList();
                cd.Remove(InputRegister);
                InputRegisters = cd.ToArray();
                OnSubscriptionsUpdated();
                return true;
            }
            else
            {
                return false;
            }
        }

        internal void Destroy()
        {
            foreach (var CoilDiscrete in CoilDiscretes)
            {
                CoilDiscrete.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                CoilDiscrete.EventsUpdated -= OnEventsUpdated;
            }
            CoilDiscretes = new ModbusSlaveCoilDiscrete[0];

            foreach (var CoilInput in CoilInputs)
            {
                CoilInput.SubscriptionsUpdated -= OnSubscriptionsUpdated;
            }
            CoilInputs = new ModbusSlaveCoilInput[0];

            foreach (var HoldingRegister in HoldingRegisters)
            {
                HoldingRegister.EventsUpdated -= OnEventsUpdated;
                HoldingRegister.SubscriptionsUpdated -= OnSubscriptionsUpdated;
            }
            HoldingRegisters = new ModbusSlaveHoldingRegister[0];

            foreach (var InputRegister in InputRegisters)
            {
                InputRegister.SubscriptionsUpdated -= OnSubscriptionsUpdated;
            }
            InputRegisters = new ModbusSlaveInputRegister[0];
        }
    }
}
