 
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



        Latch​Sensor_PDO FrontShuttle_Latch = new LatchSensor_PDO("前梭车");
 
        /// <summary>
        /// 在轴开始运行前调用，StartFrontShuttleLatch()
        /// </summary>
        public void StartFrontShuttleLatch()
        {
 
            string StationName = "前梭车X";
            int pulse_num = 500;//脉冲当量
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
            List<int> data = new List<int>();
             FrontShuttle_Latch.ReadValue_RiseEdge(id,ref data);
            return data;
        }




        #endregion
        #region //==========================================后梭车锁存========================================//
        Latch​Sensor_PDO BackShuttle_Latch = new LatchSensor_PDO("后梭车");
        /// <summary>
        /// 在轴开始运行前调用，StartBackShuttleLatch()
        /// </summary>
        public void StartBackShuttleLatch()
        {
            string StationName = "后梭车X";
            int pulse_num = 500;//脉冲当量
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
            List<int> data = new List<int>();
            BackShuttle_Latch.ReadValue_RiseEdge(id, ref data);
            return data;
        }


        #endregion

    }
}
