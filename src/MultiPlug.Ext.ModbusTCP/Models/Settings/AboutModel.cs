using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiPlug.Ext.ModbusTCP.Models.Settings
{
    public class AboutModel
    {
        public string Title { get; set; }
        public string Company { get; set; }
        public string Copyright { get; set; }
        public string Description { get; set; }
        public string Product { get; set; }
        public string Trademark { get; set; }
        public string Version { get; internal set; }
    }
}
