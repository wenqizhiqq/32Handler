using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerDB;
using HandlerLog;
using NMotionCtrl;

using System;
using System.Windows.Forms;

namespace HandlerData.Trays
{
   
    public class TempTray : AbstractTray
    {
        /// <summary>
        /// 温度盘1 true 2 false
        /// </summary>
        private bool _IsTempTray1 { get; set; }
        public TempTray(bool IsTempTray1)
        {
            _IsTempTray1 = IsTempTray1;
        }
        protected override void InitTrayDisabledStatus()
        {
           for (int row = 0; row < _Row; row++)
            {
                for(int col = 0; col < _Col; col++)
                {
                    if (col < 2)//温度盘存在干涉 禁用三列先
                    {
                        _TrayDisabledStatus[row, col] = true;
                    }
                    else 
                    {
                        _TrayDisabledStatus[row, col] = false;
                    }
                }
            }
        }
        /// <summary>
        /// 设置物料携带信息，
        /// </summary>
        /// <param name="material">物料</param>
        /// <param name="isTake">取料</param>
        protected override void SetMaterialCarryInfo(Material material, bool isTake)
        {
            if (material == null) { return; }
            if (isTake)
            {
                if (MaterialCarryInfo._NozzleTakeTime == DateTime.MinValue) //给最早的取料时间
                {
                    MaterialCarryInfo._NozzleTakeTime = DateTime.Now;
                }
                material._MaterialInfo._EndTime_Temp = DateTime.Now;
            }
            else
            {
                material._MaterialInfo._StartTime_Temp = DateTime.Now;
                material._MaterialInfo._TempTrayName = _TrayName;
            }
            HandlerDB.HDBHelper.Instance.InsertOrUpdateMaterialCarryInfo(material._MaterialInfo);
        }
        /// <summary>
        /// 放料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            nozzleArray.ResetAll();
            _CurTakePutMaterialType = TakeMaterialsType.Optimal;
            return PutMaterials_Optimal(nozzleArray); 

            //_CurTakePutMaterialType = (TakeMaterialsType)m_reg.GetDValue("温度盘取放料方式");
            //return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }



        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            nozzleArray.ResetAll();
            _CurTakePutMaterialType = TakeMaterialsType.Optimal;
            return TakeMaterials_Optimal(nozzleArray);

            //_CurTakePutMaterialType = (TakeMaterialsType)m_reg.GetDValue("温度盘取放料方式");
            //return AutoSwitchTakeMaterials(_CurTakePutMaterialType, nozzleArray);
        }

