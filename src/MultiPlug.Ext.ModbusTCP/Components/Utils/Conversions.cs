using System;
using System.Net;

namespace MultiPlug.Ext.ModbusTCP.Components.Utils
{
    internal static class Conversions
    {
        static internal ushort[] StringToUShortArray(string theString)
        {
            byte[] raw = System.Text.Encoding.UTF8.GetBytes(theString);

            ushort[] data = new ushort[raw.Length / 2];
            Buffer.BlockCopy(raw, 0, data, 0, raw.Length);
            for (int u = 0; u < data.Length; u++)
                data[u] = (ushort)IPAddress.HostToNetworkOrder(Convert.ToInt16(data[u]));
            return data;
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
