using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EW.Hanlder.Common.Commons
{
    public static class ControlExtensionsTools
    {
        public static void InvokeIfRequired(this Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                //control.Invoke(action);
                control.Invoke(new Action(() => action()));
            }
            else
            {
                action();
            }
        }
         
    }
}
