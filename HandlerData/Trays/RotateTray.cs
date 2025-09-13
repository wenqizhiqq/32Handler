using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;

namespace HandlerData.Trays
{
    /// <summary>
    /// 旋转模组
    /// </summary>
    public class RotateTray : AbstractTray
    {
        public RotateTray()
        {
            _TrayNozzleColOffset = 1;
        }

        public override bool PutMaterial(NozzleArray nozzleArray)
        {
            return AutoSwitchPutMaterials(TakeMaterialsType.Optimal, nozzleArray);
        }

        public override bool TakeMaterial(NozzleArray nozzleArray)
        {
            return AutoSwitchTakeMaterials(TakeMaterialsType.Optimal, nozzleArray);
        }

        protected override void InitPointParam()
        {
        }
    }
}
