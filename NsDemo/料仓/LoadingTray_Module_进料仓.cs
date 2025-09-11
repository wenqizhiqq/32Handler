using HandlerData.TrayNozzleManager;
using NInterface;
using NMotionCtrl;
using NProcUnit;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NsDemo.料仓
{
    //单例类
    public class LoadingTray_Module_进料仓
    {//应用类  状态信息   IO名称   

        public enum TrayStatus
        { 
            Empty_Tray,    //空盘
            No_Tray,       //无盘
            Full_Tray,     //满盘
            NO_Full_Tray,  //有盘但没满料
            UNKNOW         //未知
        }


        private static readonly Lazy<LoadingTray_Module_进料仓> _instance =
        new Lazy<LoadingTray_Module_进料仓>(() => new LoadingTray_Module_进料仓());

        public static LoadingTray_Module_进料仓 Instance => _instance.Value;



        public TrayStatus CueTrayStatus { get; set; } = TrayStatus.UNKNOW;


          


        /// <summary>
        /// 流程
        /// </summary>
        private Unit _procunit = Unit.GetInstance();
        /// <summary>
        /// 变量
        /// </summary>
        private VarInteface m_reg = VarInteface.GetInstance();
        /// <summary>
        /// 工站
        /// </summary>
        private MotionCtrl m_motion = MotionCtrl.GetInstance();
        /// <summary>
        /// 是否复位
        /// </summary>
        private bool isAxisHome = false;

        //进料仓所有的  IO输入  
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测5_触发 = new IO_Input_Sensor("进料仓料盘检测5",2);//设置触发2次高电平才有效
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测4_触发 = new IO_Input_Sensor("进料仓料盘检测4",2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测3_触发 = new IO_Input_Sensor("进料仓料盘检测3",2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应2_触发 = new IO_Input_Sensor("进料仓料盘感应2",2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘感应1_触发 = new IO_Input_Sensor("进料仓料盘感应1",2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测2_触发 = new IO_Input_Sensor("进料仓料盘检测2",2);
        private static IO_Input_Sensor IO_Input_Sensor_料盘检测1_触发 = new IO_Input_Sensor("进料仓料盘检测1",2);


        public int ReadIO(string IOName)
        {
            return m_motion.ReadIO(IOName);
        }
        #region==============方法==============
        public void initModule()
        {
            //设置IO读取方法
            IO_Input_Sensor_料盘检测5_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测4_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测3_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘检测1_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应2_触发.Func_ReadIO += ReadIO;
            IO_Input_Sensor_料盘感应1_触发.Func_ReadIO += ReadIO;
        }
        #endregion




        #region==============处理消息==============
        /// <summary>
        /// 消息处理
        /// </summary>
        /// <returns></returns>
        public int Runfun(NotifyInfo info)
        {
            if (!isAxisHome)
            {//未复位
                _procunit.PJumpStep(info.ProcID, (short)1, (short)0);//空
                return 0;
            }


            int sensor_检测5 = IO_Input_Sensor_料盘检测5_触发.ReadIO();
            int sensor_检测4 = IO_Input_Sensor_料盘检测4_触发.ReadIO();
            int sensor_检测3 = IO_Input_Sensor_料盘检测3_触发.ReadIO();
            int sensor_检测2 = IO_Input_Sensor_料盘检测2_触发.ReadIO();
            int sensor_检测1 = IO_Input_Sensor_料盘检测1_触发.ReadIO();

            int sensor_感应2 = IO_Input_Sensor_料盘感应2_触发.ReadIO();
            int sensor_感应1 = IO_Input_Sensor_料盘感应1_触发.ReadIO();


            if(sensor_检测5 == 0)
            {
                CueTrayStatus = TrayStatus.No_Tray;
            }
            else if (TrayManager.GetInstance().m_LoadTray.TrayIsFull())
            {
                CueTrayStatus = TrayStatus.Full_Tray;
            }
            else if (TrayManager.GetInstance().m_LoadTray.GetMaterialsCount()>0)
            {
                CueTrayStatus = TrayStatus.NO_Full_Tray;
            }
            else
            {
                CueTrayStatus = TrayStatus.Empty_Tray;
            }








            if (sensor_检测3 == 1 && sensor_检测4 == 1 && sensor_检测5 == 1 &&
                sensor_检测2 == 0 && sensor_检测1 == 0)
            {

            }
            else if (sensor_检测3 == 1 && sensor_检测4 == 1 &&
                sensor_检测5 == 0 && sensor_检测2 == 0 && sensor_检测1 == 0)
            {

            }
            else if (sensor_检测3 == 1 &&
                     sensor_检测4 == 0 && sensor_检测5 == 0 && sensor_检测2 == 0 && sensor_检测1 == 0)
            {

            }
            else if (sensor_检测3 == 1 &&
                     sensor_检测4 == 0 && sensor_检测5 == 0 && sensor_检测2 == 0 && sensor_检测1 == 0)
            {

            }
            return 0;
        }
        /// <summary>
        /// 设置模组回原成功
        /// </summary>
        public void SetAxisHomeFinish()
        {
            isAxisHome = true;
        }
        #endregion




    }
}
