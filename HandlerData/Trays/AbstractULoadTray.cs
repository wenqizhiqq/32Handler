using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerData.UPHData;
using HandlerLog;
using NMotionCtrl;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HandlerData.Trays
{
    /// <summary>
    /// 所有下料料盘的基类
    /// </summary>
    public abstract class AbstractULoadTray : AbstractTray
    {
        public string _MaterialTestStatus { get;  set; } = ""; //分bin用
        public short _StationID_下料XY工站 { get; private set; }
        public short _StationID_下料变距XY工站 { get; private set; }

        public AbstractULoadTray()
        {
            _StationID_下料XY工站 = _Motion.GetStationIDByName("下料XY工站");
            _StationID_下料变距XY工站 = _Motion.GetStationIDByName("下料变距XY工站");
        }

        /// <summary>
        /// 取放料时，设置物料携带信息
        /// </summary>
        /// <param name="material"></param>
        /// <param name="isTake"></param>
        protected  override void SetMaterialCarryInfo(Material material, bool isTake)
        {
            if (material == null) { return; }
            material._MaterialInfo._UloadTrayName = _TrayName;
            HandlerDB.HDBHelper.Instance.InsertOrUpdateMaterialCarryInfo(material._MaterialInfo);
            if (isTake == false)//放料
            {
                material._MaterialInfo._ULoadTime = System.DateTime.Now;
                if (0 == BinSettingInfo.CheckIsNGProduct(HandlerInfo.Instance._VarietySettingInfo._BinSettingInfo._OnLineInfo, material._MaterialInfo._TestResult))
                {
                    YieldData.Instance.AddOkProduct();
                }
                else
                {
                    YieldData.Instance.AddNgProduct();
                }
                YieldData.Instance.SetIndexTime(material._MaterialInfo._LoadTime, System.DateTime.Now);
            }
        }

        /// <summary>
        /// 放料抽象函数
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public abstract override bool PutMaterial(NozzleArray nozzleArray);

        /// <summary>
        /// 下料料盘应该没有取料的功能，如果后续有，这里设置为抽象函数，具体子类里面实现各自取料方式
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            return false;
        }

        /// <summary>
        /// 单放
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected override bool PutMaterials_One(NozzleArray nozzleArray)
        {
            short NozzleRow, NozzleCol, trayRow, trayCol;
            var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle_ByTestResult(_MaterialTestStatus);//第一个空吸嘴
            var MaterialPos = FindFirstEmptyPos();
            if (nozzlePos.HasValue && MaterialPos.HasValue)
            {
                (NozzleRow, NozzleCol) = nozzlePos.Value;
                (trayRow, trayCol) = MaterialPos.Value;
                nozzleArray._TakePutMaterialsInfo._Row = trayRow;
                nozzleArray._TakePutMaterialsInfo._Col = trayCol;
                nozzleArray._TakePutMaterialsInfo._OperationCount++;
                nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleRow, NozzleCol] = true;
                CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleRow, NozzleCol);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 按行放
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        protected override  bool PutMaterials_Row(NozzleArray nozzleArray)
        {
            short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
            var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle_ByTestResult(_MaterialTestStatus);//第一个空吸嘴
            var MaterialPos = FindFirstEmptyPos();
            if (nozzlePos.HasValue && MaterialPos.HasValue)
            {
                (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                (trayStartRow, TrayStartCol) = MaterialPos.Value;
                nozzleArray._TakePutMaterialsInfo._Row = trayStartRow;
                nozzleArray._TakePutMaterialsInfo._Col = TrayStartCol;
                for (short trayCol = TrayStartCol, nozzleCol = NozzleStartCol; trayCol < _Col && nozzleCol < nozzleArray._Col; nozzleCol++, trayCol++)
                {
                    if ((nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._IsDisabled == false) &&
                        (nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Material != null) &&
                        (_Materials[trayStartRow, trayCol] == null)
                       )
                    {
                        if (IsContainsTestResult(nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Material._MaterialInfo._TestResult))
                        {
                            nozzleArray._TakePutMaterialsInfo._OperationCount++;
                            nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = true;
                            continue;
                        }
                        nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] = false;
                    }
                }
                CalculateRowColumnOffset(nozzleArray._IsLoad, NozzleStartRow, NozzleStartCol);
                return true;

            }
            return false;
        }

        protected override bool SetTrayMaterialStatus_Put_One(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleRow, NozzleCol, trayRow, trayCol;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle_ByTestResult(_MaterialTestStatus);
                if (nozzlePos.HasValue)
                {
                    (NozzleRow, NozzleCol) = nozzlePos.Value;
                    trayRow = nozzleArray._TakePutMaterialsInfo._Row;
                    trayCol = nozzleArray._TakePutMaterialsInfo._Col;
                    Material material = nozzleArray.PlaceMaterial(NozzleRow, NozzleCol);
                    SetMaterialCarryInfo(material, false);
                    SetTrayMaterialStatus(trayRow, trayCol, material);
                    HLog.Instance.WriteLog_MaterialInfo($"{_TrayName}  物料 {_Materials[trayRow, trayCol]._MaterialInfo._InLoadTrayId} Sn:{_Materials[trayRow, trayCol]._MaterialInfo._Sn} 被吸嘴 {nozzleArray._Nozzles[NozzleRow, NozzleCol]._Name} 放在 第{trayRow} 行 第{trayCol}列 ");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Put_One 出现异常", ex);
                return false;
            }

        }

        protected override bool SetTrayMaterialStatus_Put_Row(NozzleArray nozzleArray)
        {
            try
            {
                short NozzleStartRow, NozzleStartCol, trayStartRow, TrayStartCol;
                trayStartRow = nozzleArray._TakePutMaterialsInfo._Row;
                TrayStartCol = nozzleArray._TakePutMaterialsInfo._Col;
                var nozzlePos = nozzleArray.FindFirstHaveMaterialNozzle_ByTestResult(_MaterialTestStatus);
                if (nozzlePos.HasValue)
                {
                    (NozzleStartRow, NozzleStartCol) = nozzlePos.Value;
                    for (short nozzleCol = NozzleStartCol; nozzleCol < nozzleArray._Col && TrayStartCol < _Col; nozzleCol++, TrayStartCol++)
                    {
                        if (nozzleArray._TakePutMaterialsInfo._OperationNozzleMark[NozzleStartRow, nozzleCol] == true)
                        {
                            Material material = nozzleArray.PlaceMaterial(NozzleStartRow, nozzleCol);
                            SetMaterialCarryInfo(material, false);
                            SetTrayMaterialStatus(trayStartRow, TrayStartCol, material);
                            HLog.Instance.WriteLog_MaterialInfo($"{_TrayName}   物料 {_Materials[trayStartRow, TrayStartCol]._MaterialInfo._InLoadTrayId} Sn:{_Materials[trayStartRow, TrayStartCol]._MaterialInfo._Sn} 被吸嘴 {nozzleArray._Nozzles[NozzleStartRow, nozzleCol]._Name} 放在 第{trayStartRow} 行 第{TrayStartCol}列 ");
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("取放料算法出错,请联系开发人员");
                HLog.Instance.WriteLog_MaterialInfoError("tray  SetTrayMaterialStatus_Put_Row 设置料盘状态出错,请联系开发人员", ex);
                return false;
            }

        }

        /// <summary>
        /// 根据测试结果，计算最大放料
        /// </summary>
        /// <param name="trayStartRow"></param>
        /// <param name="trayStartCol"></param>
        /// <param name="nozzleArray"></param>
        /// <param name="NozzleTakeStatus"></param>
        /// <returns></returns>
        protected override short FindMaxMaterialsPut(short trayStartRow, short trayStartCol, NozzleArray nozzleArray, ref bool[,] NozzleTakeStatus)
        {
            short count = 0;
            try
            {
                for (int trayRow = trayStartRow, nozzleRow = 0; nozzleRow < nozzleArray._Row && trayRow < _Row; trayRow += _TrayNozzleRowOffset, nozzleRow++)
                {
                    if (trayRow >= _Row) return count;
                    for (int trayCol = trayStartCol, nozzleCol = 0; nozzleCol < nozzleArray._Col && trayCol < _Col; trayCol += _TrayNozzleColOffset, nozzleCol++)
                    {
                        if (trayCol >= _Col) break;
                        if ((nozzleArray._Nozzles[nozzleRow, nozzleCol]._IsDisabled == true) || (nozzleArray._Nozzles[nozzleRow, nozzleCol]._Material == null)) //禁用 有产品 跳过
                        {
                            continue;
                        }
                        if ((_Materials[trayRow, trayCol] == null )&&
                            (_TrayDisabledStatus[trayRow, trayCol] == false) &&
                            (IsContainsTestResult(nozzleArray._Nozzles[nozzleRow, nozzleCol]._Material._MaterialInfo._TestResult))
                            )  //寻找无料穴位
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

        /// <summary>
        /// 当前料盘是否包含这个测试结果
        /// </summary>
        /// <param name="testResult">测试结果</param>
        /// <returns></returns>
        public bool IsContainsTestResult(string testResult)
        {
            string[] strings = _MaterialTestStatus.Split(',');
            foreach (var item in strings)
            {
                if (item.Equals(testResult))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 初始化料盘点位
        /// </summary>
        /// <param name="TrayName"></param>
        /// <param name="trayInfo"></param>
        protected void SetTrayPoint(string TrayName, TrayTypeInfo trayInfo)
        {
            double startRowOffset = trayInfo._XYStartPos[0];
            double startColOffset = trayInfo._XYStartPos[1];
            _ColOffset = trayInfo._XYOffset[0];
            _RowOffset = trayInfo._XYOffset[1];

            //计算变行列间隔值
            _TrayNozzleColOffset = (short)((16 / _RowOffset) + 1);
            _TrayNozzleRowOffset = (short)((27 / _ColOffset) + 1);

            NPoint nPoint1 = new NPoint();
            nPoint1.name = $"{TrayName}矫正块示教点位";
            _Motion.GetPoint(_StationID_下料XY工站, ref nPoint1);
            //计算第一个吸嘴对孔的位置
            nPoint1.pos[0] += _ColOffset * _TrayNozzleColOffset;
            nPoint1.pos[1] -= _RowOffset * _TrayNozzleRowOffset;
            //计算第一个吸嘴对应料盘顶点的位置
            double Xoffset = m_reg.GetDValue("料盘校准块X距离");
            double Yoffset = m_reg.GetDValue("料盘校准块Y距离");
            nPoint1.pos[0] -= Xoffset;
            nPoint1.pos[1] += Yoffset;

            //左上点
            NPoint nPoint3 = new NPoint();
            nPoint3.name = $"{TrayName}左上点";
            _Motion.GetPoint(_StationID_下料XY工站, ref nPoint3);
            nPoint3.pos[0] = nPoint1.pos[0] + startRowOffset;
            nPoint3.pos[1] = nPoint1.pos[1] - startColOffset;
            _Motion.SetPoint(_StationID_下料XY工站, nPoint3);

            //右上点
            NPoint nPoint4 = new NPoint();
            nPoint4.name = $"{TrayName}右上点";
            _Motion.GetPoint(_StationID_下料XY工站, ref nPoint4);
            nPoint4.pos[0] = nPoint3.pos[0] + _ColOffset * (_Col - 1);
            nPoint4.pos[1] = nPoint3.pos[1];
            _Motion.SetPoint(_StationID_下料XY工站, nPoint4);

            //左下点
            NPoint nPoint5 = new NPoint();
            nPoint5.name = $"{TrayName}左下点";
            _Motion.GetPoint(_StationID_下料XY工站, ref nPoint5);
            nPoint5.pos[0] = nPoint3.pos[0];
            nPoint5.pos[1] = nPoint3.pos[1] - _RowOffset * (_Row - 1);
            _Motion.SetPoint(_StationID_下料XY工站, nPoint5);

            //右下点
            NPoint nPoint6 = new NPoint();
            nPoint6.name = $"{TrayName}右下点";
            _Motion.GetPoint(_StationID_下料XY工站, ref nPoint6);
            nPoint6.pos[0] = nPoint4.pos[0];
            nPoint6.pos[1] = nPoint5.pos[1];
            _Motion.SetPoint(_StationID_下料XY工站, nPoint6);


            //////////////////////////////////////////////////////////////////////////
            NPoint nPoint7 = new NPoint();
            nPoint7.name = $"{TrayName}校准块示教点";
            _Motion.GetPoint(_StationID_下料变距XY工站, ref nPoint7);

            NPoint nPoint8 = new NPoint();
            nPoint8.name = $"{TrayName}变距点";
            _Motion.GetPoint(_StationID_下料变距XY工站, ref nPoint8);
            nPoint8.pos[0] = m_reg.GetDValue("料盘变距校准块列间距") - _ColOffset * _TrayNozzleColOffset + nPoint7.pos[0];
            nPoint8.pos[1] = m_reg.GetDValue("料盘变距校准块行间距") - _RowOffset * _TrayNozzleRowOffset + nPoint7.pos[1];
            _Motion.SetPoint(_StationID_下料变距XY工站, nPoint8);
        }
    }
}
