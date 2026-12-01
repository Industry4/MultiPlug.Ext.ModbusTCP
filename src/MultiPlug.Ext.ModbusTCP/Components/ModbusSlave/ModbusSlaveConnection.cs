using System.Net;
using System.Net.Sockets;
using NModbus;

namespace MultiPlug.Ext.ModbusTCP.Components.ModbusSlave
{
    internal class ModbusSlaveConnection
    {
        private TcpListener m_SlaveTcpListener = null;
        private IModbusTcpSlaveNetwork m_SlaveNetwork = null;

        internal void Close()
        {
            if (m_SlaveTcpListener != null)
            {
                m_SlaveTcpListener.Stop();
                m_SlaveTcpListener = null;
            }
        }

        internal void Connect(ModbusSlaveDataStore[] theDataStores, int? theNicIndex, string theIPAddress, int? thePort)
        {
            Close();

            if (theDataStores.Length == 0)
            {
                return;
            }

            IPAddress address = IPAddress.Parse(theIPAddress);

            m_SlaveTcpListener = new TcpListener(address, thePort.Value);
            m_SlaveTcpListener.Start();

            ModbusFactory Factory = new ModbusFactory();
            m_SlaveNetwork = Factory.CreateSlaveNetwork(m_SlaveTcpListener);

            foreach (var DataStoresAddresse in theDataStores)
            {
                m_SlaveNetwork.AddSlave(Factory.CreateSlave(DataStoresAddresse.Address.Value, DataStoresAddresse.Storage));
            }
            m_SlaveNetwork.ListenAsync();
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
