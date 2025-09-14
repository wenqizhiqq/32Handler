using HandlerData.GRR;
using NMotionCtrl;
using NProcUnit;
using NsDemo.MyMessageBox;
using NVarConfig;
using System;
using System.Collections.Generic;
using System.Threading;
using HandlerData.TrayNozzleManager;
using HandlerData.Trays;
using HandlerDB;
using NPOI.SS.Formula.Functions;
using HandlerData.FileOperation;
using System.Windows;
using HandlerData.UIData;
using HandlerData.Materials;
using HandlerData.UPHData;
using System.Linq;
using NsDemo.料仓;
using System.Linq.Expressions;
using NConfigFrm;
using HandlerLog;

namespace NsDemo.WorkModule
{
    public class SendProcess
    {
        public static SendProcess Instance { get { return _instance; } }
        private static readonly SendProcess _instance = new SendProcess();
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
        /// 发送处理函数字典
        /// </summary>
        public Dictionary<string, Func<NotifyInfo, int>> _CodeFunctionMap { get; private set; } = new Dictionary<string, Func<NotifyInfo, int>>();
        /// <summary>
        /// 这个是吸嘴取料检测真空时，顺便记录排除应该有料的吸嘴，但是没吸起来，吸嘴还是空着，设置吸嘴状态时候用
        /// </summary>
        private bool[,] m_LoadNozzle_NozzleStatusVacuum; //上料吸嘴
        private bool[,] m_ULoadNozzle_NozzleStatusVacuum;//下料吸嘴
        private static DateTime _TestStartTime = DateTime.MinValue;
        /// <summary>
        /// 用于前后上料小车交替上料 前True 后False
        /// </summary>
        private static bool LoadFrontOrBack = true; 
        private static MyMessageBox_Tray myMessageBox_Tray = new MyMessageBox_Tray();
                                         // 0            1                      2                   3               4           5               6           7                   
        private string[] _StationName = { "上料XY工站", "上料变距XY工站", "上料前排吸嘴工站", "上料后排吸嘴工站", "前梭车工站", "后梭车工站", "下料XY工站", "下料变距XY工站", "下料前排吸嘴", "下料后排吸嘴" };
        private SendProcess()
        {
            CreateFunMap();
        }
        private void CreateFunMap()
        {
            #region 所有上锁功能
            //使用者：3-1,
            _CodeFunctionMap["消息 上料模组在上料区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.LoadAreaLock(1)) 
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };
            //使用者：25-4,25-5,25-6
            _CodeFunctionMap["消息 下料模组在下料区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.ULoadAreaLock(1))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };
            //使用者：26-2,26-3,26-4
            _CodeFunctionMap["消息 搬运模组在下料区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.ULoadAreaLock(0))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };
            _CodeFunctionMap["消息 搬运模组在上料区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.LoadAreaLock(0))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };

            //使用者：
            _CodeFunctionMap["消息 前压头在干涉区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.CheckAreaLock(0))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };
            //使用者：
            _CodeFunctionMap["消息 后压头在干涉区上锁"] = (NotifyInfo info) =>
            {
                if (0 == CoreWork.Instance.CheckAreaLock(1))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //成功
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                return 0;
            };

            #endregion


            #region 新写上料区流程 所有判断能否取料，能取料，提前设置好物料去向/最大取料个数

            _CodeFunctionMap["消息 上料吸嘴 吸嘴检测"] = (NotifyInfo info) =>
            {
                bool isEmpty = TrayManager.GetInstance().m_LoadNozzle.NozzleArrIsEmpty();
                if (isEmpty)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//空
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//有料
                }
                return 0;
            };
            ///使用者：
            _CodeFunctionMap["消息 温度盘1 能否取料"] = (NotifyInfo info) =>
            {
                //温度盘取料就是要给上料小车 ：温度盘1有料并且有料可下（加热时间） 小车不满，
                if (TrayManager.GetInstance().m_TempTray1.TrayIsEmpty() == true || TrayManager.GetInstance().m_TempTray1.GetTimeUpMaterialNum() == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                    return 0;
                }
                short num = 0;
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = 0;
                bool front = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "上料点", 1);
                bool back = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1);
                bool isEnableF = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEBack && TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty(); // 禁用前已经上料了，那就上料，本轮做完
                bool isEnableB = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEFront && TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty();
             
                num = TrayManager.GetInstance().m_FrontCarryLoadTray.GetEmptyCount();
                if (front && num > 0 && isEnableF == false && TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad)
                {
                    HandlerLog.HLog.Instance.WriteLog_Info($"温度1盘取料  去前上料小车  前上料小车盘能放 {num}个物料");
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num; //必须卡住老铁，这里出问题，后面就放不完料，吸嘴就会带料不知道去向
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.FrontLoadCart;
                    TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                num = TrayManager.GetInstance().m_BackCarryLoadTray.GetEmptyCount();
                if (back && num > 0 && isEnableB == false && TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad)
                {
                    HandlerLog.HLog.Instance.WriteLog_Info($"温度1盘取料  去后上料小车  后上料小车盘能放 {num}个物料");
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.BackLoadCart;
                    TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                return 0;
            };

            _CodeFunctionMap["消息 温度盘2 能否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_TempTray2.TrayIsEmpty() == true || TrayManager.GetInstance().m_TempTray2.GetTimeUpMaterialNum() == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                    return 0;
                }
                short num = 0;
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = 0;
                bool front = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "上料点", 1);
                bool back = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1);
                bool isEnableF = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEBack && TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty(); // 禁用前已经上料了，那就上料，本轮做完
                bool isEnableB = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEFront && TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty();
                num = TrayManager.GetInstance().m_FrontCarryLoadTray.GetEmptyCount();
                if (front && num > 0 && isEnableF == false && TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad)
                {
                    HandlerLog.HLog.Instance.WriteLog_Info($"温度2盘取料  去前上料小车  前上料小车盘能放 {num}个物料");
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num; //必须卡住老铁，这里出问题，后面就放不完料，吸嘴就会带料不知道去向
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.FrontLoadCart;
                    TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                num = TrayManager.GetInstance().m_BackCarryLoadTray.GetEmptyCount();
                if (back && num > 0 && isEnableB == false && TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad)
                {
                    HandlerLog.HLog.Instance.WriteLog_Info($"温度2盘取料  去后上料小车  后上料小车盘能放 {num}个物料");
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.BackLoadCart;
                    TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                return 0;
            };

            _CodeFunctionMap["消息 上料旋转 能否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadRotateTray.TrayIsEmpty() == true )
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                    return 0;
                }
                if (HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType != HandlerData.UIData.TempType.RoomTemp)
                {
                    short num = TrayManager.GetInstance().m_TempTray1.GetEmptyCount();
                    if (num > 0 && HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._UsePanel[0] == true)
                    {
                        HandlerLog.HLog.Instance.WriteLog_Info($"上料旋转取料 去温度1盘  温度1盘能放 {num}个物料");
                        TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                        MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.TemperatureTray1;
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    num = TrayManager.GetInstance().m_TempTray2.GetEmptyCount();
                    if (num > 0 && HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._UsePanel[1] == true)
                    {
                        HandlerLog.HLog.Instance.WriteLog_Info($"上料旋转取料 去温度2盘  温度2盘能放 {num}个物料");
                        TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                        MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.TemperatureTray2;
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                }
                else if (FrontBackLoadCar_CanBePut())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                return 0;
            };
            
            _CodeFunctionMap["消息 上料料盘 能否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadTray.TrayIsEmpty() == true) 
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                    return 0;
                }
                //去向：1.缺陷检测 ，2.上料旋转 3.温度盘1 4 温度盘2  5. 前上料小车  6.后上料小车 //前面如果启用，后面就不用判断了
                short num = 0;

                #region 缺陷检测 能否下料
                //1.缺陷检测 
                short CheckDefect = (short)m_reg.GetDValue("启用上料缺陷检测");
                if (CheckDefect > 0)
                {
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.DefectDetectionStation; //缺陷检测不会下料，在缺陷检测流程里面设置去向
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }

                #endregion

                #region 上料旋转能否下料
                //2.上料旋转
                if (HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._RotationInfo._LoadRotation != HandlerData.UIData.RotationType.Rot0 && //启用旋转
                    TrayManager.GetInstance().m_LoadRotateTray.TrayIsEmpty() == true) //只有空才上料，因为不能单独旋转
                {
                    num = TrayManager.GetInstance().m_LoadRotateTray.GetEmptyCount();
                    if (num > 0) 
                    {
                        TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                        MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.RotationModule;
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.Unknown;
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); //到这里，要么全部屏蔽，要么 上面旋转能否取料有问题，所以直接结束
                    return 0;
                }
                #endregion 

                #region 高低温 温度盘1 2 能否下料

                //3.温度盘1 温度盘2
                if (HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType != HandlerData.UIData.TempType.RoomTemp )
                {
                    if (TempTray12_CanBePut())
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }

                #endregion

                #region 常温 前后上料小车 能否下料

                if (FrontBackLoadCar_CanBePut())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                } 
                #endregion

                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                return 0;
            };

            _CodeFunctionMap["消息 上料吸嘴 判断物料去向"] = (NotifyInfo info) =>
            {
                switch (MaterialCarryInfo._LoadMaterialDestination)
                {
                    case LoadMaterialDestination.DefectDetectionStation:
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); return 0;
                    case LoadMaterialDestination.RotationModule:
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); return 0;
                    case LoadMaterialDestination.TemperatureTray1:
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3)); return 0;
                    case LoadMaterialDestination.TemperatureTray2:
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 4)); return 0;
                    case LoadMaterialDestination.FrontLoadCart:
                        {
                            //判断物料在吸嘴上携带时间，超过是要退回温度盘还是取小车上加热，卡小车的进料时间，也就是让其加热了
                            //卡料逻辑： 去温度盘没啥说的，设置物料去向就可以了 设置完去向后 初始化卡料加热时间
                            //去小车加热：
                            //1.吸嘴温度盘取料时设定物料吸嘴取走的时间
                            //2.前后小车放料是判断物料取走到现在的时间，>卡料时间 小车就会设置一个加热时间  < 加热时间是默认值 （注意，取料可能多轮，只要有一个物料要加热，这一批所有的都要加热，不能初始化掉，在第4步初始化）
                            //3.小车去下料点（先去下料点，通过状态卡 CT快 ），到达小车前面设置的加热时间 再设置小车状态可取
                            //4.设置加热时间为默认时间
                            TrayManager.GetInstance().m_LoadNozzle.RestoreNozzleDisabledStatus(); //恢复禁用一列，小车干涉
                            if (HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType != HandlerData.UIData.TempType.RoomTemp && //高低温
                                TrayManager.GetInstance().m_FrontCarryLoadTray.MaterialIsStuck())//卡料了
                            {
                                TempParamInf inf = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType == TempType.HighTemp ?
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._HighTemp :
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._LowTemp;
                                if (inf._LoadArmStuckGoPreTray == true)//是否勾选卡料去温度盘
                                {
                                    TempTray12_CanBePut();  //去温度盘 不管成功失败，下轮去放料
                                    TrayManager.GetInstance().m_FrontCarryLoadTray._MaterialHeatingTime = DateTime.MinValue;
                                    MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 7)); return 0;
                                }
                                else //去小车
                                {
                                    MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 5)); return 0;
                                }
                            }
                            else if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "上料点", 1) &&
                                     TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsFull() == false &&
                                     TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad) // 前上料小车
                            {
                                MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 5)); return 0;
                            }
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 7)); return 0;

                        }

                    case LoadMaterialDestination.BackLoadCart:
                        {
                            TrayManager.GetInstance().m_LoadNozzle.RestoreNozzleDisabledStatus(); //恢复禁用一列，小车干涉
                            if (HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType != HandlerData.UIData.TempType.RoomTemp &&
                                TrayManager.GetInstance().m_BackCarryLoadTray.MaterialIsStuck())//高低温
                            {
                                //判断物料在吸嘴上携带时间，超过是要退回温度盘还是取小车上加热，卡小车的进料时间，也就是让其加热了
                                TempParamInf inf = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType == TempType.HighTemp ?
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._HighTemp :
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._LowTemp;
                                if (inf._LoadArmStuckGoPreTray == true)//是否勾选卡料去温度盘
                                {
                                    TempTray12_CanBePut();  //去温度盘 不管成功失败，下轮去放料
                                    TrayManager.GetInstance().m_BackCarryLoadTray._MaterialHeatingTime = DateTime.MinValue;
                                    MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 7)); return 0;
                                }
                                else //去小车
                                {
                                    MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 6)); return 0;
                                }
                            }
                            else if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1) && 
                            TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsFull() == false && 
                            TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus == CarryCarStatus.ReadyLoad)//常温 后上料小车
                            {
                                MaterialCarryInfo._NozzleTakeTime = DateTime.MinValue;
                                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 6)); return 0;
                            }
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 7)); return 0;

                        }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 7));
                return 0;
            };

            _CodeFunctionMap["消息 上料吸嘴 重置状态"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadNozzle.NozzleArrIsEmpty())
                {
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = 0;
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.Unknown;
                }
                return 0;
            };
            #endregion

            #region  发送处理消息
            ///使用者：3-3
            _CodeFunctionMap["消息 上料料盘 物料是否为空"] = (NotifyInfo info) => 
            {
                bool isEmpty = TrayManager.GetInstance().m_LoadTray.TrayIsEmpty();
                if (isEmpty)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//空盘
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//有料
                }
                return 0;
            };
            //使用者：3-0,
            _CodeFunctionMap["消息 上料料盘 获取取料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadTray.TakeMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_LoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：3-2,
            _CodeFunctionMap["消息 上料吸嘴 设置上料料盘吸嘴取料点位"] = (NotifyInfo info) =>
            {
                SetNozzleWorkPt(true, "初始位", "上料料盘取放料基准点", "吸嘴取放料点");
                return 0;
            };
            //使用者：3-2,7-2，8-2,9-3，12-2
            _CodeFunctionMap["消息 上料吸嘴 根据取料数据打开真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIOs("左上料吸嘴破真空", 8, 0); //关闭所有破真空
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴吸真空", 1);//打开吸嘴真空
                Thread.Sleep(200);
                return 0;
            };
            //使用者：3-3
            _CodeFunctionMap["消息 上料吸嘴 根据取料数据检测吸嘴真空-结盘"] = (NotifyInfo info) =>
            {
                List<string> ngPoss = new List<string>();
                if (CoreWork.Instance.ReadIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴真空信号", 1, ref m_LoadNozzle_NozzleStatusVacuum, ref ngPoss))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 4));//成功
                }
                else
                {
                    if (HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._AutoSkip == false)//失败不自动跳过
                    {
                        if (TrayManager.GetInstance().m_LoadNozzle._TakeTrayNum < HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._TakeTrayNum) //判断自动重试次数次数
                        {
                            //自动重试
                            TrayManager.GetInstance().m_LoadNozzle._TakeTrayNum++;
                            CoreWork.Instance.SetLoadNozzleWorkPoint_ByNgPos(ngPoss);
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                            return 0;
                        }
                        else if (TrayManager.GetInstance().m_LoadNozzle._TakeFailSkipNum < HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._TakeFailSkipNum)
                        {
                            TrayManager.GetInstance().m_LoadNozzle._TakeFailSkipNum++;
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                            return 0;
                        }
                        string[] btnText = new string[] { "重取", "重新检测", "结盘", "跳过" }; //跳过就是默认料盘吸嘴没料
                        MyMessageBox_Nozzle myMessageBox_Nozzle = new MyMessageBox_Nozzle("检测到吸嘴取料失败", ngPoss, btnText);
                        string result = myMessageBox_Nozzle.ShowDialog();
                        if (result == btnText[0])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        }
                        else if (result == btnText[1])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        }
                        else if (result == btnText[2])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                        }
                        else if (result == btnText[3])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 4));
                        }
                    }
                    else
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                    }
                }
                return 0;
            };
            //使用者：9-3，12-3
            _CodeFunctionMap["消息 上料吸嘴 根据取料数据检测吸嘴真空"] = (NotifyInfo info) =>
            {
                List<string> ngPoss = new List<string>();
                if (CoreWork.Instance.ReadIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴真空信号", 1, ref m_LoadNozzle_NozzleStatusVacuum, ref ngPoss))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));//成功
                }
                else
                {
                    if (HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._AutoSkip == false)//失败不自动跳过
                    {
                        if (TrayManager.GetInstance().m_LoadNozzle._TakeTrayNum < HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._TakeTrayNum) //判断自动重试次数次数
                        {
                            //自动重试
                            TrayManager.GetInstance().m_LoadNozzle._TakeTrayNum++;
                            CoreWork.Instance.SetLoadNozzleWorkPoint_ByNgPos(ngPoss);
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                            return 0;
                        }
                        else if(TrayManager.GetInstance().m_LoadNozzle._TakeFailSkipNum < HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._TakeFailSkipNum)
                        {
                            TrayManager.GetInstance().m_LoadNozzle._TakeFailSkipNum++;
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                            return 0;
                        }
                        string[] btnText = new string[] { "重取", "重新检测", "跳过" };
                        MyMessageBox_Nozzle myMessageBox_Nozzle = new MyMessageBox_Nozzle("检测到吸嘴取料失败", ngPoss, btnText);
                        string result = myMessageBox_Nozzle.ShowDialog();
                        if (result == btnText[0])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        }
                        else if (result == btnText[1])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        }
                        else if (result == btnText[2])
                        {
                            _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                        }
                    }
                    else //自动跳过
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                    }
                }
                return 0;
            };

            //使用者：3-3,
            _CodeFunctionMap["消息 上料吸嘴 根据真空情况设置吸嘴上料料盘状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadTray.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_LoadNozzle, m_LoadNozzle_NozzleStatusVacuum);
                m_LoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
            //使用者：3-3,7-3,8-3，
            _CodeFunctionMap["消息 上料吸嘴 吸嘴是否取满||达到取料个数"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadNozzle.NozzleArrIsFull() ||
                (TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum == //这里必须要等于，没料就获取失败，在上边跳出
                 TrayManager.GetInstance().m_LoadNozzle.GetNozzleMaterialCount())
                )
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); // 结束
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); // 可取
                }
                return 0;
            };
          
            //使用者：4-1,
            _CodeFunctionMap["消息 前后上料小车 获取前小车放料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.PutMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_FrontCarryLoadTray.RowColToNum(row, col);
                    if (ptNum != -1) //到这一步不可能失败的  失败就是前面没卡住  而且必须把料放完
                    {
                        m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                }
                return 0;
            };
            //使用者：4-1,
            _CodeFunctionMap["消息 上料吸嘴 设置前小车吸嘴放料点位"] = (NotifyInfo info) =>
            {
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料前排吸嘴工站"), 0, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "前上料小车取放料基准点", "前上料小车取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料后排吸嘴工站"), 1, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "前上料小车取放料基准点", "前上料小车取放料点");
                SetNozzleWorkPt(true, "初始位", "前上料小车取放料基准点", "吸嘴取放料点");
                return 0;
            };
            //使用者：4-1,4-2,5-2,6-2，9-0
            _CodeFunctionMap["消息 上料吸嘴 根据放料数据关闭真空打开破真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴吸真空", 0);//关闭吸嘴真空
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴破真空", 1);//打开吸嘴破真空
                return 0;
            };
            //使用者：4-1,4-2.5-2,6-2,9-0
            _CodeFunctionMap["消息 上料吸嘴 根据放料数据关闭破真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴破真空", 0);//关闭吸嘴破真空
                return 0;
            };
            //使用者：4-1,4-2,5-2,6-2,9-1
            _CodeFunctionMap["消息 上料吸嘴 根据放料数据检测对应吸嘴"] = (NotifyInfo info) =>
            {
                if (m_reg.GetCValue("工作模式") == "空跑模式")
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                    return 0;
                }
                List<string> ngPoss = new List<string>();
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴吸真空", 1);//真空打开
                if (!CoreWork.Instance.ReadIO_ByMaterialsInfo(TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "左上料吸嘴真空信号", 0, ref m_LoadNozzle_NozzleStatusVacuum, ref ngPoss)) //检测到该放料的吸嘴打开真空仍然有信号，证明还有物料
                {
                    string[] btnText = new string[] { "重新放料", "重新检测" }; //卡死 必须处理好，真空信号坏就修好 料下不去就重新放 不允许跳过
                    MyMessageBox_Nozzle myMessageBox_Nozzle = new MyMessageBox_Nozzle("检测到吸嘴放料失败", ngPoss, btnText);
                    string result = myMessageBox_Nozzle.ShowDialog();
                    if (result == btnText[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    }
                    else if (result == btnText[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    }
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                return 0;
            };
            //使用者：4-1,
            _CodeFunctionMap["消息 上料吸嘴 设置吸嘴和前上料小车状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryLoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_LoadNozzle);
                return 0;
            };
            //使用者：4-1,4-2，5-3,6-3
            _CodeFunctionMap["消息 上料吸嘴 吸嘴是否全部下料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadNozzle.NozzleArrIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：4-1,
            _CodeFunctionMap["消息 前后上料小车 获取后小车放料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_BackCarryLoadTray.PutMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_FrontCarryLoadTray.RowColToNum(row, col);
                    if (ptNum != -1) //到这一步不可能失败的  失败就是前面没卡住  而且必须把料放完
                    {
                        m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                }
                return 0;
            };
            //使用者：4-1,
            _CodeFunctionMap["消息 上料吸嘴 设置后小车吸嘴放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料前排吸嘴工站"), 0, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "后上料小车取放料基准点", "后上料小车取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料后排吸嘴工站"), 1, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "后上料小车取放料基准点", "后上料小车取放料点");
                SetNozzleWorkPt(true, "初始位", "后上料小车取放料基准点", "吸嘴取放料点");

                return 0;
            };
            //使用者：4-2,
            _CodeFunctionMap["消息 上料吸嘴 设置吸嘴和后上料小车状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryLoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_LoadNozzle);
                return 0;
            };
            //使用者：5-0,
            _CodeFunctionMap["消息 温度盘1 获取放料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_TempTray1.PutMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    short ptNum = TrayManager.GetInstance().m_TempTray1.RowColToNum(row, col);
                    m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                HLog.Instance.WriteLog_Info($"温度1盘获取取料数据失败：温度1盘有 {TrayManager.GetInstance().m_TempTray1.GetEmptyCount()}  个空穴，吸嘴有:{TrayManager.GetInstance().m_LoadNozzle.GetNozzleMaterialCount()}  个物料");
                MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.TemperatureTray2;
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：5-2,7-2，
            _CodeFunctionMap["消息 上料吸嘴 设置温度盘1吸嘴取放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料前排吸嘴工站"), 0, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "温度盘1取放料基点", "温度盘1取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料后排吸嘴工站"), 1, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "温度盘1取放料基点", "温度盘1取放料点");
                SetNozzleWorkPt(true, "初始位", "温度盘1取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：5-3,
            _CodeFunctionMap["消息 上料吸嘴 设置吸嘴和温度盘1状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_TempTray1.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_LoadNozzle);
                return 0;
            };
            //使用者：6-0
            _CodeFunctionMap["消息 温度盘2 获取放料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_TempTray2.PutMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    short ptNum = TrayManager.GetInstance().m_TempTray2.RowColToNum(row, col);
                    m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                HLog.Instance.WriteLog_Info($"温度2盘获取取料数据失败：温度2盘有 {TrayManager.GetInstance().m_TempTray2.GetEmptyCount()}  个空穴，吸嘴有: {TrayManager.GetInstance().m_LoadNozzle.GetNozzleMaterialCount()}  个物料");
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：6-2，10-2
            _CodeFunctionMap["消息 上料吸嘴 设置温度盘2吸嘴取放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料前排吸嘴工站"), 0, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "温度盘2取放料基点", "温度盘2取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料后排吸嘴工站"), 1, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "温度盘2取放料基点", "温度盘2取放料点");
                SetNozzleWorkPt(true, "初始位", "温度盘2取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：6-3
            _CodeFunctionMap["消息 上料吸嘴 设置吸嘴和温度盘2状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_TempTray2.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_LoadNozzle);
                return 0;
            };
            //使用者：7-0，
            _CodeFunctionMap["消息 温度盘1 获取取料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_TempTray1.TakeMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_TempTray1.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：7-3，
            _CodeFunctionMap["消息 上料吸嘴 根据真空情况设置吸嘴温度盘1盘状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_TempTray1.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_LoadNozzle, m_LoadNozzle_NozzleStatusVacuum);
                m_LoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
            //使用者：8-3
            _CodeFunctionMap["消息 温度盘1 温度盘是否有料可下"] = (NotifyInfo info) =>
            {
                short count = TrayManager.GetInstance().m_TempTray1.GetTimeUpMaterialNum();
                if (count == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：8-0，
            _CodeFunctionMap["消息 温度盘2 获取取料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_TempTray2.TakeMaterial(TrayManager.GetInstance().m_LoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_TempTray2.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("上料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：8-3，
            _CodeFunctionMap["消息 上料吸嘴 根据真空情况设置吸嘴温度盘2盘状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_TempTray2.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_LoadNozzle, m_LoadNozzle_NozzleStatusVacuum);
                m_LoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
            //使用者：8-3
            _CodeFunctionMap["消息 温度盘2 温度盘是否有料可下"] = (NotifyInfo info) =>
            {
                short count = TrayManager.GetInstance().m_TempTray2.GetTimeUpMaterialNum();
                if (count == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：9-0，
            _CodeFunctionMap["消息 上料旋转 获取上料旋转放料数据"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadRotateTray.PutMaterial(TrayManager.GetInstance().m_LoadNozzle); //这样写是因为吸嘴对应旋转模组个数，走死点 如果不对应就不能这样写
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：9-0，
            _CodeFunctionMap["消息 上料吸嘴 设置上料旋转吸嘴取料点位"] = (NotifyInfo info) =>
            {
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料前排吸嘴工站"), 0, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "上料旋转取放料基点", "上料旋转取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("上料后排吸嘴工站"), 1, TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "上料旋转取放料基点", "上料旋转取放料点");
                SetNozzleWorkPt(true, "初始位", "上料旋转取放料基点", "吸嘴取放料点");

                return 0;
            }; 
            //使用者：9-1，
            _CodeFunctionMap["消息 上料吸嘴 设置吸嘴和旋转模组状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadRotateTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_LoadNozzle);
                return 0;
            };
            //使用者：9-3
            _CodeFunctionMap["消息 上料旋转 获取上料旋转取料数据"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadRotateTray.TakeMaterial(TrayManager.GetInstance().m_LoadNozzle);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：9-4,
            _CodeFunctionMap["消息 上料吸嘴 根据真空情况设置吸嘴旋转模组状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadRotateTray.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_LoadNozzle, m_LoadNozzle_NozzleStatusVacuum);
                m_LoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
           
            //使用者：11-1,
            _CodeFunctionMap["消息 前上下料小车 是否满足去上料点"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "上料点", 1))
                {
                    if (TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus != CarryCarStatus.ReadyLoad)
                    {
                        TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                    return 0;
                }
                if (TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == true && TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                return 0;
            };
            //使用者：11-0,12-0,
            _CodeFunctionMap["消息 前上下料小车 是否有料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() && TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty())
                {
                    ///有一个有料这一轮就不能禁用
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); //无料
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //有料
                return 0;
            };
           
            //使用者：11-1,
            _CodeFunctionMap["消息 前上下料小车 检测出盘飞拍结果"] = (NotifyInfo info) =>
            {
                //
                return 0;
            };
            //使用者：11-1,
            _CodeFunctionMap["消息 前上下料小车 检测出盘锁存结果"] = (NotifyInfo info) =>
            {
                //
                return 0;
            };
            //使用者：11-1,
            _CodeFunctionMap["消息 前上下料小车 设置不可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus = CarryCarStatus.CannotOperate;
                TrayManager.GetInstance().m_FrontCarryULoadTray._TrayStatus = CarryCarStatus.CannotOperate;
                return 0;
            };
            //使用者：11-1,
            _CodeFunctionMap["消息 前上下料小车 设置去上料点可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                TrayManager.GetInstance().m_FrontCarryULoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                return 0;
            };
            //使用者：12-1,
            _CodeFunctionMap["消息 后上下料小车 是否满足去上料点"] = (NotifyInfo info) =>
            {

                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1))
                {
                    if (TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus != CarryCarStatus.ReadyLoad)
                    {
                        TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                    return 0;
                }
                if (TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty() == true && TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                return 0;
            };
            //使用者：12-1,
            _CodeFunctionMap["消息 后上下料小车 检测出盘飞拍结果"] = (NotifyInfo info) =>
            {
                //
                return 0;
            };
            //使用者：12-1,
            _CodeFunctionMap["消息 后上下料小车 检测出盘锁存结果"] = (NotifyInfo info) =>
            {
                //
                return 0;
            };
           
            //使用者：11-2,
            _CodeFunctionMap["消息 前上下料小车 是否满足去下料点"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "下料点", 1) || TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty() == false)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                    return 0;
                }
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == true && 
                    TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == false &&
                    HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEBack) //只用后，相当于禁用前
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsFull() && TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty() == true)  
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                else if(CoreWork.Instance.LoadAreaIsEmpty() && (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == false || TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == false))
                {
                    //这个条件就已经包含结盘了
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                return 0;
            };
         
            //使用者：11-2,
            _CodeFunctionMap["消息 前上料小车 合成飞拍视觉指令"] = (NotifyInfo info) =>
            {
                string cmd = TrayManager.GetInstance().m_FrontCarryLoadTray.getVisionCmd_In();
                m_reg.SetCValue("前视觉发送变量", cmd);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：11-2,
            _CodeFunctionMap["消息 前上下料小车 检测进盘飞拍和锁存结果"] = (NotifyInfo info) =>//具体看后面是否要分开
            {
                //解析视觉消息 成功 +1步 失败 +2步
                string visionMsg = m_reg.GetCValue("前视觉接收变量");
                List<string> NgPos = new List<string>();
                if (TrayManager.GetInstance().m_BackCarryLoadTray.Check2DCCDResult(visionMsg, ref NgPos))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                double cmdNum = m_reg.GetDValue("前上料震料上限次数");
                double curNum = m_reg.GetDValue("前上料当前震料次数");
                if (curNum > cmdNum)// 达到自动震料次数，弹窗
                {
                    string[] BtnName = new string[] { "重新扫码", "忽略继续" }; //忽略也有料，继续
                    string resule = myMessageBox_Tray.ShowDialog("检测到翘料", NgPos, BtnName);
                    if (resule == BtnName[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); //震料，扫码
                    }
                    else if (resule == BtnName[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    }
                }
                else //没达到自动震料次数，自动震料
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                }
                return 0;
            };
            //使用者：11-2,
            _CodeFunctionMap["消息 前上料小车 卡料检测"] = (NotifyInfo info) =>
            {

                if (DateTime.Now < TrayManager.GetInstance().m_FrontCarryLoadTray._MaterialHeatingTime)
                {
                    Thread.Sleep(100);
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                    return 0;
                }
                TrayManager.GetInstance().m_FrontCarryLoadTray._MaterialHeatingTime = DateTime.MinValue;
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：11-2,
            _CodeFunctionMap["消息 前上下料小车 设置去下料点可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus = CarryCarStatus.ReadyULoad;
                TrayManager.GetInstance().m_FrontCarryULoadTray._TrayStatus = CarryCarStatus.ReadyULoad;
                return 0;
            };
            //使用者：12-1,
            _CodeFunctionMap["消息 后上下料小车 设置不可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus = CarryCarStatus.CannotOperate;
                TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus = CarryCarStatus.CannotOperate;
                return 0;
            };
            //使用者：12-1,
            _CodeFunctionMap["消息 后上下料小车 设置去上料点可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus = CarryCarStatus.ReadyLoad;
                return 0;
            };
            //使用者：11-2,
            _CodeFunctionMap["消息 后上下料小车 是否满足去下料点"] = (NotifyInfo info) =>
            {

                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "下料点", 1)|| TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus == CarryCarStatus.ReadyULoad)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                    return 0;
                }
                if (TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == true &&
                   TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty() == false &&
                   HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEFront)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                if (TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsFull() && TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty() == true) 
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                else if (CoreWork.Instance.LoadAreaIsEmpty() && (TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == false || TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty() == false))
                {
                    //这个条件就已经包含结盘了
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//去
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不去
                return 0;
            };
            
            //使用者：12-2,
            _CodeFunctionMap["消息 后上料小车 合成飞拍视觉指令"] = (NotifyInfo info) =>
            {
                string cmd = TrayManager.GetInstance().m_BackCarryLoadTray.getVisionCmd_In();
                m_reg.SetCValue("前视觉发送变量", cmd);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：12-2,
            _CodeFunctionMap["消息 后上下料小车 检测进盘飞拍和锁存结果"] = (NotifyInfo info) => //具体看后面是否要分开
            {
                //解析视觉消息 成功 +1步 失败 +2步
                string visionMsg = m_reg.GetCValue("后视觉接收变量");
                List<string> NgPos = new List<string>();
                if (TrayManager.GetInstance().m_BackCarryLoadTray.Check2DCCDResult(visionMsg, ref NgPos))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                double cmdNum = m_reg.GetDValue("前上料震料上限次数");
                double curNum = m_reg.GetDValue("前上料当前震料次数");
                if (curNum > cmdNum) // 达到自动震料次数，弹窗
                {
                    string[] BtnName = new string[] { "重新扫码", "忽略继续" }; //忽略也有料，继续
                    string resule = myMessageBox_Tray.ShowDialog("检测到翘料", NgPos, BtnName);
                    if (resule == BtnName[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); //震料，扫码
                    }
                    else if (resule == BtnName[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    }
                }
                else //没达到自动震料次数，自动震料
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                }
                return 0;
            };
            //使用者：12-2,
            _CodeFunctionMap["消息 后搬运小车 设置上下料小车状态"] = (NotifyInfo info) =>
            {
                string cmd = TrayManager.GetInstance().m_BackCarryLoadTray.getVisionCmd_In();
                m_reg.SetCValue("前视觉发送变量", cmd);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：12-2,
            _CodeFunctionMap["消息 后上料小车 卡料检测"] = (NotifyInfo info) =>
            {
                if (DateTime.Now < TrayManager.GetInstance().m_BackCarryLoadTray._MaterialHeatingTime)
                {
                    Thread.Sleep(100);
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                    return 0;
                }
                TrayManager.GetInstance().m_BackCarryLoadTray._MaterialHeatingTime = DateTime.MinValue;
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：12-2,
            _CodeFunctionMap["消息 后上下料小车 设置去下料点可操作状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus = CarryCarStatus.ReadyULoad;
                TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus = CarryCarStatus.ReadyULoad;
                return 0;
            };
            //使用者：20-0,
            _CodeFunctionMap["消息 前检测 前检测是否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == true &&
                   HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEBack//只是用后
                   )
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //不等
                    return 0;
                }
                bool a = TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty();
                bool b = TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty();
                if (TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty() == false || (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == true && CoreWork.Instance.LoadAreaIsEmpty() == true))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：20-0,
            _CodeFunctionMap["消息 前检测 当前能否取料"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "下料点", 1))
                {
                    if (TrayManager.GetInstance().m_FrontCarryLoadTray._TrayStatus == CarryCarStatus.ReadyULoad && 
                        TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty() == false && 
                        TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty() == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：20-1
            _CodeFunctionMap["消息 前检测 获取前上料小车物料信息"] = (NotifyInfo info) =>
            {
                YieldData.Instance.SetTestTakeTime(DateTime.Now);
                TrayManager.GetInstance().m_FrontCheckTray.MaterialConvey(TrayManager.GetInstance().m_FrontCarryLoadTray._Materials);
                TrayManager.GetInstance().m_FrontCarryLoadTray.SetTryAllMaterialStatus(false);
                return 0;
            };
            //使用者：20-1,23-1,
            _CodeFunctionMap["消息 前检测 根据穴位数据打开真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsStatus(TrayManager.GetInstance().m_FrontCheckTray._Materials, "前检测模组吸嘴真空", 1); //打开吸嘴真空
                return 0;
            };
            //使用者：20-1,23-1,
            _CodeFunctionMap["消息 前检测 根据穴位数据检测真空"] = (NotifyInfo info) =>
            {
                List<string> pos = new List<string>();
                if (!CoreWork.Instance.ReadIO_ByMaterialsStatus(TrayManager.GetInstance().m_FrontCheckTray._Materials, "前检测模组吸嘴真空信号", 1, ref pos))
                {
                    string[] btnName = new string[] { "重新取料", "重新检测", "跳过" };
                    string str = myMessageBox_Tray.ShowDialog("前检测到有物料没有取出来", pos, btnName);
                    if (str == btnName[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    else if (str == btnName[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        return 0;
                    }
                    else if (str == btnName[2])//跳过默认料无料
                    {
                        foreach (var item in pos)
                        {
                            var rowCol = TrayManager.GetInstance().m_FrontCheckTray.NumToRowCol(Convert.ToInt16(item));
                            if (rowCol.HasValue)
                            {
                                (short row, short col) = rowCol.Value;
                                TrayManager.GetInstance().m_FrontCheckTray.SetTrayMaterialStatus(row, col, false);
                            }
                        }
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                        return 0;
                    }
                }

                return 0;
            };
            //使用者：20-1,
            _CodeFunctionMap["消息 前检测 合成治具通讯信息"] = (NotifyInfo info) =>
            {
                //视觉给的是倒序，
                return 0;
            };
            _CodeFunctionMap["消息 后检测 合成治具通讯信息"] = (NotifyInfo info) =>
            {
                //
                return 0;
            };

            //使用者：21-0,
            _CodeFunctionMap["消息 后检测 后检测是否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == true && 
                    HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEFront//只是用前
                    )
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //不等
                    return 0;
                }


                if (TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty() == false || (TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == true&& CoreWork.Instance.LoadAreaIsEmpty() == true))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //不等
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//等
                return 0;
            };
            //使用者：20-0,
            _CodeFunctionMap["消息 后检测 当前能否取料"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "下料点", 1))
                {
                    if (TrayManager.GetInstance().m_BackCarryLoadTray._TrayStatus == CarryCarStatus.ReadyULoad &&
                        TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty() == false &&
                        TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty() == true)
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
         
            //使用者：21-1
            _CodeFunctionMap["消息 后检测 获取后上料小车物料信息"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCheckTray.MaterialConvey(TrayManager.GetInstance().m_BackCarryLoadTray._Materials);
                TrayManager.GetInstance().m_BackCarryLoadTray.SetTryAllMaterialStatus(false);
                return 0;
            };
            //使用者：21-1,24-1
            _CodeFunctionMap["消息 后检测 根据穴位数据打开真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsStatus(TrayManager.GetInstance().m_BackCheckTray._Materials, "前检测模组吸嘴真空", 1); //打开吸嘴真空
                return 0;
            };
            //使用者：21-1,24-1
            _CodeFunctionMap["消息 后检测 根据穴位数据检测真空"] = (NotifyInfo info) =>
            {
                List<string> pos = new List<string>();
                if (!CoreWork.Instance.ReadIO_ByMaterialsStatus(TrayManager.GetInstance().m_BackCheckTray._Materials, "前检测模组吸嘴真空信号", 1, ref pos))
                {
                    string[] btnName = new string[] { "重新取料", "跳过" };
                    string str = myMessageBox_Tray.ShowDialog("检测到有物料没有取出来", pos, btnName);
                    if (str == btnName[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    else if (str == btnName[1])
                    {
                        foreach (var item in pos)
                        {
                            var rowCol = TrayManager.GetInstance().m_BackCheckTray.NumToRowCol(Convert.ToInt16(item));
                            if (rowCol.HasValue)
                            {
                                (short row, short col) = rowCol.Value;
                                TrayManager.GetInstance().m_BackCheckTray.SetTrayMaterialStatus(row, col, false);
                            }
                        }
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                        return 0;
                    }
                }
                return 0;
            };
            //使用者：20-7
            _CodeFunctionMap["消息 前上料小车 是否有料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：22-0,
            _CodeFunctionMap["消息 前后检测 动态设置检测点|落料点"] = (NotifyInfo info) =>
            {
                short stationId = 1;//待完善
                NPoint pt0 = new NPoint();//当前位置
                NPoint pt1 = new NPoint();//落料点基点
                NPoint pt2 = new NPoint();//检测点基点
                NPoint pt3 = new NPoint();//落料点走点
                NPoint pt4 = new NPoint();//检测点走点
                pt0.index = -1;
                pt1.name = "落料点基点";
                pt2.name = "检测点基点";
                pt3.name = "落料点走点";
                pt4.name = "检测点走点";
                m_motion.GetPoint(stationId,ref pt0);
                m_motion.GetPoint(stationId,ref pt1);
                m_motion.GetPoint(stationId,ref pt2);
                m_motion.GetPoint(stationId,ref pt3);
                m_motion.GetPoint(stationId,ref pt4);
                bool frontcond1 = TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty();
                bool frontcond2 = TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty();

                bool backcond1 = TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty();
                bool backcond2 = TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty();
                if (frontcond1 == true && frontcond1 == true && m_reg.GetDValue("禁用前检测") > 0.5)
                {
                    pt3.pos[0] = pt0.pos[0];//前不检测  都给当前位置，不动
                    pt4.pos[0] = pt0.pos[0];
                }
                else
                {
                    pt3.pos[0] = pt1.pos[0];//前检测  都给基点位置，动
                    pt4.pos[0] = pt2.pos[0];
                }

                if (backcond1 == true && backcond1 == true && m_reg.GetDValue("禁用后检测") > 0.5)
                {
                    pt3.pos[1] = pt0.pos[1]; //后不检测 都给当前位置，不动
                    pt4.pos[1] = pt0.pos[1];
                }
                else
                {
                    pt3.pos[1] = pt1.pos[1];//后检测  都给基点位置，动
                    pt4.pos[1] = pt2.pos[1];
                }
                m_motion.SetPoint(stationId, pt0);
                m_motion.SetPoint(stationId, pt1);
                m_motion.SetPoint(stationId, pt2);
                m_motion.SetPoint(stationId, pt3);
                m_motion.SetPoint(stationId, pt4);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };

            //使用者：22-0,
            _CodeFunctionMap["消息 前后检测 接触模式判断"] = (NotifyInfo info) =>
            {
                TestArmInfo_ContactMode ContactMode = HandlerInfo.Instance._VarietySettingInfo._ArmInfo._ContactMode;

                switch (ContactMode)
                {
                    case TestArmInfo_ContactMode.直接接触:
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); return 0;
                    case TestArmInfo_ContactMode.落料接触:
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2)); return 0;
                    case TestArmInfo_ContactMode.直接软接触:
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3)); return 0;
                    case TestArmInfo_ContactMode.落料软接触:
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 4)); return 0;
                    default:
                        break;
                }
                return 0;
                //string ContactMode = m_reg.GetCValue("测试接触模式");
                //if (ContactMode == "直接-接触")
                //{
                //    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                //    return 0;
                //}
                //else if (ContactMode == "落料-接触")
                //{
                //    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                //    return 0;
                //}
                //else if (ContactMode == "直接-软接触")
                //{
                //    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                //    return 0;
                //}
                //else if (ContactMode == "落料-软接触")
                //{
                //    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 4));
                //    return 0;
                //}
                //return 0;
            };
            //使用者：22-1,22-2,22-3,22-4
            _CodeFunctionMap["消息 前检测 关闭所有穴位真空"] = (NotifyInfo info) =>
            {
                short row = (short)m_reg.GetDValue("检测模组行数");
                short col = (short)m_reg.GetDValue("检测模组列数");
                CoreWork.Instance.WriteIOs("前检测真空", row * col, 0);
                return 0;
            };
            //使用者：22-1,22-2,22-3,22-4
            _CodeFunctionMap["消息 前检测 打开所有穴位破真空"] = (NotifyInfo info) =>
            {
                short row = (short)m_reg.GetDValue("检测模组行数");
                short col = (short)m_reg.GetDValue("检测模组列数");
                CoreWork.Instance.WriteIOs("前检测破真空", row * col, 1);
                return 0;
            };
            //使用者：22-1,22-2,22-3,22-4
            _CodeFunctionMap["消息 前检测 关闭所有穴位破真空"] = (NotifyInfo info) =>
            {
                short row = (short)m_reg.GetDValue("检测模组行数");
                short col = (short)m_reg.GetDValue("检测模组列数");
                CoreWork.Instance.WriteIOs("前检测破真空", row * col, 0);
                return 0;
            };
            //使用者：22-1,22-2,22-3,22-4
            _CodeFunctionMap["消息 前检测 打开所有穴位真空检测信号"] = (NotifyInfo info) =>
            {
                short row = (short)m_reg.GetDValue("检测模组行数");
                short col = (short)m_reg.GetDValue("检测模组列数");
                CoreWork.Instance.WriteIOs("前检测真空", row * col, 1);
                List<string> pos = new List<string>();
                if (!CoreWork.Instance.ReadIO_All("前真空检测信号", 1, ref pos))
                {
                    string[] btnName = new string[] { "重新检测", "跳过" };
                    string str = myMessageBox_Tray.ShowDialog("检测到检测模组有料没有放下", pos, btnName);
                    if (str != btnName[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                    if (str != btnName[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：22-5,
            _CodeFunctionMap["消息 前后检测 合成治具通讯信息"] = (NotifyInfo info) =>
            {
               
                return 0;
            };
            
            //使用者：22-5,
            _CodeFunctionMap["消息 前后检测 发送信息到治具"] = (NotifyInfo info) =>
            {
                _TestStartTime = DateTime.Now;
                TrayManager.GetInstance().m_FrontCheckTray.SetTestStartTime();
                TrayManager.GetInstance().m_BackCheckTray.SetTestStartTime();
                return 0;
            };
            //使用者：22-5,
            _CodeFunctionMap["消息 前后检测 接收治具信息"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCheckTray.SetTestEndTime();
                TrayManager.GetInstance().m_BackCheckTray.SetTestEndTime();
                YieldData.Instance.SetTestTime(_TestStartTime,DateTime.Now);
                return 0;
            };
            //使用者：22-5,
            _CodeFunctionMap["消息 前后检测 解析治具信息"] = (NotifyInfo info) =>
            {

                return 0;
            };
            //使用者：22-5,
            _CodeFunctionMap["消息 前后检测 随机测试结果"] = (NotifyInfo info) =>
            {
                SetTestResults(TrayManager.GetInstance().m_FrontCheckTray._Materials);
                SetTestResults(TrayManager.GetInstance().m_BackCheckTray._Materials);
                return 0;
            };
            //使用者：23-0,
            _CodeFunctionMap["消息 前检测 是否放料"] = (NotifyInfo info) =>
            {
               
                if (TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：23-0,
            _CodeFunctionMap["消息 前检测 当前能否放料"] = (NotifyInfo info) =>
            {
                bool a = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "shang料点", 1);
                bool b = TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty();


                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "上料点", 1) && 
                TrayManager.GetInstance().m_FrontCarryULoadTray._TrayStatus == CarryCarStatus.ReadyLoad && 
                TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：23-1,
            _CodeFunctionMap["消息 前检测 传递消息给前下料小车"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryULoadTray.MaterialConvey(TrayManager.GetInstance().m_FrontCheckTray._Materials);
                TrayManager.GetInstance().m_FrontCheckTray.SetTryAllMaterialStatus(false);
                return 0;
            };

            //使用者：24-0,
            _CodeFunctionMap["消息 后检测 是否放料"] = (NotifyInfo info) =>
            {

                if (TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：24-0,
            _CodeFunctionMap["消息 后检测 当前能否放料"] = (NotifyInfo info) =>
            {
                bool a = CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1);
                bool b= TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus == CarryCarStatus.ReadyLoad;
                bool c = TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty();
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "上料点", 1) &&
                TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus == CarryCarStatus.ReadyLoad &&
                TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：24-1,
            _CodeFunctionMap["消息 后检测 传递消息给后下料小车"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryULoadTray.MaterialConvey(TrayManager.GetInstance().m_BackCheckTray._Materials);
                TrayManager.GetInstance().m_BackCheckTray.SetTryAllMaterialStatus(false);
                return 0;
            };
           
            //使用者：25-3
            _CodeFunctionMap["消息 OK下料 OK盘是否满料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto1ULoadTray.TrayIsFull())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//满盘
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不满
                return 0;
            };
            //使用者：25-3
            _CodeFunctionMap["消息 OK下料 是否有OK物料"] = (NotifyInfo info) =>
            {
                if (null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto1ULoadTray._MaterialTestStatus))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//找到产品，也就证明有要放到OK盘的产品
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//无
                return 0;
            };
            //使用者：25-3
            _CodeFunctionMap["消息 NG1下料 NG1盘是否满料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto2ULoadTray.TrayIsFull())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//满盘
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不满
                return 0;
            };
            //使用者：25-3
            _CodeFunctionMap["消息 NG1下料 是否有NG1物料"] = (NotifyInfo info) =>
            {
                var pos = TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto2ULoadTray._MaterialTestStatus);
                if (pos.HasValue)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//无
                return 0;
            };
            //使用者：25-3
            _CodeFunctionMap["消息 NG2下料 是否有NG2物料"] = (NotifyInfo info) =>
            {
                if (null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto3ULoadTray._MaterialTestStatus))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//无
                return 0;
            };

            //使用者：26-0
            _CodeFunctionMap["消息 上料料盘 是否空盘"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_LoadTray.TrayIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };

            //使用者：26-2
            _CodeFunctionMap["消息  重置Auto1盘物料状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_Auto1ULoadTray.SetTryAllMaterialStatus(false);
                return 0;
            };
            //使用者：26-3
            _CodeFunctionMap["消息  重置Auto2盘物料状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_Auto2ULoadTray.SetTryAllMaterialStatus(false);
                return 0;
            };
            //使用者：26-4
            _CodeFunctionMap["消息  重置Auto3盘物料状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_Auto3ULoadTray.SetTryAllMaterialStatus(false);
                return 0;
            };
            //使用者：26-2
            _CodeFunctionMap["消息 重置上料料盘状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_LoadTray.SetTryAllMaterialStatus(true);
                return 0;
            };
            //使用者：30-0
            _CodeFunctionMap["消息 OK盘 是否满盘"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto1ULoadTray.TrayIsFull())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：31-0
            _CodeFunctionMap["消息 NG1盘 是否满盘"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto2ULoadTray.TrayIsFull())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：32-0
            _CodeFunctionMap["消息 NG2盘 是否满盘"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto2ULoadTray.TrayIsFull())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };

            #endregion

            #region 下料区域发送处理消息

            #region 下吸嘴共用
            //使用者：28-2，29-2 ,31-2
            _CodeFunctionMap["消息 下料吸嘴 根据取料数据打开真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIOs("右下料吸嘴破真空", 8, 0); //关闭所有破真空
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "右下料吸嘴吸真空", 1);//打开吸嘴真空
                CoreWork.Instance.Sleep(200);
                return 0;
            };
            //使用者：28-3,29-3,31-3
            _CodeFunctionMap["消息 下料吸嘴 根据取料数据检测吸嘴真空"] = (NotifyInfo info) =>
            {
                if (HandlerInfo.Instance._ModeSettingInfo._WorkMode == WorkMode.Dry1)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));//成功
                    return 0;
                }

                List<string> ngPoss = new List<string>();
                if (CoreWork.Instance.ReadIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "右下料吸嘴真空信号", 1, ref m_ULoadNozzle_NozzleStatusVacuum, ref ngPoss))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));//成功
                }
                else
                {
                    string[] btnText = new string[] { "重取", "重新检测", "跳过" }; //跳过就是默认料盘吸嘴没料
                    MyMessageBox_Nozzle myMessageBox_Nozzle = new MyMessageBox_Nozzle("检测到吸嘴取料失败", ngPoss, btnText);
                    string result = myMessageBox_Nozzle.ShowDialog();
                    if (result == btnText[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    }
                    else if (result == btnText[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    }
                    else if (result == btnText[2])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                    }
                }
                return 0;
            };

            //使用者：28-3,29-3
            _CodeFunctionMap["消息 判断下料吸嘴是否取满"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_ULoadNozzle.NozzleArrIsFull())
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//已满
                else
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//不满
                return 0;
            };
            _CodeFunctionMap["消息 前下料小车 是否继续取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_ULoadNozzle.NozzleArrIsFull() || TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == true)
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//不取
                else
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//取
                return 0;
            };
            //使用者：30-2,32-2,33-2,34-2,35-2,36-2,37-2
            _CodeFunctionMap["消息 下料吸嘴 根据放料数据关闭真空打开破真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "下料吸嘴吸真空", 0);//关闭吸嘴真空
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "下料吸嘴破真空", 1);//打开吸嘴破真空
                return 0;
            };

            //使用者：30-2,32-2,33-2,34-2,35-2,36-2,37-2
            _CodeFunctionMap["消息 下料吸嘴 根据放料数据关闭破真空"] = (NotifyInfo info) =>
            {
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "下料吸嘴破真空", 0);//关闭吸嘴破真空
                return 0;
            };
            //使用者：30-3,32-3,33-3,34-3,35-3,36-3,37-3
            _CodeFunctionMap["消息 下料吸嘴 根据放料数据检测对应吸嘴"] = (NotifyInfo info) =>
            {
                if (HandlerInfo.Instance._ModeSettingInfo._WorkMode == WorkMode.Dry1)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));//成功
                    return 0;
                }
                List<string> ngPoss = new List<string>();
                CoreWork.Instance.WriteIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "下料吸嘴真空", 1);//真空打开
                if (!CoreWork.Instance.ReadIO_ByMaterialsInfo(TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "下料吸嘴真空", 0, ref m_ULoadNozzle_NozzleStatusVacuum, ref ngPoss)) //检测到该放料的吸嘴打开真空仍然有信号，证明还有物料
                {
                    string[] btnText = new string[] { "重新放料", "重新检测", "跳过" };
                    MyMessageBox_Nozzle myMessageBox_Nozzle = new MyMessageBox_Nozzle("检测到吸嘴放料失败", ngPoss, btnText);
                    string result = myMessageBox_Nozzle.ShowDialog();
                    if (result == btnText[0])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    }
                    else if (result == btnText[1])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    }
                    else if (result == btnText[2])
                    {
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                    }
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                return 0;
            };

            #endregion

            #region 取料检测
            //使用者：27-0,27-3
            _CodeFunctionMap["消息 下料吸嘴 是否有料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_ULoadNozzle.NozzleArrIsEmpty())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：27-1
            _CodeFunctionMap["消息 下料旋转 能否取料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_ULoadRotateTray.TrayIsEmpty() == false)
                {
                    MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.UloadTray;
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = -1;
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); //能取
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：27-1
            _CodeFunctionMap["消息 前下料小车 能否取料"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("前梭车工站"), "下料点", 1) &&
                    TrayManager.GetInstance().m_FrontCarryULoadTray._TrayStatus == CarryCarStatus.ReadyULoad &&
                    TrayManager.GetInstance().m_FrontCarryULoadTray.TrayIsEmpty() == false)
                {
                    //能取 设置去向
                    if (HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._RotationInfo._ULoadRotation != RotationType.Rot0)//启用了旋转
                    {
                        MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.RotationModule;
                        TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = TrayManager.GetInstance().m_ULoadRotateTray.GetEmptyCount();
                    }
                    else
                    {
                        MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.UloadTray;
                        TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = -1;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1)); // 能取
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：27-1
            _CodeFunctionMap["消息 后下料小车 能否取料"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(m_motion.GetStationIDByName("后梭车工站"), "下料点", 1) &&
                TrayManager.GetInstance().m_BackCarryULoadTray._TrayStatus == CarryCarStatus.ReadyULoad &&
                TrayManager.GetInstance().m_BackCarryULoadTray.TrayIsEmpty() == false)
                {
                    //能取 设置去向
                    if (HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._RotationInfo._ULoadRotation != RotationType.Rot0)//启用了旋转
                    {
                        MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.RotationModule;
                        TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = TrayManager.GetInstance().m_ULoadRotateTray.GetEmptyCount();
                    }
                    else
                    {
                        MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.UloadTray;
                        TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = -1;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：27-1
            _CodeFunctionMap["消息 下料吸嘴  是否在初始位"] = (NotifyInfo info) =>
            {
                if (CoreWork.Instance.IsNearPoint(0, "初始位", 2) == false) 
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 3));
                return 0;
            };
            _CodeFunctionMap["消息 下料吸嘴 重置状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._MaxTakeNum = 0;
                MaterialCarryInfo._ULoadMaterialDestination = ULoadMaterialDestination.Unknown;
                return 0;
            };
            #endregion

            #region 放料检测
            //使用者：27-3
            _CodeFunctionMap["消息 下料旋转 能否放料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_ULoadRotateTray.TrayIsFull() == false && //不满
                    HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._RotationInfo._ULoadRotation != RotationType.Rot0 && 
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.RotationModule) //不禁用旋转
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：27-3
            _CodeFunctionMap["消息 Auto1 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满  3.搬运不在干涉区  4.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Auto1ULoadTray.TrayIsFull() == false && //不满
                    m_reg.GetDValue("搬运模组在下料区") < 1 &&
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto1ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray) 
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            //使用者：27-3
            _CodeFunctionMap["消息 Auto2 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满  3.搬运不在干涉区  4.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Auto2ULoadTray.TrayIsFull() == false && //不满
                    m_reg.GetDValue("搬运模组在下料区") < 1 &&
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto2ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray) 

                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：27-3
            _CodeFunctionMap["消息 Auto3 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满  3.搬运不在干涉区  4.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Auto3ULoadTray.TrayIsFull() == false && //不满
                    m_reg.GetDValue("搬运模组在下料区") < 1 &&
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Auto3ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：27-3
            _CodeFunctionMap["消息 Fix1 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满    3.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Fix1ULoadTray.TrayIsFull() == false && //不满
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Fix1ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：27-3
            _CodeFunctionMap["消息 Fix2 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满    3.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Fix2ULoadTray.TrayIsFull() == false && //不满
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Fix2ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            //使用者：27-3
            _CodeFunctionMap["消息 Fix3 能否放料"] = (NotifyInfo info) =>
            {
                // 1.IO检测有Auto1盘  2.不满    3.有要去Auto1的物料
                if (TrayManager.GetInstance().m_Fix3ULoadTray.TrayIsFull() == false && //不满
                    null != TrayManager.GetInstance().m_ULoadNozzle.FindFirstHaveMaterialNozzle_ByTestResult(TrayManager.GetInstance().m_Fix3ULoadTray._MaterialTestStatus) &&
                    MaterialCarryInfo._ULoadMaterialDestination == ULoadMaterialDestination.UloadTray)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            #endregion

            #region 前下料小车取料

            //使用者：28-1
            _CodeFunctionMap["消息 前下料小车 获取取料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCarryULoadTray.TakeMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_FrontCarryULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                }
                return 0;
            };
            //使用者：28-2
            _CodeFunctionMap["消息 下料吸嘴 设置前下料小车吸嘴取料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "前下料小车取放料基点", "前下料小车取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "前下料小车取放料基点", "前下料小车取放料点");
                SetNozzleWorkPt(false, "初始位", "前下料小车取放料基点", "吸嘴取放料点");

                return 0;
            };

            //使用者：28-3
            _CodeFunctionMap["消息 下料吸嘴 根据真空情况设置吸嘴前下料小车状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_FrontCarryULoadTray.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_ULoadNozzle, m_ULoadNozzle_NozzleStatusVacuum);
                m_ULoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
            #endregion

            #region 后下料小车取料
            //使用者：29-0
            _CodeFunctionMap["消息 后下料小车 获取取料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_BackCarryULoadTray.TakeMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_BackCarryULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                }
                return 0;
            };

            //使用者：29-2
            _CodeFunctionMap["消息 下料吸嘴 设置后下料小车吸嘴取料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "后下料小车取放料基准点", "后下料小车取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "后下料小车取放料基准点", "后下料小车取放料点");
                SetNozzleWorkPt(false, "初始位", "后下料小车取放料基准点", "吸嘴取放料点");

                return 0;
            };

            //使用者：29-3
            _CodeFunctionMap["消息 下料吸嘴 根据真空情况设置吸嘴后下料小车状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_BackCarryULoadTray.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_ULoadNozzle, m_ULoadNozzle_NozzleStatusVacuum);
                m_ULoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };
            #endregion

            #region 下料旋转放料
            //使用者：30-0,
            _CodeFunctionMap["消息 下料旋转 获取下料旋转放料数据"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_ULoadRotateTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle); //这样写是因为吸嘴对应旋转模组个数，走死点 如果不对应就不能这样写
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：30-2,31-2
            _CodeFunctionMap["消息 下料吸嘴 设置下料旋转吸嘴取料点位"] = (NotifyInfo info) =>
            {
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "下料旋转取放料基点", "下料旋转取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "下料旋转取放料基点", "下料旋转取放料点");
                SetNozzleWorkPt(false, "初始位", "下料旋转取放料基点", "吸嘴取放料点");

                return 0;
            };

            //使用者：30-3,
            _CodeFunctionMap["消息 下料吸嘴 设置吸嘴和旋转模组状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_ULoadRotateTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion


            #region 下料旋转取料
            //使用者：31-0,
            _CodeFunctionMap["消息 下料旋转 获取下料旋转取料数据"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_ULoadRotateTray.TakeMaterial(TrayManager.GetInstance().m_ULoadNozzle);
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：31-3,
            _CodeFunctionMap["消息 下料吸嘴 根据真空情况设置吸嘴旋转模组状态"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_ULoadRotateTray.SetTrayMaterialStatus_Take(TrayManager.GetInstance().m_ULoadNozzle, m_ULoadNozzle_NozzleStatusVacuum);
                m_ULoadNozzle_NozzleStatusVacuum = null;
                return 0;
            };

            #endregion

            #region Auto1放料
            //使用者：32-0
            _CodeFunctionMap["消息 Auto1 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto1ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_Auto1ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                return 0;
            };
            //使用者：32-2
            _CodeFunctionMap["消息 下料吸嘴 设置Auto1盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto1取放料基准点", "Auto1取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto1取放料基准点", "Auto1取放料点");
                SetNozzleWorkPt(false, "初始位", "Auto1取放料基准点", "吸嘴取放料点");

                return 0;
            };

            //使用者：32-3
            _CodeFunctionMap["消息 Auto1下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Auto1ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };

            #endregion

            #region Auto2放料
            //使用者：32-0
            _CodeFunctionMap["消息 Auto2下料 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto2ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    short ptNum = TrayManager.GetInstance().m_Auto2ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };

            //使用者：33-2
            _CodeFunctionMap["消息 下料吸嘴 设置Auto2盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto2取放料基点", "Auto2取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto2取放料基点", "Auto2取放料点");
                SetNozzleWorkPt(false, "初始位", "Auto2取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：33-3
            _CodeFunctionMap["消息Auto2下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Auto2ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion

            #region Auto3放料
            //使用者：34-0
            _CodeFunctionMap["消息 Auto3下料 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Auto3ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_Auto3ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            //使用者：34-2
            _CodeFunctionMap["消息 下料吸嘴 设置Auto3盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto3取放料基点", "Auto3取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Auto3取放料基点", "Auto3取放料点");
                SetNozzleWorkPt(false, "初始位", "Auto3取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：34-3
            _CodeFunctionMap["消息 Auto3下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Auto3ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion

            #region Fix1放料
            //使用者：35-0
            _CodeFunctionMap["消息 Fix1下料 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Fix1ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_Fix1ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//获取成功
                return 0;
            };
            //使用者：35-2
            _CodeFunctionMap["消息 下料吸嘴 设置Fix1盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix1取放料基点", "Fix1取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix1取放料基点", "Fix1取放料点");
                SetNozzleWorkPt(false, "初始位", "Fix1取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：35-3
            _CodeFunctionMap["消息 Fix1下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Fix1ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion

            #region Fix2放料
            //使用者：36-0
            _CodeFunctionMap["消息 Fix2下料 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Fix2ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_Fix2ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                return 0;
            };
            //使用者：36-2
            _CodeFunctionMap["消息 下料吸嘴 设置Fix2盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix2取放料基点", "Fix2取放料点");
                //CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix2取放料基点", "Fix2取放料点");
                SetNozzleWorkPt(false, "初始位", "Fix2取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：36-3
            _CodeFunctionMap["消息 Fix2下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Fix2ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion

            #region Fix3放料
            //使用者：36-0
            _CodeFunctionMap["消息 Fix3下料 获取下料数据"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_Fix3ULoadTray.PutMaterial(TrayManager.GetInstance().m_ULoadNozzle))
                {
                    short ptNum = -1;
                    short row = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Row;
                    short col = TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._Col;
                    ptNum = TrayManager.GetInstance().m_Fix3ULoadTray.RowColToNum(row, col);
                    if (ptNum != -1)
                    {
                        m_reg.SetDValue("下料模组走料盘点位置", ptNum);
                        _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));//获取成功
                        return 0;
                    }
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));//失败
                return 0;
            };
            //使用者：36-2
            _CodeFunctionMap["消息 下料吸嘴 设置Fix3盘吸嘴放料点位"] = (NotifyInfo info) =>
            {
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料前排吸嘴工站"), 0, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix3取放料基点", "Fix3取放料点");
               // CoreWork.Instance.SetNozzleWorkPoint(m_motion.GetStationIDByName("下料后排吸嘴工站"), 1, TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark, "初始位", "Fix3取放料基点", "Fix3取放料点");
                SetNozzleWorkPt(false, "初始位", "Fix2取放料基点", "吸嘴取放料点");

                return 0;
            };
            //使用者：36-3
            _CodeFunctionMap["消息 Fix3下料 设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                if (m_ULoadNozzle_NozzleStatusVacuum != null)
                {
                    TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])m_ULoadNozzle_NozzleStatusVacuum.Clone();
                    m_ULoadNozzle_NozzleStatusVacuum = null;
                }
                TrayManager.GetInstance().m_Fix3ULoadTray.SetTrayMaterialStatus_Put(TrayManager.GetInstance().m_ULoadNozzle);
                return 0;
            };
            #endregion

            #endregion

            #region GRR测试流程
            /*    整体思路：
             * 1. 首先要先把 检测口的禁用数据  记录下来，检测完后恢复检测前的状态
             * 2. 已知条件：1. 前后检测分别启用哪些检测口(也就是那些穴位启不启用) 2.物料个数 (默认物料是按行一个一个放)
             * 3. 外层大循环(最多两次  前后检测其实一样，如果启用前，就先把前检测启用的检测口检测所有物料  再判断后检测是否启用 再把后检测每个检测口检测每个物料)
             * 4. 为每个物料都设置一个信息携带着  ：1.物料编号(用于物料的唯一标识) 2.未检测的通道，3.检测结果  
             * 5. 取料： 如果有未检测的通道，就取，
             * 6. 放料： 如果当前检测口没检测过这个物料，就放， 
             * 7. 判断： 所有物料，所有通道是否都检测完毕 
             * 8. 循环结构： 第1层：用户设定检测轮数   第2层：前后(如果启用的话) 第三层：所有物料，所有检测口 是否都已检测  
             * 9.  取 放料 要单独写算法了  注意：每次取料 放料 检测 都要信息传递，这个算法物料携带信息不能错乱 消息 GRR 获取取料数据
             */
            _CodeFunctionMap["消息 GRR 初始化数据"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance.InitData();
                return 0;
            };
            _CodeFunctionMap["消息 GRR 数据记录"] = (NotifyInfo info) =>
            {

                return 0;
            };
            _CodeFunctionMap["消息 GRR 清除数据"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._loadingTray._IsHavePos.Clear();
                return 0;
            };
            _CodeFunctionMap["消息 GRR 获取取料数据"] = (NotifyInfo info) =>
            {
                if (!DetectionSystem_Grr.Instance._loadingTray.TakeMaterial(DetectionSystem_Grr.Instance._NozzleArray))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 根据取料数据设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._loadingTray.setMaterialStatus_Take(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 上料 吸嘴已满或料盘无料"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._NozzleArray.getNozzleMaterialCount() == 8 || DetectionSystem_Grr.Instance._loadingTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;

                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                return 0;
            };
            _CodeFunctionMap["消息 GRR 获取下料数据"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._loadingTray.PutMaterial(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 根据下料数据设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._loadingTray.setMaterialStatus_Put(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 上料盘是否还有物料"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._loadingTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };

            //前小车
            _CodeFunctionMap["消息 GRR 前小车获取放料数据"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._FrontTray.PutMaterial(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车根据放料数据设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._FrontTray.setTrayMaterialStatus_ByNozzleArray_Put(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车获取取料数据"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._FrontTray.TakeMaterial(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车根据取料数据设置吸嘴料盘状态"] = (NotifyInfo info) =>
            {
                DetectionSystem_Grr.Instance._FrontTray.setTrayMaterialStatus_ByNozzleArray_Take(DetectionSystem_Grr.Instance._NozzleArray);
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车 吸嘴是否无料"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._NozzleArray.getNozzleMaterialCount() == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车 是否满料"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._FrontTray.TrayIsFull() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 吸嘴是否已满"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._NozzleArray.getNozzleMaterialCount() == 8 || DetectionSystem_Grr.Instance._FrontTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 吸嘴是否已空"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._NozzleArray.getNozzleMaterialCount() == 0)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 前小车是否还有物料"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._FrontTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                return 0;
            };
            _CodeFunctionMap["消息 GRR 物料是否检测完毕"] = (NotifyInfo info) =>
            {
                if (DetectionSystem_Grr.Instance._loadingTray.MaterialIsAllChecked())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };

            #endregion

            #region  前检测流程单压头
            _CodeFunctionMap["消息 前检测 前检测是否有料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCheckTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            _CodeFunctionMap["消息 前检测 物料是否已测试"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_FrontCheckTray.MaterialIsChecked() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            #endregion

            #region  前检测流程单压头
            _CodeFunctionMap["消息 后检测 后检测是否有料"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_BackCheckTray.TrayIsEmpty() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            _CodeFunctionMap["消息 后检测 物料是否已测试"] = (NotifyInfo info) =>
            {
                if (TrayManager.GetInstance().m_BackCheckTray.MaterialIsChecked() == true)
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                    return 0;
                }
                _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                return 0;
            };
            #endregion

            #region  后检测流程单压头

            #endregion

            #region =======料仓=======
            _CodeFunctionMap["消息 重置上料料盘为空"] = (NotifyInfo info) =>
            {
                TrayManager.GetInstance().m_Auto1ULoadTray.SetTryAllMaterialStatus(true);
                TrayManager.GetInstance().m_Auto2ULoadTray.SetTryAllMaterialStatus(true);
                TrayManager.GetInstance().m_Auto3ULoadTray.SetTryAllMaterialStatus(true);
                return 0;
            };
            _CodeFunctionMap["消息 进料仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return LoadingTray_Module_进料仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置进料仓初始化完成"] = (NotifyInfo info) =>
            {
                LoadingTray_Module_进料仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置进料仓流水线速度-高速"] = (NotifyInfo info) =>
            {

                LoadingTray_Module_进料仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);

                return 0;
            };
            _CodeFunctionMap["消息 设置进料仓流水线速度-中速"] = (NotifyInfo info) =>
            {

                LoadingTray_Module_进料仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);

                return 0;
            };
            _CodeFunctionMap["消息 设置进料仓流水线速度-低速"] = (NotifyInfo info) =>
            {

                LoadingTray_Module_进料仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);

                return 0;
            };
            _CodeFunctionMap["消息 进料仓敲击料盘"] = (NotifyInfo info) =>
            {
                LoadingTray_Module_进料仓.Instance.KnockTheTray();
                return 0;
            };
            _CodeFunctionMap["消息 出空盘仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return OutEmptyTray_Module_出空盘仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置出空盘仓初始化完成"] = (NotifyInfo info) =>
            {
                OutEmptyTray_Module_出空盘仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置出空盘仓流水线速度-高速"] = (NotifyInfo info) =>
            {

                OutEmptyTray_Module_出空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);

                return 0;
            };
            _CodeFunctionMap["消息 设置出空盘仓流水线速度-中速"] = (NotifyInfo info) =>
            {

                OutEmptyTray_Module_出空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);

                return 0;
            };
            _CodeFunctionMap["消息 设置出空盘仓流水线速度-低速"] = (NotifyInfo info) =>
            {

                OutEmptyTray_Module_出空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);

                return 0;
            };

            _CodeFunctionMap["消息 进空盘仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return INEmptyTray_Module_进空盘仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置进空盘仓初始化完成"] = (NotifyInfo info) =>
            {
                INEmptyTray_Module_进空盘仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置进空盘仓流水线速度-高速"] = (NotifyInfo info) =>
            {

                INEmptyTray_Module_进空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);

                return 0;
            };
            _CodeFunctionMap["消息 设置进空盘仓流水线速度-中速"] = (NotifyInfo info) =>
            {
                INEmptyTray_Module_进空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);
                return 0;
            };
            _CodeFunctionMap["消息 设置进空盘仓流水线速度-低速"] = (NotifyInfo info) =>
            {
                INEmptyTray_Module_进空盘仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);
                return 0;
            };
            _CodeFunctionMap["消息 Auto1盘仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return AutoTray_Module_Auto1仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置Auto1盘仓初始化完成"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto1仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto1盘仓流水线速度-高速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto1仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto1盘仓流水线速度-中速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto1仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto1盘仓流水线速度-低速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto1仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);
                return 0;
            };
            _CodeFunctionMap["消息 Auto1盘仓敲击料盘"] = (NotifyInfo info) =>
            {

                AutoTray_Module_Auto1仓.Instance.KnockTheTray();

                return 0;
            };
            _CodeFunctionMap["消息 Auto2盘仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return AutoTray_Module_Auto2仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置Auto2盘仓初始化完成"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto2仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto2盘仓流水线速度-高速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto2仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto2盘仓流水线速度-中速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto2仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto2盘仓流水线速度-低速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto2仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);
                return 0;
            };
            _CodeFunctionMap["消息 Auto2盘仓敲击料盘"] = (NotifyInfo info) =>
            {

                AutoTray_Module_Auto2仓.Instance.KnockTheTray();

                return 0;
            };
            _CodeFunctionMap["消息 Auto3盘仓料仓检测逻辑"] = (NotifyInfo info) =>
            {
                return AutoTray_Module_Auto3仓.Instance.Runfun(info);
            };
            _CodeFunctionMap["消息 设置Auto3盘仓初始化完成"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto3仓.Instance.SetAxisHomeFinish();
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto3盘仓流水线速度-高速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto3仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.High);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto3盘仓流水线速度-中速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto3仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Medium);
                return 0;
            };
            _CodeFunctionMap["消息 设置Auto3盘仓流水线速度-低速"] = (NotifyInfo info) =>
            {
                AutoTray_Module_Auto3仓.Instance.SetSpeed(BaseTrayModule.SpeedMode.Low);
                return 0;
            };
            _CodeFunctionMap["消息 Auto3盘仓敲击料盘"] = (NotifyInfo info) =>
            {

                AutoTray_Module_Auto3仓.Instance.KnockTheTray();

                return 0;
            };

            _CodeFunctionMap["消息 搬运料盘X检测逻辑"] = (NotifyInfo info) =>
            {

                TransferTray_搬运料盘X.Instance.Runfun(info);

                return 0;
            };//
            _CodeFunctionMap["消息 设置搬运料盘X初始化完成"] = (NotifyInfo info) =>
            {

                TransferTray_搬运料盘X.Instance.SetAxisHomeFinish();

                return 0;
            };
            //
            _CodeFunctionMap["消息 搬运X-判断上料XY位置是否安全"] = (NotifyInfo info) =>
            {

                if(TransferTray_搬运料盘X.Instance.isStation_上料XY在上料区())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID+1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X-判断下料XY位置是否安全"] = (NotifyInfo info) =>
            {

                if (TransferTray_搬运料盘X.Instance.isStation_下料XY在下料区())
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID));
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复取盘完成-进料仓"] = (NotifyInfo info) =>
            {
                if(TransferTray_搬运料盘X.Instance.WaitForPickUp_Response_FromTrayModule("进料仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
              
                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复取盘完成-进空盘仓"] = (NotifyInfo info) =>
            {
                if (TransferTray_搬运料盘X.Instance.WaitForPickUp_Response_FromTrayModule("进空盘仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复放盘完成-Auto1仓"] = (NotifyInfo info) =>
            {
                if (TransferTray_搬运料盘X.Instance.WaitForPickDown_Response_FromTrayModule("Auto1仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复放盘完成-Auto2仓"] = (NotifyInfo info) =>
            {
                if (TransferTray_搬运料盘X.Instance.WaitForPickDown_Response_FromTrayModule("Auto2仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复放盘完成-Auto3仓"] = (NotifyInfo info) =>
            {
                if (TransferTray_搬运料盘X.Instance.WaitForPickDown_Response_FromTrayModule("Auto3仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X等待模组回复放盘完成-出空盘仓"] = (NotifyInfo info) =>
            {
                if (TransferTray_搬运料盘X.Instance.WaitForPickDown_Response_FromTrayModule("出空盘仓"))
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));

                }
                else
                {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-出空盘仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("出空盘仓");         
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-进料仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("进料仓");
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-进空盘仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("进空盘仓");
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-Auto1仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto1仓");
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-Auto2仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto2仓");
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-Auto3仓"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto3仓");
                return 0;
            };
            _CodeFunctionMap["消息 搬运X设置料盘去向-空"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.SetTray_NextPosition("空");
                return 0;
            };

            _CodeFunctionMap["消息 搬运X取进空盘仓料盘后设置料盘去向"] = (NotifyInfo info) =>
            {
                if(AutoTray_Module_Auto1仓.Instance.isAskForNewTray==true)
                {
                    TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto1仓");
                }
                else if (AutoTray_Module_Auto2仓.Instance.isAskForNewTray == true)
                {
                    TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto2仓");
                }
                else if (AutoTray_Module_Auto3仓.Instance.isAskForNewTray == true)
                {
                    TransferTray_搬运料盘X.Instance.SetTray_NextPosition("Auto3仓");
                }
                return 0;
            };
            _CodeFunctionMap["消息 搬运X放盘确认时间"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.VacuumReleaseTime_Check();
                return 0;
            };
            _CodeFunctionMap["消息 搬运X抓盘确认时间"] = (NotifyInfo info) =>
            {
                TransferTray_搬运料盘X.Instance.VacuumCheckTime_Check();
                return 0;
            };
            //消息 搬运X放盘确认时间
            //消息 搬运X设置料盘去向-空

            #endregion
        }




        /// <summary>
        /// 温度盘 1 2 是否可放料
        /// </summary>
        /// <returns></returns>
        public bool TempTray12_CanBePut()
        {
            short num;
            if (HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._UsePanel[0] == true)
            {
                num = TrayManager.GetInstance().m_TempTray1.GetEmptyCount();
                if (num > 0)
                {
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.TemperatureTray1;
                    return true;
                }
            }
            if (HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel._UsePanel[1] == true)
            {
                num = TrayManager.GetInstance().m_TempTray2.GetEmptyCount();
                if (num > 0)
                {
                    TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                    MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.TemperatureTray2;
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 前后上料小车能否放料
        /// </summary>
        /// <returns></returns>
        public bool FrontBackLoadCar_CanBePut()
        {
            short num;
            bool isEnableF = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType .USEBack&& TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsEmpty();
            bool isEnableB = HandlerInfo.Instance._VarietySettingInfo._TestMode._UseCarType == TestModeInfo_UseCarType.USEFront && TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsEmpty();
            if (isEnableB) LoadFrontOrBack = true; if (isEnableF) LoadFrontOrBack = false;
            if (isEnableF == false && TrayManager.GetInstance().m_FrontCarryLoadTray.TrayIsFull() == false && LoadFrontOrBack == true)
            {//正常上料
                num = TrayManager.GetInstance().m_FrontCarryLoadTray.GetEmptyCount();
                num = num > 8 ? (short)8 : num;//下面要计算这一轮放下去小车是否能放满，下次给另外一个小车放
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.FrontLoadCart;
                TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                // 如果（料的个数+这次要去放的个数 == 一共可放的个数）就满了 那下次就去放另外一个小车了
                LoadFrontOrBack = !(TrayManager.GetInstance().m_FrontCarryLoadTray.GetMaterialsCount() + num == TrayManager.GetInstance().m_FrontCarryLoadTray.GetCanBeLoadCount());
                return true;
            }
            else if (isEnableF == false && LoadFrontOrBack == true) //预取料等待放 //放料那里会卡位置和状态放料
            {
                num = TrayManager.GetInstance().m_FrontCarryLoadTray.GetCanBeLoadCount();
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.FrontLoadCart;
                return true;
            }
            //6.后上料小车
            if (isEnableB == false && TrayManager.GetInstance().m_BackCarryLoadTray.TrayIsFull() == false && LoadFrontOrBack == false)
            {
                num = TrayManager.GetInstance().m_BackCarryLoadTray.GetEmptyCount();
                num = num > 8 ? (short)8 : num;
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.BackLoadCart;
                TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                LoadFrontOrBack = (TrayManager.GetInstance().m_BackCarryLoadTray.GetMaterialsCount() + num == TrayManager.GetInstance().m_BackCarryLoadTray.GetCanBeLoadCount());
                return true;
            }
            else if (isEnableB == false && LoadFrontOrBack == false)
            {
                num = TrayManager.GetInstance().m_FrontCarryLoadTray.GetCanBeLoadCount();
                TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._MaxTakeNum = num;
                MaterialCarryInfo._LoadMaterialDestination = LoadMaterialDestination.FrontLoadCart;
                TrayManager.GetInstance().m_LoadNozzle.EnableNozzlesByCol(0); //禁用一列，小车干涉
                return true;
            }
            return false;
        }

        /// <summary>
        /// 为Material二维数组设置随机测试结果
        /// </summary>
        /// <param name="materials">要设置的Material数组</param>
        public void SetTestResults(Material[,] materials)
        {
            string[] okTestResults = BinSettingInfo.GetOkTestResult(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo); //OK测试结果数组
            double okPercentage = HandlerInfo.Instance._ModeSettingInfo._YieldRate / 100; //良率
            int minResult = 0;
            int maxResult = 16;

            // 检查材料数组和OK结果数组是否有效
            if (materials == null || okTestResults == null || okTestResults.Length == 0)
                return;

            Random random = new Random();
            int rows = materials.GetLength(0);
            int cols = materials.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (materials[row, col] != null)
                    {
                        if (random.NextDouble() < okPercentage)
                        {
                            // 随机选择一个OK测试结果
                            int okIndex;
                            do
                            {
                                okIndex = random.Next(okTestResults.Length);
                                materials[row, col]._MaterialInfo._TestResult = okTestResults[okIndex];
                            } while (okTestResults[okIndex] == null);
                           
                        }
                        else
                        {
                            string randomResult;
                            do
                            {
                                // 生成一个非OK的随机测试结果
                                randomResult = random.Next(minResult, maxResult + 1).ToString();
                            }
                            while (okTestResults.Contains(randomResult)); 

                            materials[row, col]._MaterialInfo._TestResult = randomResult;
                        }
                    }
                }
            }
        }


        /// <summary>
        /// 动态设置吸嘴取放料点高度
        /// </summary>
        /// <param name="IsLoadNozzle">true 上料吸嘴 false 下料吸嘴</param>
        /// <param name="UpPtName">初始高度点位 </param>
        /// <param name="DownPtName">取放料高度基准点</param>
        /// <param name="TargetPtName">目标点</param>
        public void SetNozzleWorkPt(bool IsLoadNozzle, string UpPtName, string DownPtName, string TargetPtName, double TakeStackThem = 0)
        {
            short nozzleStationId_F = -1;//前排吸嘴工站ID
            short nozzleStationId_B = -1;//前排吸嘴工站ID
            bool[,] takeInfo;
            if (IsLoadNozzle == true) // 上料区吸嘴
            {
                nozzleStationId_F = m_motion.GetStationIDByName("上料前排吸嘴工站");
                nozzleStationId_B = m_motion.GetStationIDByName("上料后排吸嘴工站");
                takeInfo = (bool[,])TrayManager.GetInstance().m_LoadNozzle._TakePutMaterialsInfo._OperationNozzleMark.Clone();
            }
            else 
            {
                nozzleStationId_F = m_motion.GetStationIDByName("下料前排吸嘴工站");
                nozzleStationId_B = m_motion.GetStationIDByName("下料后排吸嘴工站");
                takeInfo = (bool[,])TrayManager.GetInstance().m_ULoadNozzle._TakePutMaterialsInfo._OperationNozzleMark.Clone();
            }
            for (ushort row = 0; row < takeInfo.GetLength(0); row++) 
            {
                short stationId = row == 0 ? nozzleStationId_F : nozzleStationId_B;
                NPoint initPt = new NPoint();
                NPoint standPt = new NPoint();
                NPoint targetPt = new NPoint();

                initPt.name = UpPtName;
                m_motion.GetPoint(stationId, ref initPt);
                standPt.name = DownPtName;
                m_motion.GetPoint(stationId, ref standPt);
                targetPt.name = TargetPtName;
                m_motion.GetPoint(stationId, ref targetPt);

                for (int col = 0; col < takeInfo.GetLength(1); col++)
                {
                    if (takeInfo[row, col] == true)
                    {
                        targetPt.pos[col] = standPt.pos[col] + TakeStackThem; // 给下降高度
                    }
                    else
                    {
                        targetPt.pos[col] = initPt.pos[col];  //给安全高度
                    }
                }
                m_motion.SetPoint(stationId, targetPt);
                Thread.Sleep(50);
            }
            
        }




    }
}
