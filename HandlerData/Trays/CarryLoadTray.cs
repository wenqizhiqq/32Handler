using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerDB;
using HandlerLog;
using NMotionCtrl;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HandlerData.Trays
{
    /// <summary>
    /// 
    /// </summary>
    public enum CarryCarStatus
    {
        None = 0,
        /// <summary>
        /// 不能操作物料
        /// </summary>
        CannotOperate,
        /// <summary>
        /// 可以上料
        /// </summary>
        ReadyLoad,
        /// <summary>
        /// 可以下料
        /// </summary>
        ReadyULoad,
    }
    /// <summary>
    /// 上料小车类
    /// </summary>
    public class CarryLoadTray : AbstractTray
    {
        /// <summary>
        /// 前上料小车为 true 后上料小车为false
        /// </summary>
        private readonly bool _IsFront;
        /// <summary>
        /// 标识小车当前状态
        /// </summary>
        public CarryCarStatus _TrayStatus { get; set; }
        /// <summary>
        /// 物料加热到什么时间
        /// </summary>
        public DateTime _MaterialHeatingTime { get; set; }
        public CarryLoadTray(bool isFront)
        {
            _IsFront = isFront;
            _TrayStatus = CarryCarStatus.None;
        }
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
           return AutoSwitchPutMaterials(TakeMaterialsType.Row, nozzleArray);
        }

        protected override bool AutoSwitchPutMaterials(TakeMaterialsType type, NozzleArray nozzleArray)
        {
            TakeMaterialsType initialType = type;
            _CurTakePutMaterialType = type;
            if (TryPutMaterial(type, nozzleArray))
            {
                return true;
            }
            HLog.Instance.WriteLog_MaterialInfo("原有放料方法失败，自动切换取料方法");
            List<TakeMaterialsType> alternativeTypes = Enum.GetValues(typeof(TakeMaterialsType)).Cast<TakeMaterialsType>().ToList();
            foreach (var item in alternativeTypes)
            {
                if (item == initialType || item == TakeMaterialsType.Optimal) continue;
                if (TryPutMaterial(item, nozzleArray))
                {
                    _CurTakePutMaterialType = item;
                    return true;
                }
            }
            return false;
        }

        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            return AutoSwitchTakeMaterials(TakeMaterialsType.Optimal, nozzleArray);
        }
        public void OnSiteDataChanged()
        {
            InitTrayDisabledStatus();
        }
        /// <summary>
        /// 初始化穴位禁用
        /// </summary>
        protected override void InitTrayDisabledStatus()
        {
            string[] sites;
            if (_IsFront)
            {
                sites = HandlerInfo.Instance._VarietySettingInfo._TestMode._FrontSiteData;
            }
            else
            {
                sites = HandlerInfo.Instance._VarietySettingInfo._TestMode._BackSiteData;
            }
            short num = 0;
            for (int row = 0; row < _Row; row++)
            {
                for (int col = 0; col < _Col; col++)
                {
                    _TrayDisabledStatus[row, col] = num < sites.Length && sites[num] == "---";
                    num++;
                }
            }
        }
        /// <summary>
        /// 检查视觉飞拍结果是否异常 异常返回 false
        /// </summary>
        /// <param name="CCDStr"></param>
        /// <param name="NgPos"></param>
        /// <returns></returns>
        public bool Check2DCCDResult(string CCDStr, ref List<string> NgPos)
        {
            try
            {
                string[] CCDStrList = CCDStr.Split(',');
                int num = _Row * _Col; //视觉给的结果是倒序，我们要按照我们的顺序来
                if (CCDStrList.Length != num)
                {
                    for (short row = 0; row < _Row; row++)
                    {
                        for (short col = 0; col < _Col; col++)
                        {
                            if (num < CCDStrList.Length && num >= 0 && _Materials != null)   //
                            {
                                //具体看视觉怎么定义，这里不正常记录位置
                                if (_Materials[row, col] != null && CCDStrList[num].Length < 2)//有料且小于2 (sn位数不小于2 此处为异常)
                                {
                                    short pos = RowColToNum(row, col);
                                    if (pos != -1)
                                    {
                                        NgPos.Add(pos.ToString());
                                    }
                                }
                            }
                            num--;
                        }
                    }
                    return NgPos.Count == 0;
                }
                else
                {
                    MessageBox.Show("视觉给的结果个数异常");
                    HandlerLog.HLog.Instance.WriteLog_MaterialInfoError("Check2DCCDResult 视觉给的结果个数异常");
                    return false;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show("前上料小车解析 视觉2D飞拍数据异常 " + ex.Message);
                HandlerLog.HLog.Instance.WriteLog_MaterialInfoError("Check2DCCDResult 前上料小车解析 视觉2D飞拍数据异常", ex);
                return false;
            }
        }
        protected override void InitPointParam()
        {
            double startRowOffset = m_reg.GetDValue("小车起始行距离");
            double startColOffset = m_reg.GetDValue("小车起始列距离");

            m_reg.SetDValue("检测模组行数-走料盘点", _Row == 1 ? 2 : _Row);//1行平台创建料盘点失败
            m_reg.SetDValue("检测模组列数-走料盘点", _Col == 1 ? 2 : _Col);

            _ColOffset = _Col == 1 ? 40 : HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._CarInfo._XOffset;
            _RowOffset = _Row == 1 ? 40 : HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._CarInfo._YOffset;

            //计算变行列间隔值
            _TrayNozzleColOffset = _Row == 1 ? (short)1 : (short)((16 / _RowOffset) + 1);
            _TrayNozzleRowOffset = _Col == 1 ? (short)1 : (short)((28 / _ColOffset) + 1);

            short stationID_上料XY工站 = _Motion.GetStationIDByName("上料XY工站");
            short stationID_上料变距XY工站 = _Motion.GetStationIDByName("上料变距XY工站");
            NPoint nPoint1 = new NPoint();
            nPoint1.name = _IsFront == true ? "前上料小车矫正块示教点位" : "后上料小车矫正块示教点位";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint1);
            //计算第一个吸嘴对孔的位置
            nPoint1.pos[0] += _ColOffset * _TrayNozzleColOffset;
            nPoint1.pos[1] -= _RowOffset * _TrayNozzleRowOffset;
            //计算第一个吸嘴对应料盘顶点的位置
            double Xoffset = m_reg.GetDValue("小车校准块X距离");
            double Yoffset = m_reg.GetDValue("小车校准块Y距离");
            nPoint1.pos[0] -= Xoffset;
            nPoint1.pos[1] += Yoffset;

            //左上点
            NPoint nPoint3 = new NPoint();
            nPoint3.name = _IsFront == true ? "前上料小车左上点" : "后上料小车左上点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint3);
            nPoint3.pos[0] = nPoint1.pos[0] + startRowOffset;
            nPoint3.pos[1] = nPoint1.pos[1] - startColOffset;
            _Motion.SetPoint(stationID_上料XY工站, nPoint3);

            //右上点
            NPoint nPoint4 = new NPoint();
            nPoint4.name = _IsFront == true ? "前上料小车右上点" : "后上料小车右上点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint4);
            nPoint4.pos[0] = nPoint3.pos[0] + _ColOffset * ((_Col - 1) == 0 ? 1 : (_Col - 1));
            nPoint4.pos[1] = nPoint3.pos[1];
            _Motion.SetPoint(stationID_上料XY工站, nPoint4);

            //左下点
            NPoint nPoint5 = new NPoint();
            nPoint5.name = _IsFront == true ? "前上料小车左下点" : "后上料小车左下点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint5);
            nPoint5.pos[0] = nPoint3.pos[0];
            nPoint5.pos[1] = nPoint3.pos[1] - _RowOffset * ((_Row - 1) == 0 ? 1 : (_Row - 1));
            _Motion.SetPoint(stationID_上料XY工站, nPoint5);

            //右下点
            NPoint nPoint6 = new NPoint();
            nPoint6.name = _IsFront == true ? "前上料小车右下点" : "后上料小车右下点";
            _Motion.GetPoint(stationID_上料XY工站, ref nPoint6);
            nPoint6.pos[0] = nPoint4.pos[0];
            nPoint6.pos[1] = nPoint5.pos[1];
            _Motion.SetPoint(stationID_上料XY工站, nPoint6);

            //计算变距点
            NPoint nPoint7 = new NPoint();
            nPoint7.name = "上料小车变距示教点";
            _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint7);

            NPoint nPoint8 = new NPoint();
            nPoint8.name = "上料小车变距点";
            _Motion.GetPoint(stationID_上料变距XY工站, ref nPoint8);

            double a = m_reg.GetDValue("小车变距校准块列间距");
            double b = m_reg.GetDValue("小车变距校准块行间距");


            nPoint8.pos[0] = m_reg.GetDValue("小车变距校准块列间距") - _ColOffset * _TrayNozzleColOffset + nPoint7.pos[0];
            nPoint8.pos[1] = m_reg.GetDValue("小车变距校准块行间距") - _RowOffset * _TrayNozzleRowOffset + nPoint7.pos[1];
            _Motion.SetPoint(stationID_上料变距XY工站, nPoint8);

        }
        public bool MaterialIsStuck()
        {
            
            TimeSpan timeDiff = DateTime.Now - MaterialCarryInfo._NozzleTakeTime;
            double totalSeconds = timeDiff.TotalSeconds;
            TempParamInf inf = HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._TempType == TempType.HighTemp ?
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._HighTemp :
                                                   HandlerInfo.Instance._VarietySettingInfo._TempParamInfo._LowTemp;
            if (totalSeconds > inf._StuckTime) //超过设置的卡料时间
            {
                DateTime dateTime = DateTime.Now + TimeSpan.FromSeconds(inf._StuckHeatingTime);
                _MaterialHeatingTime = dateTime > _MaterialHeatingTime ? dateTime : _MaterialHeatingTime; //设置小车最早启动时间 取最久的
                return true;
            }
            return false;
        }
    }
}

