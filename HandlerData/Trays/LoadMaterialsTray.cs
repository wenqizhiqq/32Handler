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
        /// <summary>
        /// 取料
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._TraySetting[0]._TakeType;
            return AutoSwitchTakeMaterials(_CurTakePutMaterialType, nozzleArray);
        }
        /// <summary>
        /// 放料接口
        /// </summary>
        /// <param name="nozzleArray"></param>
        /// <returns></returns>
        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            _CurTakePutMaterialType = HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._TraySetting[0]._TakeType;
            return AutoSwitchPutMaterials(_CurTakePutMaterialType, nozzleArray);
        }
      
    }
}
