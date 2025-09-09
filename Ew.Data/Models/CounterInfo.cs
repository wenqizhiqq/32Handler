using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Data.Models
{
    public class CounterInfo
    {
        public int TrayLoader { get; set; }

        public int TrayOk { get; set; }

        public double TrayOkRate { get; set; }

        public int TrayNG1 { get; set; }

        public double TrayNG1Rate { get; set; }

        public int TrayNG2 { get; set; }

        public double TrayNG2Rate { get; set; }

        public int Tray_Cache1 { get; set; }

        public double Tray_Cache1Rate { get; set; }
        public int Tray_Cache2 { get; set; }

        public double Tray_Cache2Rate { get; set; }

        public int Tray_Cache3 { get; set; }

        public double Tray_Cache3Rate { get; set; }
    }
}
