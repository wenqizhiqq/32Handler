using NMotionCtrl;
using NVarConfig;

namespace HandlerData.GRR
{
    public class DetectionSystem_Grr
    {
        public static DetectionSystem_Grr Instance { get { return _instance; } }
        private static readonly DetectionSystem_Grr _instance = new DetectionSystem_Grr();
        /// <summary>
        /// 上料盘
        /// </summary>
        public LoadingTray _loadingTray { get; private set; }
        /// <summary>
        /// 前上料小车
        /// </summary>
        public CarryTray _FrontTray { get; private set; }
        /// <summary>
        /// 后上料小车
        /// </summary>
        public CarryTray _BackTray { get; private set; }
        /// <summary>
        /// 吸嘴模组
        /// </summary>
        public NozzleArray_GRR _NozzleArray { get; private set; }
        private short _RowTray { get; set; }
        private short _ColTray { get; set; }
        private short _RowCar { get; set; }
        private short _ColCar { get; set; }
        private short _RowNozzle { get; set; }
        private short _ColNozzle { get; set; }

        private const short stationId = 1;

        private VarInteface m_reg = VarInteface.GetInstance();
        private MotionCtrl m_motion = MotionCtrl.GetInstance();
        private DetectionSystem_Grr()
        {
           
        }

        public void InitData()
        {
            _RowTray = (short)m_reg.GetDValue("上料料盘行数");
            _ColTray = (short)m_reg.GetDValue("上料料盘列数");

            _RowCar = (short)m_reg.GetDValue("检测模组行数");
            _ColCar = (short)m_reg.GetDValue("检测模组列数");

            _RowNozzle = (short)m_reg.GetDValue("吸嘴行数");
            _ColNozzle = (short)m_reg.GetDValue("吸嘴列数");
            double num = m_reg.GetDValue("GRR料数");
            string str = m_reg.GetCValue("GRR测试禁用穴位");

            _loadingTray = new LoadingTray(num, str.Split('|')[0], _RowTray, _ColTray);
            _FrontTray = new CarryTray("前小车", str.Split('|')[0], _RowCar, _ColCar);
            _BackTray = new CarryTray("后小车", str.Split('|')[1], _RowCar, _ColCar);
            _NozzleArray = new NozzleArray_GRR(_RowNozzle, _ColNozzle);
        }
    }
}
