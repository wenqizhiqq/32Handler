using NMotionCtrl;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NProcUnit;
using NPOI.SS.Formula.Functions;

namespace NsDemo.料仓
{
    public class BaseTrayModule
    {
        #region   =======================UI参数==========================
        /// <summary>
        ///  传感器  确认料盘存在或不存在 的 确认时间，
        /// </summary>
        private int _TrayExistCheckTime;
        public int TrayExistCheckTime
        {
            get { return (int)m_reg.GetDValue("料盘存在检查时间"); }
            set { m_reg.SetDValue("料盘存在检查时间", value); }
        }
        /// <summary>
        /// 检测料盘进出动作超时的时间设定
        /// </summary>
        private int _PlateInOutTimeout { get; set; }
        public int PlateInOutTimeout
        {
            get { return (int)m_reg.GetDValue("料盘进出传送超时"); }
            set { m_reg.SetDValue("料盘进出传送超时", value); }
        }
        /// <summary>
        /// 料盘机构内测料盘到位传感器确认料盘到达位置的确认时间
        /// </summary>
        private int _PlateInOutInPlaceConfirmTime { get; set; }
        public int PlateInOutInPlaceConfirmTime
        {
            get { return (int)m_reg.GetDValue("料盘进出到位确认"); }
            set { m_reg.SetDValue("料盘进出到位确认", value); }
        }
        /// <summary>
        /// 自动出盘机构外侧接近检测传感器确认料盘接近后开始减速出盘的确认时间
        /// </summary>
        private int _PlateInOutApproachConfirmTime { get; set; }
        public int PlateInOutApproachConfirmTime
        {
            get { return (int)m_reg.GetDValue("料盘进出接近确认"); }
            set { m_reg.SetDValue("料盘进出接近确认", value); }
        }
        /// <summary>
        /// 料盘固定气缸伸出固定料盘的动作时间
        /// </summary>
        private int _PlateLockTime { get; set; }
        public int PlateLockTime
        {
            get { return (int)m_reg.GetDValue("料盘锁定时间"); }
            set { m_reg.SetDValue("料盘锁定时间", value); }
        }
        /// <summary>
        /// 分盘气缸动作完成需要花的时间
        /// </summary>
        private int _DispenserCylinderActionTime { get; set; }
        public int DispenserCylinderActionTime
        {
            get { return (int)m_reg.GetDValue("分盘气缸动作时间"); }
            set {   m_reg.SetDValue("分盘气缸动作时间", value); }
        }
        /// <summary>
        /// 顶盘气缸动作时，检测是否到位的确认时间
        /// </summary>
        private int _TopPlateCylinderInPlaceTimeout { get; set; }
        public int TopPlateCylinderInPlaceTimeout
        {
            get { return (int)m_reg.GetDValue("顶盘气缸到位超时时间"); }
            set { m_reg.SetDValue("顶盘气缸到位超时时间", value); }
        }


        /// <summary>
        /// 料盘敲击功能激活时气缸动作的次数
        /// </summary>
        private int _PlateTapCount { get; set; }
        public int PlateTapCount
        {
            get { return (int)m_reg.GetDValue("料盘敲击次数"); }
            set { m_reg.SetDValue("料盘敲击次数", value); }
        }
        /// <summary>
        /// 料盘敲击功能激活时气缸每次动作的时间
        /// </summary>

        public int PlateTapTime
        {
            get { return (int)m_reg.GetDValue("料盘敲击时间"); }
            set { m_reg.SetDValue("料盘敲击时间", value); }
        }

        /// <summary>
        /// 可通过选择手/自动，设定 Auto 换盘的模式
        /// </summary>
        private int _AutoChangePlateEnabled { get; set; }
        public int AutoChangePlateEnabled
        {
            get { _AutoChangePlateEnabled = (int)m_reg.GetDValue("手自动换盘"); return _AutoChangePlateEnabled; }
            set { _AutoChangePlateEnabled = value; m_reg.SetDValue("手自动换盘", value); }
        }
        #endregion














