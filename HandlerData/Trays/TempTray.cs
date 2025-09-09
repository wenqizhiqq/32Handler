using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerDB;
using System;
using System.Windows.Forms;

namespace HandlerData.Trays
{
   
    public class TempTray : AbstractTray
    {
        
        public TempTray()
        {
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
            _CurTakePutMaterialType = (TakeMaterialsType)m_reg.GetDValue("温度盘取放料方式");
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = (TakeMaterialsType)m_reg.GetDValue("温度盘取放料方式");
            return AutoSwitchTakeMaterials(_CurTakePutMaterialType, nozzleArray);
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
