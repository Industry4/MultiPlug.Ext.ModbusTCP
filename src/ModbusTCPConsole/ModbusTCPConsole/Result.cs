
namespace ModbusTCPConsole
{
    internal class Result
    {
        public string ConsoleLine { get; set; } = string.Empty;
        public byte SlaveID { get; internal set; }
        public ushort Address { get; internal set; }
        public ushort numberOfPoints { get; internal set; }
        public bool Run { get; internal set; }
        public int Operation { get; internal set; }
    }
}
