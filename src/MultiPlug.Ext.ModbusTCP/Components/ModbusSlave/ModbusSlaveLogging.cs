using MultiPlug.Base.Exchange.API;
using MultiPlug.Ext.ModbusTCP.Diagnostics;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    internal class ModbusSlaveLogging
    {
        private ILoggingService m_LoggingService;

        internal ModbusSlaveLogging(ILoggingService theLoggingService)
        {
            this.m_LoggingService = theLoggingService;
        }

        internal void Init(int theLoggingLevel, ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            theConnection.LogAlways += OnWriteEntry;

            SetLoggingLevel(0, theLoggingLevel, theDataStores, theConnection);
        }

        internal void Destroy(int theLoggingLevel, ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            theConnection.LogAlways -= OnWriteEntry;

            SetLoggingLevel(theLoggingLevel, 0, theDataStores, theConnection);
        }

        internal void SetLoggingLevel(int theFromLoggingLevel, int theToLoggingLevel, ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            switch (theToLoggingLevel)
            {
                case 0:
                    switch (theFromLoggingLevel)
                    {
                        case 1: // From 1 to 0
                            RemoveBasicLogging(theDataStores, theConnection);
                            break;
                        case 2: // From 2 to 0
                            RemoveBasicLogging(theDataStores, theConnection);
                            RemovedVerboseLogging(theDataStores, theConnection);
                            break;
                        case 3: // From 3 to 0
                            RemoveBasicLogging(theDataStores, theConnection);
                            RemovedVerboseLogging(theDataStores, theConnection);
                            RemovedVerboseExtremeLogging(theDataStores, theConnection);
                            break;
                    }
                    break;
                case 1:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 1
                            AddBasicLogging(theDataStores, theConnection);
                            break;
                        case 2: // From 2 to 1
                            RemovedVerboseLogging(theDataStores, theConnection);
                            break;
                        case 3: // From 3 to 1
                            break;
                    }
                    break;
                case 2:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 2
                            AddBasicLogging(theDataStores, theConnection);
                            AddVerboseLogging(theDataStores, theConnection);
                            break;
                        case 1: // From 1 to 2
                            AddVerboseLogging(theDataStores, theConnection);
                            break;
                        case 3: // From 3 to 2
                            RemovedVerboseExtremeLogging(theDataStores, theConnection);
                            break;
                    }
                    break;
                case 3:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 3
                            AddBasicLogging(theDataStores, theConnection);
                            AddVerboseLogging(theDataStores, theConnection);
                            AddVerboseExtremeLogging(theDataStores, theConnection);
                            break;
                        case 1: // From 1 to 3
                            AddVerboseLogging(theDataStores, theConnection);
                            AddVerboseExtremeLogging(theDataStores, theConnection);
                            break;
                        case 2: // From 2 to 3
                            AddVerboseExtremeLogging(theDataStores, theConnection);
                            break;
                    }
                    break;
            }
        }

        internal void Destroy(int theFromLoggingLevel, ModbusSlaveDataStore dataStore)
        {
            SetLoggingLevel(theFromLoggingLevel, 0, new ModbusSlaveDataStore[] { dataStore }, null);
        }

        private void AddBasicLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            if (theConnection != null)
            {
                theConnection.LogBasic += OnWriteEntry;
            }

            foreach(ModbusSlaveDataStore DataStore in theDataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred += OnCoilDiscretes_StorageOperationOccurredWrite;
                DataStore.Storage.CoilInputs.StorageOperationOccurred += OnCoilInputs_StorageOperationOccurredWrite;
                DataStore.Storage.InputRegisters.StorageOperationOccurred += OnInputRegisters_StorageOperationOccurredWrite;
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred += OnHoldingRegisters_StorageOperationOccurredWrite;

                foreach (var HoldingRegister in DataStore.HoldingRegisters)
                {
                    HoldingRegister.LogBasic += OnWriteEntry;
                }
                foreach(var CoilDiscrete in DataStore.CoilDiscretes)
                {
                    CoilDiscrete.LogBasic += OnWriteEntry;
                }
            }
        }

        private void RemoveBasicLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            if (theConnection != null)
            {
                theConnection.LogBasic -= OnWriteEntry;
            }

            foreach (ModbusSlaveDataStore DataStore in theDataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred -= OnCoilDiscretes_StorageOperationOccurredWrite;
                DataStore.Storage.CoilInputs.StorageOperationOccurred -= OnCoilInputs_StorageOperationOccurredWrite;
                DataStore.Storage.InputRegisters.StorageOperationOccurred -= OnInputRegisters_StorageOperationOccurredWrite;
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred -= OnHoldingRegisters_StorageOperationOccurredWrite;

                foreach (var HoldingRegister in DataStore.HoldingRegisters)
                {
                    HoldingRegister.LogBasic -= OnWriteEntry;
                }
                foreach (var CoilDiscrete in DataStore.CoilDiscretes)
                {
                    CoilDiscrete.LogBasic -= OnWriteEntry;
                }
            }
        }

        private void AddVerboseLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            foreach (ModbusSlaveDataStore DataStore in theDataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred += OnCoilDiscretes_StorageOperationOccurredRead;
                DataStore.Storage.CoilInputs.StorageOperationOccurred += OnCoilInputs_StorageOperationOccurredRead;
                DataStore.Storage.InputRegisters.StorageOperationOccurred += OnInputRegisters_StorageOperationOccurredRead;
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred += OnHoldingRegisters_StorageOperationOccurredRead;

                foreach (var HoldingRegister in DataStore.HoldingRegisters)
                {
                    HoldingRegister.LogVerbose += OnWriteEntry;
                }
                foreach (var CoilDiscrete in DataStore.CoilDiscretes)
                {
                    CoilDiscrete.LogVerbose += OnWriteEntry;
                }
            }
            if(theConnection != null)
            {
                theConnection.LogVerbose += OnWriteEntry;
            }
        }

        private void RemovedVerboseLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
            foreach (ModbusSlaveDataStore DataStore in theDataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred -= OnCoilDiscretes_StorageOperationOccurredRead;
                DataStore.Storage.CoilInputs.StorageOperationOccurred -= OnCoilInputs_StorageOperationOccurredRead;
                DataStore.Storage.InputRegisters.StorageOperationOccurred -= OnInputRegisters_StorageOperationOccurredRead;
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred -= OnHoldingRegisters_StorageOperationOccurredRead;

                foreach (var HoldingRegister in DataStore.HoldingRegisters)
                {
                    HoldingRegister.LogVerbose -= OnWriteEntry;
                }
                foreach (var CoilDiscrete in DataStore.CoilDiscretes)
                {
                    CoilDiscrete.LogVerbose -= OnWriteEntry;
                }
            }
            if (theConnection != null)
            {
                theConnection.LogVerbose -= OnWriteEntry;
            }
        }

        private void AddVerboseExtremeLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
        }

        private void RemovedVerboseExtremeLogging(ModbusSlaveDataStore[] theDataStores, ModbusSlaveConnection theConnection)
        {
        }

        private void OnCoilInputs_StorageOperationOccurredWrite(object sender, StorageEventArgs<bool> e)
        {
            if( e.Operation == PointOperation.Write)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilInputStorageOperationOccurredWrite, new string[] { e.Points[0] ? "true" : "false", e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnCoilInputs_StorageOperationOccurredRead(object sender, StorageEventArgs<bool> e)
        {
            if (e.Operation == PointOperation.Read)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilInputStorageOperationOccurredRead, new string[] { e.Points[0] ? "true" : "false", e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnCoilDiscretes_StorageOperationOccurredWrite(object sender, StorageEventArgs<bool> e)
        {
            if (e.Operation == PointOperation.Write)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilDiscreteStorageOperationOccurredWrite, new string[]{ e.Points[0] ? "true" : "false", e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnCoilDiscretes_StorageOperationOccurredRead(object sender, StorageEventArgs<bool> e)
        {
            if (e.Operation == PointOperation.Read)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilDiscreteStorageOperationOccurredRead, new string[] { e.Points[0] ? "true" : "false", e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnHoldingRegisters_StorageOperationOccurredWrite(object sender, StorageEventArgs<ushort> e)
        {
            if (e.Operation == PointOperation.Write)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.HoldingRegisterStorageOperationOccurredWrite, new string[] { e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnHoldingRegisters_StorageOperationOccurredRead(object sender, StorageEventArgs<ushort> e)
        {
            if (e.Operation == PointOperation.Read)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.HoldingRegisterStorageOperationOccurredRead, new string[] { e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnInputRegisters_StorageOperationOccurredWrite(object sender, StorageEventArgs<ushort> e)
        {
            if (e.Operation == PointOperation.Write)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.InputRegisterStorageOperationOccurredWrite, new string[] { e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnInputRegisters_StorageOperationOccurredRead(object sender, StorageEventArgs<ushort> e)
        {
            if (e.Operation == PointOperation.Read)
            {
                m_LoggingService.WriteEntry((uint)EventLogEntryCodes.InputRegisterStorageOperationOccurredRead, new string[] { e.StartingAddress.ToString(), e.Points.Length.ToString() });
            }
        }

        private void OnWriteEntry(EventLogEntryCodes theEventLogEntryCode, string[] theData)
        {
            m_LoggingService.WriteEntry((uint)theEventLogEntryCode, theData);
        }
    }
}
