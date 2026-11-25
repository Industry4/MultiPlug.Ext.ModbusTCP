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
            Array.ForEach(Slaves, s => EventsList.AddRange(s.DataStores.SelectMany(ds => ds.CoilDiscretes.Select(cd => cd.Event))));
            Events = EventsList.ToArray();
            EventsUpdated?.Invoke();
        }

        private void OnSubscriptionsUpdated()
        {
            List<Subscription> SubscriptionList = new List<Subscription>();
            Array.ForEach(Slaves, s => SubscriptionList.AddRange(s.DataStores.SelectMany(ds => ds.CoilDiscretes.SelectMany(cd => cd.Subscriptions))));
            Array.ForEach(Slaves, s => SubscriptionList.AddRange(s.DataStores.SelectMany(ds => ds.CoilInputs.SelectMany(cd => cd.Subscriptions))));
            Subscriptions = SubscriptionList.ToArray();
            SubscriptionsUpdated?.Invoke();
        }

        //internal void Add(SocketEndpointComponent[] theSocketClientComponents)
        //{
        //    foreach (SocketEndpointComponent SocketClientComponent in theSocketClientComponents)
        //    {
        //        SocketClientComponent.SubscriptionsUpdated += OnSubscriptionsUpdated;
        //        SocketClientComponent.EventsUpdated += OnEventsUpdated;

        //        var SocketEndpointsList = new List<SocketEndpointComponent>(SocketEndpoints);
        //        SocketEndpointsList.Add(SocketClientComponent);
        //        SocketEndpoints = SocketEndpointsList.ToArray();
        //    }
        //}

        //internal void SocketEndpointDisconnectClient(string theSocketEndpointGuid, string theClientGuidToDelete)
        //{
        //    SocketEndpointComponent SocketEndpoint = SocketEndpoints.FirstOrDefault(e => e.Guid == theSocketEndpointGuid);

        //    if (SocketEndpoint != null)
        //    {
        //        SocketEndpoint.DisconnectClient(theClientGuidToDelete);
        //    }
        //}

        //internal void Remove(SocketEndpointComponent[] theSocketClientComponents)
        //{
        //    foreach (SocketEndpointComponent SocketEndpointComponent in theSocketClientComponents)
        //    {
        //        SocketEndpointComponent.SubscriptionsUpdated -= OnSubscriptionsUpdated;
        //        SocketEndpointComponent.EventsUpdated -= OnEventsUpdated;
        //        SocketEndpointComponent.Shutdown();
        //        SocketEndpointComponent.Dispose();

        //        var SocketEndpointsList = new List<SocketEndpointComponent>(SocketEndpoints);
        //        SocketEndpointsList.Remove(SocketEndpointComponent);

        //        SocketEndpoints = SocketEndpointsList.ToArray();
        //    }

        //    if (theSocketClientComponents.Any())
        //    {
        //        OnSubscriptionsUpdated();
        //        OnEventsUpdated();
        //    }
        //}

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

        //internal void Update(SocketEndpointProperties[] theSocketEndpointProperties)
        //{
            //foreach (SocketEndpointProperties SocketEndpointProperties in theSocketEndpointProperties)
            //{
            //    SocketEndpointComponent SocketEndpoint = SocketEndpoints.FirstOrDefault(e => e.Guid == SocketEndpointProperties.Guid);

            //    if (SocketEndpoint != null)
            //    {
            //        SocketEndpoint.UpdateProperties(SocketEndpointProperties);
            //    }
            //    else
            //    {
            //        if (!string.IsNullOrEmpty(SocketEndpointProperties.Guid))
            //        {
            //            var Logger = MultiPlugServices.Logging.New(SocketEndpointProperties.Guid, Diagnostics.EventLogDefinitions.DefinitionsId);
            //            SocketEndpoint = new SocketEndpointComponent(SocketEndpointProperties.Guid, Logger);
            //            Add(new SocketEndpointComponent[] { SocketEndpoint });
            //            SocketEndpoint.UpdateProperties(SocketEndpointProperties);
            //            SocketEndpoint.Start(m_MultiPlugStarted);
            //        }

            //    }
            //}
        //}

        internal void RemoveSocketEndpointSubcription(string theSocketEndpointGuid, string theSubcriptionGuid)
        {
            //SocketEndpointComponent SocketEndpoint = SocketEndpoints.FirstOrDefault(e => e.Guid == theSocketEndpointGuid);

            //if (SocketEndpoint != null)
            //{
            //    SocketEndpoint.RemoveSubcription(theSubcriptionGuid);
            //}
        }

        internal void Add(ModbusSlaveComponent[] theModbusSlaveComponents)
        {
            foreach (var item in theModbusSlaveComponents)
            {
                item.SubscriptionsUpdated += OnSubscriptionsUpdated;
                item.EventsUpdated += OnEventsUpdated;

                var SocketClientsAdd = new List<ModbusSlaveComponent>(Slaves);
                SocketClientsAdd.Add(item);
                Slaves = SocketClientsAdd.ToArray();
            }
        }

        //internal void Remove(SocketClientComponent[] theSocketClientComponents)
        //{
        //    foreach (SocketClientComponent SocketClientComponent in theSocketClientComponents)
        //    {
        //        SocketClientComponent.SubscriptionsUpdated -= OnSubscriptionsUpdated;
        //        SocketClientComponent.EventsUpdated -= OnEventsUpdated;
        //        SocketClientComponent.Shutdown();
        //        SocketClientComponent.Dispose();

        //        var SocketClientsList = new List<SocketClientComponent>(SocketClients);
        //        SocketClientsList.Remove(SocketClientComponent);

        //        SocketClients = SocketClientsList.ToArray();
        //    }

        //    if (theSocketClientComponents.Any())
        //    {
        //        OnSubscriptionsUpdated();
        //        OnEventsUpdated();
        //    }
        //}

        internal void Update(ModbusSlaveProperties[] theSocketClientProperties)
        {
            foreach (var item in theSocketClientProperties)
            {
                ModbusSlaveComponent SocketClient = Slaves.FirstOrDefault(c => c.Guid == item.Guid);

                if (SocketClient != null)
                {
                    SocketClient.UpdateProperties(item);
                }
                else
                {
                    if (!string.IsNullOrEmpty(item.Guid))
                    {
                        var Logger = MultiPlugServices.Logging.New(item.Guid, Diagnostics.EventLogDefinitions.DefinitionsId);
                        SocketClient = new ModbusSlaveComponent(item.Guid, Logger);
                        Add(new ModbusSlaveComponent[] { SocketClient });
                        SocketClient.UpdateProperties(item);
                        //SocketClient.Start(m_MultiPlugStarted);
                    }
                }
            }
        }

        //internal void RemoveSocketClientSubscription(string theSocketClientGuid, string theSubcriptionGuid)
        //{
        //    SocketClientComponent SocketClient = SocketClients.FirstOrDefault(c => c.Guid == theSocketClientGuid);

        //    if (SocketClient != null)
        //    {
        //        SocketClient.RemoveSubcription(theSubcriptionGuid);
        //    }
        //}

        //internal void RemoveSocketEndpointEchoRequest(string theSocketEndpointGuid, string theId)
        //{
        //    SocketEndpointComponent SocketEndpoint = SocketEndpoints.FirstOrDefault(e => e.Guid == theSocketEndpointGuid);

        //    if (SocketEndpoint != null)
        //    {
        //        SocketEndpoint.RemoveEchoRequest(theId);
        //    }
        //}

        //internal void RemoveSocketClientEchoRequest(string theSocketClientGuid, string theId)
        //{
        //    SocketClientComponent SocketClient = SocketClients.FirstOrDefault(e => e.Guid == theSocketClientGuid);

        //    if (SocketClient != null)
        //    {
        //        SocketClient.RemoveEchoRequest(theId);
        //    }
        //}
    }
}
