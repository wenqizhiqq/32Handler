using EW.Hanlder.Common.Commons;
using EW.Hanlder.Common.Configs;
using HandlerData.UIData;
using System;
using System.IO;


namespace HandlerData.FileOperation
{
    public  class HandlerInfo
    {
        public  static HandlerInfo Instance { get { return _instance; } }
        private static readonly HandlerInfo _instance = new HandlerInfo();
        /// <summary>
        /// 配方路径
        /// </summary>
        //public  string _VarietySettingInfoPath { get; set; } = "D:\\HandlerData\\Variety\\";
        ///// <summary>
        ///// 配方名
        ///// </summary>
        //public  string _CurVarietySettingInfoName;
        /// <summary>
        /// 品种维护所有参数
        /// </summary>
        public  VarietySettingInfo _VarietySettingInfo { get; set; } 
        /// <summary>
        /// 单元设定参数
        /// </summary>
        public  UnitSetInfo _UnitSetInfo { get; set; }
        /// <summary>
        /// 维护配置参数
        /// </summary>
        public DiagnosisInfo _DiagnosisInfo { get; set; }
        /// <summary>
        /// 设定模式所有参数
        /// </summary>
        public ModeSettingInfo _ModeSettingInfo { get; set; }
        private HandlerInfo() {  }

        public  void LoadInit()
        {
            LoadVarietySettingInfo();
            LoadUnitSetInfo();
            LoadDiagnosisInfo();
            LoadModeSettingInfo();
        }

        /// <summary>
        /// 保存配方
        /// </summary>
        public  void SaveVarietySettingInfo()
        {
            string fileName = Path.ChangeExtension(VarietySettingInfo._CurVarietySettingInfoName, Path.GetExtension(ConfigsManager._FileType));
            string path = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);

           // string path = Path.Combine(  ConfigsManager._VarietySettingInfoPath, VarietySettingInfo._CurVarietySettingInfoName, ConfigsManager._FileType);
            Common.NJsonSerializer(path, _VarietySettingInfo);

            TipShowInfoHelper.ShowTipInfo();
        }

        /// <summary>
        /// 加载配方
        /// </summary>
        public  void LoadVarietySettingInfo()
        {
            string fileName = Path.ChangeExtension(VarietySettingInfo._CurVarietySettingInfoName, Path.GetExtension(ConfigsManager._FileType));
            string path = Path.Combine(ConfigsManager._VarietySettingInfoPath, fileName);

            //string path = Path.Combine( ConfigsManager._VarietySettingInfoPath, VarietySettingInfo._CurVarietySettingInfoName, ConfigsManager._FileType);
            _VarietySettingInfo = Common.NJsonUnserializer<VarietySettingInfo>(path);
            if (_VarietySettingInfo == null ) { _VarietySettingInfo = new VarietySettingInfo(); }
        }

        /// <summary>
        /// 保存单元设定 上下料臂参数
        /// </summary>
        public  void SaveUnitSetInfo()
        {
            Common.NJsonSerializer(UnitSetInfo._FilePath, _UnitSetInfo); 
            TipShowInfoHelper.ShowTipInfo();
        }

        /// <summary>
        /// 加载 单元设定 上下料臂参数
        /// </summary>
        public void LoadUnitSetInfo()
        {
            _UnitSetInfo = Common.NJsonUnserializer<UnitSetInfo>(UnitSetInfo._FilePath);
            if (_UnitSetInfo == null) { _UnitSetInfo = new UnitSetInfo();}
        }

        /// <summary>
        /// 诊断参数
        /// </summary>
        public void SaveDiagnosisInfo()
        {
            Common.NJsonSerializer(DiagnosisInfo._FilePath, _DiagnosisInfo);
        }

        /// <summary>
        /// 诊断参数
        /// </summary>
        public void LoadDiagnosisInfo()
        {
            _DiagnosisInfo = Common.NJsonUnserializer<DiagnosisInfo>(DiagnosisInfo._FilePath);
            if (_DiagnosisInfo == null) { _DiagnosisInfo = new DiagnosisInfo(); }
        }

        /// <summary>
        /// 诊断参数
        /// </summary>
        public void SaveModeSettingInfo()
        {
            Common.NJsonSerializer(ModeSettingInfo._FilePath, _ModeSettingInfo);
        }

        /// <summary>
        /// 诊断参数
        /// </summary>
        public void LoadModeSettingInfo()
        {
            _ModeSettingInfo = Common.NJsonUnserializer<ModeSettingInfo>(ModeSettingInfo._FilePath);
            if (_ModeSettingInfo == null) { _ModeSettingInfo = new ModeSettingInfo(); }
        }
    }
}
