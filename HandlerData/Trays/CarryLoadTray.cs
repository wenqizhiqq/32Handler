using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerDB;
using System;
using System.Collections.Generic;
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
           return AutoSwitchPutMaterials(TakeMaterialsType.Optimal, nozzleArray);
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

