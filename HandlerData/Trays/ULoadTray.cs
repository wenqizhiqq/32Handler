using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using HandlerLog;

using NMotionCtrl;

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
            nozzleArray.ResetAll();
            _CurTakePutMaterialType = TakeMaterialsType.Optimal;
            return PutMaterials_Optimal(nozzleArray);

            //_CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TakeType;
            //return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }

        protected override void InitPointParam()
        {
            try
            {
                TrayTypeInfo trayInfo = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._Auto1Tray._TrayTypeInfo;
                SetTrayPoint("Auto1", trayInfo);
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
                SetTrayPoint("Auto2", trayInfo);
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
                SetTrayPoint("Auto3", trayInfo);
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
                SetTrayPoint("Fix1", trayInfo);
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
                SetTrayPoint("Fix2", trayInfo);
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
                SetTrayPoint("Fix3", trayInfo);
            }
            catch (System.Exception ex)
            {
                HLog.Instance.WriteLog_MaterialInfoError($"初始化{_TrayName} 点位参数失败", ex);
            }
        }
    }
}
