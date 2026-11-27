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

        internal void SetLoggingLevel(int theFromLoggingLevel, int theToLoggingLevel, ModbusSlaveDataStore[] theDataStores)
        {
            switch (theToLoggingLevel)
            {
                case 0:
                    switch (theFromLoggingLevel)
                    {
                        case 1: // From 1 to 0
                            RemoveBasicLogging(theDataStores);
                            break;
                        case 2: // From 2 to 0
                            RemoveBasicLogging(theDataStores);
                            RemovedVerboseLogging(theDataStores);
                            break;
                        case 3: // From 3 to 0
                            RemoveBasicLogging(theDataStores);
                            RemovedVerboseLogging(theDataStores);
                            RemovedVerboseExtremeLogging(theDataStores);
                            break;
                    }
                    break;
                case 1:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 1
                            AddBasicLogging(theDataStores);
                            break;
                        case 2: // From 2 to 1
                            RemovedVerboseLogging(theDataStores);
                            break;
                        case 3: // From 3 to 1
                            break;
                    }
                    break;
                case 2:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 2
                            AddBasicLogging(theDataStores);
                            AddVerboseLogging(theDataStores);
                            break;
                        case 1: // From 1 to 2
                            AddVerboseLogging(theDataStores);
                            break;
                        case 3: // From 3 to 2
                            RemovedVerboseExtremeLogging(theDataStores);
                            break;
                    }
                    break;
                case 3:
                    switch (theFromLoggingLevel)
                    {
                        case 0: // From 0 to 3
                            AddBasicLogging(theDataStores);
                            AddVerboseLogging(theDataStores);
                            AddVerboseExtremeLogging(theDataStores);
                            break;
                        case 1: // From 1 to 3
                            AddVerboseLogging(theDataStores);
                            AddVerboseExtremeLogging(theDataStores);
                            break;
                        case 2: // From 2 to 3
                            AddVerboseExtremeLogging(theDataStores);
                            break;
                    }
                    break;
            }
        }

        private void AddVerboseExtremeLogging(ModbusSlaveDataStore[] dataStores)
        {
        }

        private void AddVerboseLogging(ModbusSlaveDataStore[] DataStores)
        {
            foreach (ModbusSlaveDataStore DataStore in DataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred += OnCoilDiscretes_StorageOperationOccurred;
                // Read Only
                DataStore.Storage.CoilInputs.StorageOperationOccurred += OnCoilInputs_StorageOperationOccurred;
                // Read Only
                DataStore.Storage.InputRegisters.StorageOperationOccurred += OnInputRegisters_StorageOperationOccurred;
                // Read/Write
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred += OnHoldingRegisters_StorageOperationOccurred;
            }
        }

        private void OnCoilInputs_StorageOperationOccurred(object sender, StorageEventArgs<bool> e)
        {
            switch (e.Operation)
            {
                case PointOperation.Read:
                    m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilInputStorageOperationOccurredRead);
                    break;
                case PointOperation.Write:
                    m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilInputStorageOperationOccurredWrite, new string[] { e.Points[0] == true ? "true" : "false" });
                    break;
            }
        }

        private void OnCoilDiscretes_StorageOperationOccurred(object sender, StorageEventArgs<bool> e)
        {
            switch(e.Operation)
            {
                case PointOperation.Read:
                    m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilDiscreteStorageOperationOccurredRead);
                    break;
                case PointOperation.Write:
                    m_LoggingService.WriteEntry((uint)EventLogEntryCodes.CoilDiscreteStorageOperationOccurredWrite, new string[]{ e.Points[0] == true ? "true" : "false" } );
                    break;
            }

        }

        private void OnHoldingRegisters_StorageOperationOccurred(object sender, StorageEventArgs<ushort> e)
        {
        }

        private void OnInputRegisters_StorageOperationOccurred(object sender, StorageEventArgs<ushort> e)
        {
        }

        private void AddBasicLogging(ModbusSlaveDataStore[] dataStores)
        {
        }

        private void RemovedVerboseExtremeLogging(ModbusSlaveDataStore[] dataStores)
        {
        }

        private void RemovedVerboseLogging(ModbusSlaveDataStore[] theDataStores)
        {
            foreach (ModbusSlaveDataStore DataStore in theDataStores)
            {
                DataStore.Storage.CoilDiscretes.StorageOperationOccurred -= OnCoilDiscretes_StorageOperationOccurred;
                DataStore.Storage.CoilInputs.StorageOperationOccurred -= OnCoilInputs_StorageOperationOccurred;
                DataStore.Storage.InputRegisters.StorageOperationOccurred -= OnInputRegisters_StorageOperationOccurred;
                DataStore.Storage.HoldingRegisters.StorageOperationOccurred -= OnHoldingRegisters_StorageOperationOccurred;
            }
        }

        private void RemoveBasicLogging(ModbusSlaveDataStore[] dataStores)
        {
        }
    }
}
