using EW.Hanlder.Common.Configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.TrayMatrixs
{
    public class TrayMatrixBinColor
    {
        private static readonly Lazy<TrayMatrixBinColor> _instance = new Lazy<TrayMatrixBinColor>(() => new TrayMatrixBinColor());

        public static TrayMatrixBinColor Instance => _instance.Value;
        public List<ColorInfo> ColorList { get; set; }
        public TrayMatrixBinColor()
        {
            try
            {
                ColorList = IniConfigHelper.Instance.ReadPointConfigs<ColorInfo>(ConfigsManager._ColorPath);
            }
            catch (Exception ex)
            {
               // LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"{MethodBase.GetCurrentMethod().Name}{ex.Message}{ex.StackTrace}");
            }
        }
    }

    public class ColorInfo
    {
        public string ColorId { get; set; }

        public int FromArgb_A { get; set; }
        public int FromArgb_R { get; set; }
        public int FromArgb_G { get; set; }
        public int FromArgb_B { get; set; }
    }
}
