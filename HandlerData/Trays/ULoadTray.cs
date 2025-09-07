using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerLog;

namespace HandlerData.Trays
{
    /// <summary>
    /// 下料Auto1类
    /// </summary>
    public class Auto1ULoadTray : AbstractULoadTray
    {
        public Auto1ULoadTray(){}
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }

        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
    /// <summary>
    /// 下料Auto2类
    /// </summary>
    public class Auto2ULoadTray : AbstractULoadTray
    {
        public Auto2ULoadTray(){}
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto2Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }

        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto2Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
    /// <summary>
    /// 下料Auto3类
    /// </summary>
    public class Auto3ULoadTray : AbstractULoadTray
    {
        public Auto3ULoadTray(){}
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto3Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto3Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
    /// <summary>
    /// 下料Fix1类
    /// </summary>
    public class Fix1ULoadTray : AbstractULoadTray
    {
        public Fix1ULoadTray(){ }
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix1Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix1Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
    /// <summary>
    /// 下料Fix2类
    /// </summary>
    public class Fix2ULoadTray : AbstractULoadTray
    {
        public Fix2ULoadTray(){ }
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix2Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix2Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
    /// <summary>
    /// 下料Fix3类
    /// </summary>
    public class Fix3ULoadTray : AbstractULoadTray
    {
        public Fix3ULoadTray(){}
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix3Tray._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Fix3Tray._TrayTypeInfo;
                short stationId = 0;
                double startRowOffset = trayInfo._XYStartPos[0];
                double startColOffset = trayInfo._XYStartPos[1];
                _RowOffset = trayInfo._XYOffset[0];
                _ColOffset = trayInfo._XYOffset[1];
                SetTryPoint(stationId, startRowOffset, startColOffset);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
}
