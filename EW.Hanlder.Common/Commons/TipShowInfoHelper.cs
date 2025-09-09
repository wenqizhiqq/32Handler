
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Commons
{
    public class TipShowInfoHelper
    {
        public static void ShowTipInfo()
        {
            UINotifierHelper.ShowNotifier("应用成功", UINotifierType.INFO, "提示信息", false, 2000);
        }
    }
}
