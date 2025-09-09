using NMotionCtrl;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NProcUnit;
namespace NsDemo.料仓
{
    public  class BaseTrayModule
    {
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
        public int HighSpeed { get; set; }
        /// <summary>
        /// 流水线高速 时的加速度
        /// </summary>
        public int HighAcc { get; set; }
        /// <summary>
        ///  流水线高速 时的减速度
        /// </summary>
        /// 
        public int HighDec { get; set; }

        /// <summary>
        /// 流水线中速 时的速度
        /// </summary>
        public int MediumSpeed { get; set; }
        /// <summary>
        /// 流水线中速 时的加速度
        /// </summary>
        public int MediumAcc { get; set; }
        /// <summary>
        ///  流水线中速 时的减速度
        /// </summary>
        /// 
        public int MediumDec { get; set; }

        /// <summary>
        /// 流水线低速 时的速度
        /// </summary>
        public int LowSpeed { get; set; }
        /// <summary>
        /// 流水线低速 时的加速度
        /// </summary>
        public int LowAcc { get; set; }
        /// <summary>
        ///  流水线低速 时的减速度
        /// </summary>
        /// 
        public int LowDec { get; set; }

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
            short id = m_motion.GetStationIDByName("进空盘仓流水线");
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
