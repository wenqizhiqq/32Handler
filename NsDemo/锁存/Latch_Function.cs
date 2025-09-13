using MachineSensor.锁存;
using NMotionCtrl;
using NsDemo.料仓;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.锁存
{
    public class Latch_Function
    {
        private static readonly Lazy<Latch_Function> _instance =
        new Lazy<Latch_Function>(() => new Latch_Function());
        public static Latch_Function Instance => _instance.Value;


        private VarInteface m_reg = VarInteface.GetInstance();
        private MotionCtrl m_Motion = MotionCtrl.GetInstance();
        #region //==========================================前梭车锁存========================================//



        LatchSensor FrontShuttle_Latch = null;

        /// <summary>
        /// 在轴开始运行前调用，StartFrontShuttleLatch()
        /// </summary>
        public void StartFrontShuttleLatch()
        {
            ushort slaveid = 1019;
            string StationName = "前梭车X";
            int pulse_num = 500;//脉冲当量

            if (FrontShuttle_Latch == null)
            {
                FrontShuttle_Latch = new LatchSensor(slaveid);
            }
            short id = m_Motion.GetStationIDByName(StationName);
            NPoint nPoint1 = new NPoint();
            nPoint1.index = -1;
            m_Motion.GetPoint(id, ref nPoint1);//获取当前工站位置
            double daa = nPoint1.pos[0] * pulse_num;
            FrontShuttle_Latch.SetCurEncoderValue((int)daa);
            FrontShuttle_Latch.StartRun();
        }

        /// <summary>
        /// 有四个锁存，每个锁存对应一个IO的输入检测
        /// 0  
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<int> ReadFrontShuttleLatch(int id)
        {
            if (FrontShuttle_Latch == null)
            {
                return null;
            }
            return FrontShuttle_Latch.ReadValue(id);
        }




        #endregion
        #region //==========================================后梭车锁存========================================//
        LatchSensor BackShuttle_Latch = null;
        /// <summary>
        /// 在轴开始运行前调用，StartBackShuttleLatch()
        /// </summary>
        public void StartBackShuttleLatch()
        {
            ushort slaveid = 1020;
            string StationName = "后梭车X";
            int pulse_num = 500;//脉冲当量

            if (BackShuttle_Latch == null)
            {
                BackShuttle_Latch = new LatchSensor(slaveid);
            }
            short id = m_Motion.GetStationIDByName(StationName);
            NPoint nPoint1 = new NPoint();
            nPoint1.index = -1;
            m_Motion.GetPoint(id, ref nPoint1);//获取当前工站位置
            double daa = nPoint1.pos[0] * pulse_num;
            BackShuttle_Latch.SetCurEncoderValue((int)daa);
            BackShuttle_Latch.StartRun();


        }



        public List<int> ReadBackShuttleLatch(int id)
        {
            if (BackShuttle_Latch == null)
            {
                return null;
            }
            return BackShuttle_Latch.ReadValue(id);
        }


        #endregion

    }
}
