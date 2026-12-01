using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
using MultiPlug.Base;
using MultiPlug.Base.Exchange;
using MultiPlug.Base.Exchange.API;
using MultiPlug.Ext.ModbusTCP.Components.ModbusMaster;
using MultiPlug.Ext.ModbusTCP.Components.ModbusSlave;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP
{
    internal class Core : MultiPlugBase
    {
        private static Core m_Instance = null;

        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        internal Subscription[] Subscriptions { get; private set; } = new Subscription[0];
        internal Event[] Events { get; private set; } = new Event[0];

        public static Core Instance
        {
            get
            {
                if (m_Instance == null)
                {
                    m_Instance = new Core();
                }
                return m_Instance;
            }
        }

        [DataMember]
        public ModbusMasterComponent[] Masters { get; set; } = new ModbusMasterComponent[0];
        [DataMember]
        public ModbusSlaveComponent[] Slaves { get; set; } = new ModbusSlaveComponent[0];
        internal IMultiPlugServices MultiPlugServices { get; set; }

        private void OnEventsUpdated()
        {
            List<Event> EventsList = new List<Event>();

            foreach(var Slave in Slaves)
            {
                foreach(var DataStore in Slave.DataStores)
                {
                    foreach(var CoilDiscrete in DataStore.CoilDiscretes)
                    {
                        EventsList.Add(CoilDiscrete.Event);
                    }
                    foreach (var HoldingRegister in DataStore.HoldingRegisters)
                    {
                        EventsList.Add(HoldingRegister.Event);
                    }
                }
            }

            Events = EventsList.ToArray();
            EventsUpdated?.Invoke();
        }

        private void OnSubscriptionsUpdated()
        {
            List<Subscription> SubscriptionList = new List<Subscription>();

            foreach (var Slave in Slaves)
            {
                foreach (var DataStore in Slave.DataStores)
                {
                    foreach (var CoilDiscrete in DataStore.CoilDiscretes)
                    {
                        SubscriptionList.AddRange(CoilDiscrete.Subscriptions);
                    }
                    foreach (var CoilInputs in DataStore.CoilInputs)
                    {
                        SubscriptionList.AddRange(CoilInputs.Subscriptions);
                    }
                    foreach (var HoldingRegister in DataStore.HoldingRegisters)
                    {
                        SubscriptionList.AddRange(HoldingRegister.Subscriptions);
                    }
                    foreach (var InputRegister in DataStore.InputRegisters)
                    {
                        SubscriptionList.AddRange(InputRegister.Subscriptions);
                    }
                }
            }
            Subscriptions = SubscriptionList.ToArray();
            SubscriptionsUpdated?.Invoke();
        }

        internal void Start()
        {
           // m_MultiPlugStarted = true;

            //Array.ForEach(SocketEndpoints, s => s.Start(m_MultiPlugStarted));
            //Array.ForEach(SocketClients, s => s.Start(m_MultiPlugStarted));
        }

        internal void Shutdown()
        {
            //Array.ForEach(SocketEndpoints, s => s.Shutdown());
            //Array.ForEach(SocketClients, s => s.Shutdown());
        }

        internal void Add(ModbusSlaveComponent[] theModbusSlaveComponents)
        {
            foreach (var ModbusSlaveComponent in theModbusSlaveComponents)
            {
                ModbusSlaveComponent.SubscriptionsUpdated += OnSubscriptionsUpdated;
                ModbusSlaveComponent.EventsUpdated += OnEventsUpdated;

                var SocketClientsAdd = new List<ModbusSlaveComponent>(Slaves)
                {
                    ModbusSlaveComponent
                };
                Slaves = SocketClientsAdd.ToArray();
            }
        }

        internal void Update(ModbusSlaveProperties[] theSocketClientProperties)
        {
            foreach (var item in theSocketClientProperties)
            {
                ModbusSlaveComponent ModbusSlave = Slaves.FirstOrDefault(c => c.Guid == item.Guid);

                if (ModbusSlave != null)
                {
                    ModbusSlave.UpdateProperties(item);
                }
                else
                {
                    if (!string.IsNullOrEmpty(item.Guid))
                    {
                        var Logger = MultiPlugServices.Logging.New(item.Guid, Diagnostics.EventLogDefinitions.DefinitionsId);
                        ModbusSlave = new ModbusSlaveComponent(item.Guid, Logger);
                        Add(new ModbusSlaveComponent[] { ModbusSlave });
                        ModbusSlave.UpdateProperties(item);
                        //SocketClient.Start(m_MultiPlugStarted);
                    }
                }
            }
        }

        internal bool Delete(ModbusSlaveComponent theModbusSlaveComponent)
        {
            ModbusSlaveComponent ModbusSlave = Slaves.FirstOrDefault(c => c.Guid == theModbusSlaveComponent.Guid);

            if(ModbusSlave != null)
            {
                ModbusSlave.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                ModbusSlave.EventsUpdated -= OnEventsUpdated;
                ModbusSlave.Destroy();
                var s = Slaves.ToList();
                s.Remove(ModbusSlave);
                Slaves = s.ToArray();
                OnEventsUpdated();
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