        /// <summary>
        /// 获取加热时间到的物料个数
        /// </summary>
        /// <returns></returns>
        public short GetTimeUpMaterialNum()
        {
            double heatingTime = GetMaterialHeatingTime();
            short count = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    if (_Materials[row,col] != null)
                    {
                        if (_Materials[row, col].GetMaterialHeatingTime() > heatingTime)
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// 加热盘最大取料算法
        /// </summary>
        /// <param name="trayStartRow"></param>
        /// <param name="trayStartCol"></param>
        /// <param name="nozzleArray"></param>
        /// <param name="NozzleTakeStatus"></param>
        /// <returns></returns>
        protected override short FindMaxMaterialsTake(short trayStartRow, short trayStartCol, NozzleArray nozzleArray, ref bool[,] NozzleTakeStatus)
        {
            double heatingTime = GetMaterialHeatingTime();
            short count = 0;
            try
            {
                for (int trayRow = trayStartRow, nozzleRow = 0; nozzleRow < nozzleArray._Row && trayRow < _Row; trayRow += _TrayNozzleRowOffset, nozzleRow++)
                {
                    if (trayRow >= _Row) return count;
                    for (int trayCol = trayStartCol, nozzleCol = 0; nozzleCol < nozzleArray._Col && trayCol < _Col; trayCol += _TrayNozzleColOffset, nozzleCol++)
                    {
                        if (trayCol >= _Col) break;
                        if ((nozzleArray._Nozzles[nozzleRow, nozzleCol]._IsDisabled == true) || (nozzleArray._Nozzles[nozzleRow, nozzleCol]._Material != null)) //禁用 有产品 跳过
                        {
                            continue;
                        }
                        if (_Materials[trayRow, trayCol] != null && _TrayDisabledStatus[trayRow, trayCol] == false && _Materials[trayRow, trayCol].GetMaterialHeatingTime() > heatingTime) 
                        {
                            count += 1;
                            NozzleTakeStatus[nozzleRow, nozzleCol] = true;
                        }
                        else
                        {
                            NozzleTakeStatus[nozzleRow, nozzleCol] = false;
                        }
                    }
                }
                return count;
            }
            catch (Exception)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                return count;
            }
        }

        protected override bool TakeMaterials_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                short count = 0;
                bool[,] nozzleTakeStatus = (bool[,])nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.Clone();//标记哪些吸嘴取物料

                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col; col++)
                    {
                        short num;
                        num = FindMaxMaterialsTake(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count && col != 0) //&& col != 0 为了不让第一列吸嘴去温度盘的第一列，干涩
                        {
                            count = num;
                            nozzleArray._TakePutMaterialsInfo._Row = row;
                            nozzleArray._TakePutMaterialsInfo._Col = col;
                            nozzleArray._TakePutMaterialsInfo._OperationCount = num;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])nozzleTakeStatus.Clone();
                        }
                    }
                }
                CheckTakeCount(nozzleArray);
                return count != 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  TakeMaterials_Optimal 异常", ex);
                return false;
            }
        }



        protected override bool PutMaterials_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                short count = 0;
                bool[,] nozzleTakeStatus = (bool[,])nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.Clone();
                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col; col++)
                    {
                        short num = FindMaxMaterialsPut(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count && col != 0)//&& col != 0 为了不让第一列吸嘴去温度盘的第一列，干涩
                        {
                            count = num;
                            nozzleArray._TakePutMaterialsInfo._Row = row;
                            nozzleArray._TakePutMaterialsInfo._Col = col;
                            nozzleArray._TakePutMaterialsInfo._OperationCount = num;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark = (bool[,])nozzleTakeStatus.Clone();
                        }
                    }
                }
                return count != 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  PutMaterials_Optimal 异常", ex);
                return false;
            }
        }


        protected override bool TakeMaterials_Row(NozzleArray nozzleArray)
        {
            double heatingTime = GetMaterialHeatingTime();
            short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
            var nozzlePos = nozzleArray.FindFirstEmptyNozzle();//第一个空吸嘴
            var MaterialPos = FindFirstMaterialPos();
            if (nozzlePos.HasValue && MaterialPos.HasValue)
            {
                (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                (trayStartRow, TrayStartCol) = MaterialPos.Value;
                nozzleArray._TakePutMaterialsInfo._Row = trayStartRow;
                nozzleArray._TakePutMaterialsInfo._Col = TrayStartCol;
                for (short trayCol = TrayStartCol, nozzleCol = NozzleStartCol; trayCol < _Col && nozzleCol < nozzleArray._Col; nozzleCol++, trayCol++)
                {
                    if ((nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._IsDisabled == false) && // 吸嘴启用
                        (nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Material == null) && // 吸嘴启用
                        (_Materials[trayStartRow, trayCol] != null) &&//料盘有料
                        _Materials[trayStartRow, trayCol].GetMaterialHeatingTime() >= heatingTime //达到加热时间
                        ) 
                    {
                       
                        nozzleArray._TakePutMaterialsInfo._OperationCount++;
                        nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = true;
                    }
                    else
                    {
                        nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = false;
                    }
                }
                CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleStartRow, NozzleStartCol);
                CheckTakeCount(nozzleArray);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 寻找第一个可取的物料
        /// </summary>
        /// <returns></returns>
        protected override (short row, short col)? FindFirstMaterialPos()
        {
            double heatingTime = GetMaterialHeatingTime();
            for (short row = 0; row < _Row; row++)
            {
                for (short col = 0; col < _Col; col++)
                {
                    if (_Materials[row, col] != null && _Materials[row, col].GetMaterialHeatingTime() >= heatingTime)
                    {
                        return (row, col);
                    }
                }
            }
            return null;
        }

        protected override void InitPointParam()
        {
            TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._HeatRefrigeraPanel;
            double startRowOffset = trayInfo._XYStartPos[0];
            double startColOffset = trayInfo._XYStartPos[1];
            _ColOffset = trayInfo._XYOffset[0];
            _RowOffset = trayInfo._XYOffset[1];

            //计算变行列间隔值
            _TrayNozzleColOffset =  (short)((16 / _RowOffset) + 1);
            _TrayNozzleRowOffset =  (short)((28 / _ColOffset) + 1);


            short stationID_上料XY工站 = _Motion.GetStationIDByName("上料XY工站");
            short stationID_上料变距XY工站 = _Motion.GetStationIDByName("上料变距XY工站");
            NPoint nPoint1 = new NPoint();
            nPoint1.name = _IsTempTray1 == true ? "温度盘1矫正块示教点位" : "温度盘2矫正块示教点位";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint1);
            //计算第一个吸嘴对孔的位置
            nPoint1.pos[0] += _ColOffset * _TrayNozzleColOffset;
            nPoint1.pos[1] -= _RowOffset * _TrayNozzleRowOffset;
            //计算第一个吸嘴对应料盘顶点的位置
            double Xoffset = m_reg.GetDValue("温度盘校准块X距离");
            double Yoffset = m_reg.GetDValue("温度盘校准块Y距离");
            nPoint1.pos[0] -= Xoffset;
            nPoint1.pos[1] += Yoffset;

            NPoint nPoint2 = new NPoint();
            nPoint2.name = _IsTempTray1 == true ? "温度盘1基准点" : "温度盘2基准点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint2);
            nPoint2.pos[0] = nPoint1.pos[0];
            nPoint2.pos[1] = nPoint1.pos[1];
            _Motion.SetPoint(stationID_上料XY工站, nPoint2);

            //左上点
            NPoint nPoint3 = new NPoint();
            nPoint3.name = _IsTempTray1 == true ? "温度盘1左上点" : "温度盘2左上点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint3);
            nPoint3.pos[0] = nPoint1.pos[0] + startRowOffset;
            nPoint3.pos[1] = nPoint1.pos[1] - startColOffset;
            _Motion.SetPoint(stationID_上料XY工站, nPoint3);

            //右上点
            NPoint nPoint4 = new NPoint();
            nPoint4.name = _IsTempTray1 == true ? "温度盘1右上点" : "温度盘2右上点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint4);
            nPoint4.pos[0] = nPoint3.pos[0] + _ColOffset * (_Col - 1);
            nPoint4.pos[1] = nPoint3.pos[1];
            _Motion.SetPoint(stationID_上料XY工站, nPoint4);

            //左下点
            NPoint nPoint5 = new NPoint();
            nPoint5.name = _IsTempTray1 == true ? "温度盘1左下点" : "温度盘2左下点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint5);
            nPoint5.pos[0] = nPoint3.pos[0];
            nPoint5.pos[1] = nPoint3.pos[1] - _RowOffset * (_Row - 1);
            _Motion.SetPoint(stationID_上料XY工站, nPoint5);

            //右下点
            NPoint nPoint6 = new NPoint();
            nPoint6.name = _IsTempTray1 == true ? "温度盘1右下点" : "温度盘2右下点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint6);
            nPoint6.pos[0] = nPoint4.pos[0];
            nPoint6.pos[1] = nPoint5.pos[1];
            _Motion.SetPoint(stationID_上料XY工站, nPoint6);

            //计算变距点
            NPoint nPoint7 = new NPoint();
            nPoint7.name = "温度盘校准块示教点";
            _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint7);

            NPoint nPoint8 = new NPoint();
            nPoint8.name = "温度盘变距点";
            _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint8);
            nPoint8.pos[0] = m_reg.GetDValue("温度盘变距校准块列间距") - _RowOffset * _TrayNozzleColOffset + nPoint7.pos[0];
            nPoint8.pos[1] = m_reg.GetDValue("温度盘变距校准块行间距") - _ColOffset * _TrayNozzleRowOffset + nPoint7.pos[1];
            _Motion.SetPoint(stationID_上料变距XY工站, nPoint8);
        }

        private double GetMaterialHeatingTime()
        {
            if (HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType == TempType.HighTemp)
            {
                return  HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._HighTemp._HeatingTime;
            }
            else if(HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType == TempType.RoomTemp)
            {
                return HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._LowTemp._HeatingTime;
            }
            return -1;
        }
    }
}