        /// <summary>
        /// 流程
        /// </summary>
        public Unit _procunit = Unit.GetInstance();
        /// <summary>
        /// 变量
        /// </summary>
        public VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 工站
        /// </summary>
        public MotionCtrl m_motion = MotionCtrl.GetInstance();


        public Action<string> AddAlarmTip { get; set; }
        /// <summary>
        /// 料仓的 Z 轴模组名称（如控制升降的模组）
        /// </summary>
        public string ZAxisModuleName { get; set; }

        /// <summary>
        /// 该料仓所对接的流水线名称
        /// </summary>
        public string LineName { get; set; }

        public BaseTrayModule()
        {
            ZAxisModuleName = string.Empty;
            LineName = string.Empty;
        }
        /// <summary>
        /// 流水线高速 时的速度
        /// </summary>
   
        public int HighSpeed { get { return (int)m_reg.GetDValue("流道速度-高速"); } set { m_reg.SetDValue("流道速度-高速", value); } }
        /// <summary>
        /// 流水线高速 时的加速度
        /// </summary>
        public int HighAcc { get { return (int)m_reg.GetDValue("流道速度-高速加速度"); } set { m_reg.SetDValue("流道速度-高速加速度", value); } }
        /// <summary>
        ///  流水线高速 时的减速度
        /// </summary>
        /// 
        public int HighDec { get { return (int)m_reg.GetDValue("流道速度-高速减速度"); } set { m_reg.SetDValue("流道速度-高速减速度", value); } }

        /// <summary>
        /// 流水线中速 时的速度
        /// </summary>
        public int MediumSpeed { get { return (int)m_reg.GetDValue("流道速度-中速"); } set { m_reg.SetDValue("流道速度-中速", value); } }
        /// <summary>
        /// 流水线中速 时的加速度
        /// </summary>
        public int MediumAcc { get { return (int)m_reg.GetDValue("流道速度-中速加速度"); } set { m_reg.SetDValue("流道速度-中速加速度", value); } }
        /// <summary>
        ///  流水线中速 时的减速度
        /// </summary>
        /// 
        public int MediumDec { get { return (int)m_reg.GetDValue("流道速度-中速减速度"); } set { m_reg.SetDValue("流道速度-中速减速度", value); } }

        /// <summary>
        /// 流水线低速 时的速度
        /// </summary>
        public int LowSpeed { get { return (int)m_reg.GetDValue("流道速度-低速"); } set { m_reg.SetDValue("流道速度-低速", value); } }
        /// <summary>
        /// 流水线低速 时的加速度
        /// </summary>
        public int LowAcc { get { return (int)m_reg.GetDValue("流道速度-低速加速度"); } set { m_reg.SetDValue("流道速度-低速加速度", value); } }
        /// <summary>
        ///  流水线低速 时的减速度
        /// </summary>
        /// 
        public int LowDec { get { return (int)m_reg.GetDValue("流道速度-低速减速度"); } set { m_reg.SetDValue("流道速度-低速减速度", value); } }

        public enum SpeedMode
        {
            High,
            Medium,
            Low
        }
        public int ReadIO(string IOName)
        {
            return m_motion.ReadIO(IOName);
        }
        /// <summary>
        /// 设置模组速度
        /// </summary>
        /// <param name="mode"></param>
        public void SetSpeed(SpeedMode mode)
        {
            short id = m_motion.GetStationIDByName(LineName);
            if (mode == SpeedMode.High)
            {
                m_motion.SetSpeed(id, HighSpeed, HighAcc, HighDec);
            }
            else if (mode == SpeedMode.Medium)
            {
                m_motion.SetSpeed(id, MediumSpeed, MediumAcc, MediumDec);
            }
            else if (mode == SpeedMode.Low)
            {
                m_motion.SetSpeed(id, LowSpeed, LowAcc, LowDec);
            }
        }
        /// <summary>
        /// 是否复位
        /// </summary>
        public bool isAxisHome = false;
        /// <summary>
        /// 设置模组回原成功
        /// </summary>
        public void SetAxisHomeFinish()
        {
            isAxisHome = true;
        }
    }
}
