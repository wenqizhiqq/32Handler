using csLTDMC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.比例阀
{
    public class ProportionalValves
    {
        private double Value = 0;
        private double address;
        public ProportionalValves(ushort address)
        {
            this.address = address;
        }
        public short ReSetValue()
        {
            return SetValue(Value);
        }

        public short SetValue(double value)
        {
            Value = value;
            return LTDMC.nmc_write_rxpdo_extra_uint(0, 2, 0, 1, (ushort)(value / 0.5 * 20000));
        }
        public int GetValue(ref double value)
        {
            uint var1 = 0;
            if (0 == LTDMC.nmc_read_rxpdo_extra_uint(0, 2, 0, 1, ref var1))
            {
                value = (var1 / 20000.0 * 0.5);
                return 0;
            }
            return 1;
        }
    }
}
