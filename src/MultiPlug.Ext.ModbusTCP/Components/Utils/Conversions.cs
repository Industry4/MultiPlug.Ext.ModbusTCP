using System;
using System.Collections;
using System.Net;

namespace MultiPlug.Ext.ModbusTCP.Components.Utils
{
    internal static class Conversions
    {
        static internal ushort[] StringToUShortArray(string theString)
        {
            byte[] raw = System.Text.Encoding.UTF8.GetBytes(theString);

            int RoundUpToEven = raw.Length + (raw.Length % 2);
            ushort[] data = new ushort[RoundUpToEven / 2];

            Buffer.BlockCopy(raw, 0, data, 0, raw.Length);
            for (int u = 0; u < data.Length; u++)
                data[u] = (ushort)IPAddress.HostToNetworkOrder(Convert.ToInt16(data[u]));
            return data;
        }

        static internal string UShortArrayToString(ushort[] theUShortArray)
        {
            ushort[] hostData = new ushort[theUShortArray.Length];
            for (int u = 0; u < theUShortArray.Length; u++)
            {
                hostData[u] = (ushort)IPAddress.NetworkToHostOrder(unchecked((short)theUShortArray[u]));
            }

            byte[] raw = new byte[hostData.Length * 2];
            Buffer.BlockCopy(hostData, 0, raw, 0, raw.Length);

            return System.Text.Encoding.UTF8.GetString(raw);
        }

        /// <summary>
        /// MultiPlug current does not support Bytes as Controller function signatures or Models
        /// </summary>
        /// <param name="theUshort"></param>
        /// <returns></returns>
        static internal byte? UshortToByte(ushort? theUshort)
        {
            if (theUshort == null)
            {
                return null;
            }
            else
            {
                return BitConverter.GetBytes(theUshort.Value)[0];
            }
        }
    }
}
