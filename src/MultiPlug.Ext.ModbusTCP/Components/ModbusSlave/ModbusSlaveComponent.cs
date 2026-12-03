using System;
using System.Linq;
using System.Collections.Generic;
using MultiPlug.Base.Exchange.API;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Models.Components;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    public class ModbusSlaveComponent : ModbusSlaveProperties
    {
        internal event Action EventsUpdated;
        internal event Action SubscriptionsUpdated;

        readonly ILoggingService m_LoggingService;

        readonly ModbusSlaveConnection Connection = new ModbusSlaveConnection();
        private ModbusSlaveLogging m_Logging;

        internal string LogEventId
        {
            get
            {
                return m_LoggingService.EventId;
            }
        }

        internal string Log { get { return string.Join(Environment.NewLine, m_LoggingService.Read()) + Environment.NewLine; } }

        public ModbusSlaveComponent()
        {
            // For Serialization
        }
        internal ModbusSlaveComponent(string theGuid, ILoggingService theLoggingService)
        {
            Guid = theGuid;
            m_LoggingService = theLoggingService;
            m_Logging = new ModbusSlaveLogging(theLoggingService);

            Port = 502;
            NICIndex = -1;
            DataStores = new ModbusSlaveDataStore[0];
            LoggingLevel = 0;
        }

        internal void UpdateProperties(ModbusSlaveProperties theNewProperties)
        {
            if (theNewProperties.Guid == null || theNewProperties.Guid != Guid)
            {
                return;
            }

            if (theNewProperties.IPAddress != null && theNewProperties.IPAddress != IPAddress)
            {
                IPAddress = theNewProperties.IPAddress;
                //ForceInitialise = true;
            }

            if (theNewProperties.Port != null && theNewProperties.Port != -1 && theNewProperties.Port != Port)
            {
                Port = theNewProperties.Port;
                //ForceInitialise = true;
            }
            if (theNewProperties.LoggingLevel != null && theNewProperties.LoggingLevel != LoggingLevel)
            {
                m_Logging.SetLoggingLevel(LoggingLevel.Value, theNewProperties.LoggingLevel.Value, DataStores);
                LoggingLevel = theNewProperties.LoggingLevel;
            }

            if (theNewProperties.NICIndex != null && theNewProperties.NICIndex != -1 && theNewProperties.NICIndex != NICIndex)
            {
                NICIndex = theNewProperties.NICIndex;
            }

            int NICIndexSearch = LocalIPAddressList.GetIndex(IPAddress);

            if (NICIndexSearch != -1)
            {
                NICIndex = NICIndexSearch;
            }

            if (theNewProperties.DataStores != null)
            {
                List<ModbusSlaveDataStore> NewDataStores = new List<ModbusSlaveDataStore>();

                foreach (ModbusSlaveDataStore DataStore in theNewProperties.DataStores)
                {
                    if(DataStore.Address == null)
                    {
                        continue;
                    }

                    ModbusSlaveDataStore Search = DataStores.FirstOrDefault(ds => ds.Address == DataStore.Address);

                    if (Search == null)
                    {
                        Search = new ModbusSlaveDataStore(DataStore.Address, Connection);
                        NewDataStores.Add(Search);
                    }

                    Search.UpdateProperties(DataStore);

                }

                if (NewDataStores.Count() > 0)
                {
                    var list = DataStores.ToList();

                    foreach (ModbusSlaveDataStore DataStore in NewDataStores)
                    {
                        list.Add(DataStore);
                        DataStore.EventsUpdated += OnEventsUpdated;
                        DataStore.SubscriptionsUpdated += OnSubscriptionsUpdated;
                    }

                    DataStores = list.ToArray();
                    m_Logging.SetLoggingLevel(0, LoggingLevel.Value, NewDataStores.ToArray());

                    EventsUpdated?.Invoke();
                    SubscriptionsUpdated?.Invoke();
                }
            }

            Connection.Connect(DataStores, NICIndex, IPAddress, Port);
        }

        private void OnSubscriptionsUpdated()
        {
            SubscriptionsUpdated?.Invoke();
        }

        private void OnEventsUpdated()
        {
            EventsUpdated?.Invoke();
        }

        internal bool Delete(ModbusSlaveDataStore theModbusSlaveDataStore)
        {
            ModbusSlaveDataStore DataStore = DataStores.FirstOrDefault(c => c.Address == theModbusSlaveDataStore.Address);

            if (DataStore != null)
            {
                DataStore.EventsUpdated -= OnEventsUpdated;
                DataStore.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                DataStore.Destroy();
                var ds = DataStores.ToList();
                ds.Remove(DataStore);
                DataStores = ds.ToArray();
                OnEventsUpdated();
                OnSubscriptionsUpdated();
                Connection.Connect(DataStores, NICIndex, IPAddress, Port);
                return true;
            }
            else
            {
                return false;
            }
        }

        internal void Destroy()
        {
            Connection.Close();
            m_LoggingService.Delete();

            foreach (var DataStore in DataStores)
            {
                DataStore.EventsUpdated -= OnEventsUpdated;
                DataStore.SubscriptionsUpdated -= OnSubscriptionsUpdated;
                DataStore.Destroy();
            }

            DataStores = new ModbusSlaveDataStore[0];
        }

        internal void Shutdown()
        {
            Connection.Close();
        }
    }
}
