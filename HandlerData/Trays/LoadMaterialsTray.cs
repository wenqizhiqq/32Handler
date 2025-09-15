using System.Windows.Forms;
using System;

using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerLog;
using NMotionCtrl;

namespace HandlerData.Trays
{
    public class LoadMaterialsTray : AbstractTray
    {
        public LoadMaterialsTray()
        {
        }
        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._LoadTray._TrayTypeInfo;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _ColOffset = trayInfo._XYOffset[0];
                _RowOffset = trayInfo._XYOffset[1];

                //计算变行列间隔值
                _TrayNozzleColOffset = (short)((16 / _RowOffset) + 1);
                _TrayNozzleRowOffset = (short)((28 / _ColOffset) + 1);


                short stationID_上料XY工站 = _Motion.GetStationIDByName("上料XY工站");
                short stationID_上料变距XY工站 = _Motion.GetStationIDByName("上料变距XY工站");
                NPoint nPoint1 = new NPoint();
                nPoint1.name = "上料料盘校准快示教点";
                _Motion.GetPoint(stationID_上料XY工站,ref nPoint1);
                //计算第一个吸嘴对孔的位置
                nPoint1.pos[0] += _ColOffset* _TrayNozzleColOffset;
                nPoint1.pos[1] -= _RowOffset* _TrayNozzleRowOffset;
                //计算第一个吸嘴对应料盘顶点的位置
                double Xoffset = m_reg.GetDValue("料盘校准块X距离");
                double Yoffset = m_reg.GetDValue("料盘校准块Y距离");
                nPoint1.pos[0] -= Xoffset;
                nPoint1.pos[1] += Yoffset;

                //左上点
                NPoint nPoint3 = new NPoint();
                nPoint3.name = "上料料盘矩阵左上点";
                _Motion.GetPoint(stationID_上料XY工站, ref nPoint3);
                nPoint3.pos[0] = nPoint1.pos[0] + startRowOffset;
                nPoint3.pos[1] = nPoint1.pos[1] - startColOffset;
                _Motion.SetPoint(stationID_上料XY工站, nPoint3);

                //右上点
                NPoint nPoint4 = new NPoint();
                nPoint4.name = "上料料盘矩阵右上点";
                _Motion.GetPoint(stationID_上料XY工站, ref nPoint4);
                nPoint4.pos[0] = nPoint3.pos[0]+ _ColOffset * (_Col - 1);
                nPoint4.pos[1] = nPoint3.pos[1];
                _Motion.SetPoint(stationID_上料XY工站, nPoint4);

                //左下点
                NPoint nPoint5 = new NPoint();
                nPoint5.name = "上料料盘矩阵左下点";
                _Motion.GetPoint(stationID_上料XY工站, ref nPoint5);
                nPoint5.pos[0] = nPoint3.pos[0];
                nPoint5.pos[1] = nPoint3.pos[1] - _RowOffset * (_Row - 1);
                _Motion.SetPoint(stationID_上料XY工站, nPoint5);

                //右下点
                NPoint nPoint6 = new NPoint();
                nPoint6.name = "上料料盘矩阵右下点";
                _Motion.GetPoint(stationID_上料XY工站, ref nPoint6);
                nPoint6.pos[0] = nPoint4.pos[0];
                nPoint6.pos[1] = nPoint5.pos[1];
                _Motion.SetPoint(stationID_上料XY工站, nPoint6);

                //计算变距点
                NPoint nPoint7 = new NPoint();
                nPoint7.name = "上料料盘校准快示教点";
                _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint7);

                NPoint nPoint8 = new NPoint();
                nPoint8.name = "上料料盘变距点";
                _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint8);
                nPoint8.pos[0] = m_reg.GetDValue("料盘变距校准块列间距") - _ColOffset * _TrayNozzleColOffset + nPoint7.pos[0];
                nPoint8.pos[1] = m_reg.GetDValue("料盘变距校准块行间距") - _RowOffset * _TrayNozzleRowOffset + nPoint7.pos[1];
                _Motion.SetPoint(stationID_上料变距XY工站, nPoint8);

               // SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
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

            ///因为上料盘存在吸嘴无法取全部料,弃用
            //_CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._TraySetting[0]._TakeType;
            //return AutoSwitchTakeMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        /// <summary>
        /// 放料接口
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            nozzleArray.ResetAll();
            _CurTakePutMaterialType = TakeMaterialsType.Optimal;
            return PutMaterials_Optimal(nozzleArray);

            ///因为上料盘存在吸嘴无法取全部料,弃用
            //_CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._TraySetting[0]._TakeType;
            //return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }


        protected override bool TakeMaterials_Optimal(NozzleArray nozzleArray)
        {
            try
            {
                short count = 0;
                bool[,] nozzleTakeStatus = (bool[,])nozzleArray._TakePutMaterialsInfo._OperationNozzleMark.Clone();
                for (short row = 0; row < _Row; row++)
                {
                    for (short col = 0; col < _Col - nozzleArray._Nozzles.GetLength(1) + 1; col++) 
                    {
                        short num;
                        num = FindMaxMaterialsTake(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count)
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
                    for (short col = 0; col < _Col - nozzleArray._Nozzles.GetLength(1) + 1; col++)
                    {
                        short num = FindMaxMaterialsPut(row, col, nozzleArray, ref nozzleTakeStatus);
                        if (num > count)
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

    }
}
