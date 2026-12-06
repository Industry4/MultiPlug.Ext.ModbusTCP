using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MultiPlug.Ext.ModbusTCP.Components.Utils;
using MultiPlug.Ext.ModbusTCP.Diagnostics;
using NModbus;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    internal class ModbusSlaveConnection
    {
        private TcpListener m_SlaveTcpListener = null;
        private IModbusTcpSlaveNetwork m_SlaveNetwork = null;
        private CancellationTokenSource m_ListenAsyncCancellationToken;
        private Task m_ListenAsyncTask;

        internal event Action<EventLogEntryCodes, string[]> LogAlways;
#pragma warning disable 67
        internal event Action<EventLogEntryCodes, string[]> LogBasic;
        internal event Action<EventLogEntryCodes, string[]> LogVerbose;
#pragma warning restore 67

        internal void Close()
        {
            if (m_SlaveTcpListener != null)
            {
                m_ListenAsyncCancellationToken.Cancel();
                m_SlaveTcpListener.Stop();
                m_SlaveTcpListener = null;
            }
        }

        internal void Connect(ModbusSlaveDataStore[] theDataStores, int theNicIndex, string theIPAddress, int thePort)
        {
            Close();

            if (theDataStores.Length == 0)
            {
                return;
            }

            string IPAddressString = theIPAddress;

            var IPAddressList = LocalIPAddressList.Get();

            // If the IPAddress has been updated, we attempt to update it using the NIC index
            if (IPAddressList.Contains(theIPAddress) == false) 
            {
                if (theNicIndex < IPAddressList.Length)
                {
                    IPAddressString = IPAddressList[theNicIndex];
                    LogAlways?.Invoke(EventLogEntryCodes.ModbusSlaveLocalIPAddressUpdated, new string[] { theIPAddress });
                }
                else
                {
                    LogAlways?.Invoke(EventLogEntryCodes.ModbusSlaveLocalIPAddressUpdateFailed, new string[] { theIPAddress });
                    return;
                }
            }

            IPAddress IPAddress;

            if (IPAddress.TryParse(IPAddressString, out IPAddress) == false)
            {
                LogAlways?.Invoke(EventLogEntryCodes.ModbusSlaveLocalIPAddressParse, null);
                return;
            }

            try
            {
                m_SlaveTcpListener = new TcpListener(IPAddress, thePort);
                m_SlaveTcpListener.Start();

                ModbusFactory Factory = new ModbusFactory();
                m_SlaveNetwork = Factory.CreateSlaveNetwork(m_SlaveTcpListener);

                foreach (var DataStoresAddresse in theDataStores)
                {
                    m_SlaveNetwork.AddSlave(Factory.CreateSlave(DataStoresAddresse.Address.Value, DataStoresAddresse.Storage));
                }

                m_ListenAsyncCancellationToken = new CancellationTokenSource();

                m_ListenAsyncTask = m_SlaveNetwork.ListenAsync(m_ListenAsyncCancellationToken.Token);
            }
            catch(Exception theException)
            {
                LogAlways?.Invoke(EventLogEntryCodes.ModbusSlaveSocketBindException, new string[] { theException.Message });
            }
        }

        internal bool ReadCoilDiscretesPoint(byte theAddress, ushort thePointAddress)
        {
            try
            {
                if(m_SlaveNetwork != null)
                {
                    var result = m_SlaveNetwork.GetSlave(theAddress).DataStore.CoilDiscretes.ReadPoints(thePointAddress, 1);
                    return result[0];
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        internal bool ReadCoilInputPoint(byte theAddress, ushort thePointAddress)
        {
            try
            {
                if (m_SlaveNetwork != null)
                {
                    var result = m_SlaveNetwork.GetSlave(theAddress).DataStore.CoilInputs.ReadPoints(thePointAddress, 1);
                    return result[0];
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
