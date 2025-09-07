using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;

namespace HandlerData.Trays
{
    /// <summary>
    /// 前后下料小车类
    /// </summary>
    public class CarryULoadTray : AbstractTray
    {
        /// <summary>
        /// 前下料小车为 true 后下料小车为false
        /// </summary>
        private readonly bool _IsFront;
        /// <summary>
        /// 标识小车当前状态
        /// </summary>
        public CarryCarStatus _TrayStatus { get; set; }

        public CarryULoadTray(bool isFront)
        {
            _IsFront = isFront;
            _TrayStatus = CarryCarStatus.None;
        }
        protected override void SetMaterialCarryInfo(Material material, bool isTake)
        {
            if (isTake == false)//放料
            {
                material._MaterialInfo._ULoadTime = System.DateTime.Now;
            }
            return;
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
