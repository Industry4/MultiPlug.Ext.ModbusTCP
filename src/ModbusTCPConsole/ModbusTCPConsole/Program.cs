using Microsoft.Win32;
using NModbus;
using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ModbusTCPConsole
{
    internal class Program
    {
        static Result[] ConsoleLines = new Result[0];

        static void Main(string[] args)
        {
            byte slaveId = 1;
            int port = 512;
            IPAddress address = new IPAddress(new byte[] { 192, 168, 1, 40 });
            var factory = new ModbusFactory();

            TcpClient masterTcpClient = null;

            bool NotConnected = true;

            Console.WriteLine("Trying to connect to " + address.ToString() + ":" + port.ToString());



            while (NotConnected)
            {
                try
                {
                    masterTcpClient = new TcpClient(address.ToString(), port);
                    NotConnected = false;
                }
                catch
                {
                    Task.Delay(3000).Wait();
                    Console.WriteLine("Retrying");
                }
            }

            masterTcpClient.GetStream().ReadTimeout = 9000;

            IModbusMaster master = factory.CreateMaster(masterTcpClient);

            ushort[] registers = new ushort[] { 10, 20, 30 };

            bool run = true;

            Console.WriteLine("Connected to " + address.ToString() + ":" + port.ToString());
            ushort Address;
            while (run)
            {
                Console.WriteLine("Options: write-cd, write-hr, read-single, read-poll, delete-poll, exit");
                switch (Console.ReadLine())
                {
                    case "exit":
                        run = false;
                        break;
                    case "write-cd":
                        Console.WriteLine("Options: Address 0 to 2 ?");

                        if (ushort.TryParse(Console.ReadLine(), out Address))
                        {
                            Console.WriteLine("Options: Bool values 0, 1 ?");
                            switch (Console.ReadLine())
                            {
                                case "0":
                                    master.WriteSingleCoil(slaveId, Address, false);
                                    break;
                                case "1":
                                    master.WriteSingleCoil(slaveId, Address, true);
                                    break;
                            }
                        }
                        break;

                    case "write-hr":
                        Console.WriteLine("Options: Start Address?");

                        if (ushort.TryParse(Console.ReadLine(), out Address))
                        {
                            Console.WriteLine("Options: String value?");
                            string read = Console.ReadLine();

                            read = read + char.MinValue; // Add a Null

                            var dd = StringToUShortArray(read);

                            Console.WriteLine("Length is:" + dd.Length.ToString());

                            if (dd.Length <= 123)
                            {
                                master.WriteMultipleRegisters(slaveId, Address, dd);
                            }
                        }
                        break;

                    case "read-single":
                        Console.WriteLine("Options: Start Address?");

                        if (ushort.TryParse(Console.ReadLine(), out Address))
                        {
                            Console.WriteLine("Options: Number of points?");

                            ushort numberOfPoints;

                            if (ushort.TryParse(Console.ReadLine(), out numberOfPoints))
                            {

                                Console.WriteLine("Options: ir, hr, cd, ci?");
                                var NewResultLine = new Result();

                                switch (Console.ReadLine())
                                {
                                    case "ir":
                                        NewResultLine.Operation = 0;
                                        NewResultLine.Run = true;
                                        break;
                                    case "hr":
                                        NewResultLine.Operation = 1;
                                        NewResultLine.Run = true;
                                        break;
                                    case "cd":
                                        NewResultLine.Operation = 2;
                                        NewResultLine.Run = true;
                                        break;
                                    case "ci":
                                        NewResultLine.Operation = 3;
                                        NewResultLine.Run = true;
                                        break;
                                }

                                if (NewResultLine.Run)
                                {
                                    NewResultLine.SlaveID = slaveId;
                                    NewResultLine.Address = Address;
                                    NewResultLine.numberOfPoints = numberOfPoints;

                                    Result theResultLine = NewResultLine;

                                    ushort[] read;
                                    bool[] readBools;
                                    try
                                    {
                                        switch (theResultLine.Operation)
                                        {
                                            case 0:
                                                read = master.ReadInputRegisters(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                theResultLine.ConsoleLine = UShortArrayToString(read) + "[END]";
                                                break;
                                            case 1:
                                                read = master.ReadHoldingRegisters(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                theResultLine.ConsoleLine = UShortArrayToString(read) + "[END]";
                                                break;
                                            case 2:
                                                readBools = master.ReadCoils(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                theResultLine.ConsoleLine = BoolArrayToString(readBools);
                                                break;
                                            case 3:
                                                readBools = master.ReadInputs(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                theResultLine.ConsoleLine = BoolArrayToString(readBools);
                                                break;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        theResultLine.ConsoleLine = "Error: " + e.Message;
                                    }


                                    DrawResultSingle(theResultLine);
                                }
                            }
                        }
                        break;

                    case "delete-poll":
                        int DeleteIndex;

                        if(ConsoleLines.Length > 0)
                        {
                            Console.WriteLine("Options: Index of Poll?");

                            if (int.TryParse(Console.ReadLine(), out DeleteIndex))
                            {
                                if(DeleteIndex >= 0 && DeleteIndex < ConsoleLines.Length)
                                {
                                    ConsoleLines[DeleteIndex].Run = false;
                                }
                            }
                        }
                        break;

                    case "read-poll":
                        Console.WriteLine("Options: Start Address?");

                        if (ushort.TryParse(Console.ReadLine(), out Address))
                        {
                            Console.WriteLine("Options: Number of points?");

                            ushort numberOfPoints;

                            if (ushort.TryParse(Console.ReadLine(), out numberOfPoints))
                            {

                                Console.WriteLine("Options: ir, hr, cd, ci?");
                                var NewResultLine = new Result();

                                switch (Console.ReadLine())
                                {
                                    case "ir":
                                        NewResultLine.Operation = 0;
                                        NewResultLine.Run = true;
                                        break;
                                    case "hr":
                                        NewResultLine.Operation = 1;
                                        NewResultLine.Run = true;
                                        break;
                                    case "cd":
                                        NewResultLine.Operation = 2;
                                        NewResultLine.Run = true;
                                        break;
                                    case "ci":
                                        NewResultLine.Operation = 3;
                                        NewResultLine.Run = true;
                                        break;
                                }

                                if (NewResultLine.Run)
                                {
                                    NewResultLine.SlaveID = slaveId;
                                    NewResultLine.Address = Address;
                                    NewResultLine.numberOfPoints = numberOfPoints;

                                    NewPoll(NewResultLine);

                                    Task.Run(() =>
                                    {
                                        Result theResultLine = NewResultLine;

                                        while (theResultLine.Run)
                                        {
                                            ushort[] read;
                                            bool[] readBools;
                                            try {
                                                switch (theResultLine.Operation)
                                                {
                                                    case 0:
                                                        read = master.ReadInputRegisters(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                        theResultLine.ConsoleLine = UShortArrayToString(read) + "[END]";
                                                        break;
                                                    case 1:
                                                        read = master.ReadHoldingRegisters(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                        theResultLine.ConsoleLine = UShortArrayToString(read) + "[END]";
                                                        break;
                                                    case 2:
                                                        readBools = master.ReadCoils(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                        theResultLine.ConsoleLine = BoolArrayToString(readBools);
                                                        break;
                                                    case 3:
                                                        readBools = master.ReadInputs(theResultLine.SlaveID, theResultLine.Address, theResultLine.numberOfPoints);
                                                        theResultLine.ConsoleLine = BoolArrayToString(readBools);
                                                        break;
                                                }
                                            }
                                            catch (Exception e)
                                            {
                                                theResultLine.ConsoleLine = "Error: " + e.Message;
                                            }

                                    Draw();

                                            Task.Delay(1000).Wait();
                                        }

                                        RemovePoll(theResultLine);
                                    });
                                }

                            }
                        }
                        break;
                    }
                }
            }
        // }

        static object m_ConsoleLock = new object();

        static void NewPoll(Result theNewResult)
        {
            lock (m_ConsoleLock)
            {
                Console.Clear();

                var list = ConsoleLines.ToList();
                list.Add(theNewResult);
                ConsoleLines = list.ToArray();

                for (int i = 0; i < ConsoleLines.Length; i++)
                {
                    DrawResult(ConsoleLines[i], i);
                }

                Console.SetCursorPosition(0, ConsoleLines.Length + 1);
            }
        }

        static void RemovePoll(Result theNewResult)
        {
            lock (m_ConsoleLock)
            {
                Console.Clear();

                var list = ConsoleLines.ToList();
                list.Remove(theNewResult);
                ConsoleLines = list.ToArray();

                for (int i = 0; i < ConsoleLines.Length; i++)
                {
                    DrawResult(ConsoleLines[i], i);
                }

                Console.SetCursorPosition(0, ConsoleLines.Length + 1);
                Console.WriteLine("Options: cd, hr, read, read-poll, delete, exit");
            }
        }

        static string GetType(int id)
        {
            switch(id)
            {
                case 0:
                    return "Input Register";
                case 1:
                    return "Holding Register";
                case 2:
                    return "Coils Discrete";
                case 3:
                    return "Coils Input";
            }

            return string.Empty;
        }

        static void DrawResult(Result theResult, int i)
        {
            Console.SetCursorPosition(0, i);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, i);
            Console.Write(i.ToString() + ". Type:" + GetType(ConsoleLines[i].Operation) + " Address:" + ConsoleLines[i].Address.ToString() + "\tLength:" + ConsoleLines[i].numberOfPoints.ToString() + "\tValue:" + ConsoleLines[i].ConsoleLine);
        }

        static void DrawResultSingle(Result theResult)
        {
            Console.WriteLine("Type: " + GetType(theResult.Operation) + " Address:" + theResult.Address.ToString() + "\tLength:" + theResult.numberOfPoints.ToString() + "\tValue:" + theResult.ConsoleLine);
        }

        static void Draw()
        {
            lock (m_ConsoleLock)
            {
                for(int i = 0; i < ConsoleLines.Length; i++)
                {
                    int left = Console.CursorLeft;
                    int top = Console.CursorTop;
                    DrawResult(ConsoleLines[i], i);
                    Console.SetCursorPosition(left, top);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="theString"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="theUShortArray"></param>
        /// <returns></returns>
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
        static internal string BoolArrayToString(bool[] theBoolArray)
        {
            var sb = new StringBuilder();

            foreach(bool b in theBoolArray)
            {
                sb.Append(b ? "1 " : "0 ");
            }

            return sb.ToString();
        }
    }
}
