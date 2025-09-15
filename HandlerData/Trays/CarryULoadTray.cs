using HandlerData.FileOperation;
using HandlerData.Materials;
using HandlerData.Nozzles;
using HandlerData.UIData;
using NMotionCtrl;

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
            double startRowOffset = m_reg.GetDValue("小车起始行距离");//71.425
            double startColOffset = m_reg.GetDValue("小车起始列距离");//60
            _ColOffset = _Col == 1 ? 40: HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._CarInfo._XOffset;
            _RowOffset = _Row == 1 ? 40: HandlerInfo.Instance._VarietySettingInfo._trayDefinitionInfo._CarInfo._YOffset;

            //计算变行列间隔值
            _TrayNozzleColOffset = _Row == 1 ? (short)1 : (short)((16 / _RowOffset) + 1);
            _TrayNozzleRowOffset = _Col == 1 ? (short)1 : (short)((28 / _ColOffset) + 1);

            short stationID_下料XY工站 = _Motion.GetStationIDByName("下料XY工站");
            short stationID_下料变距XY工站 = _Motion.GetStationIDByName("下料变距XY工站");
            NPoint nPoint1 = new NPoint();
            nPoint1.name = _IsFront == true ? "前下料小车矫正块示教点位" : "后下料小车矫正块示教点位";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint1);
            //计算第一个吸嘴对孔的位置
            nPoint1.pos[0] += _ColOffset * _TrayNozzleColOffset;
            nPoint1.pos[1] -= _RowOffset * _TrayNozzleRowOffset;
            //计算第一个吸嘴对应料盘顶点的位置
            double Xoffset = m_reg.GetDValue("小车校准块X距离");//80
            double Yoffset = m_reg.GetDValue("小车校准块Y距离");//95
            nPoint1.pos[0] -= Xoffset;
            nPoint1.pos[1] += Yoffset;

            //基准点
            NPoint nPoint2 = new NPoint();
            nPoint2.name = _IsFront == true ? "前下料小车基准点" : "后下料小车基准点";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint2);
            nPoint2.pos[0] = nPoint1.pos[0];
            nPoint2.pos[1] = nPoint1.pos[1];
            _Motion.SetPoint(stationID_下料XY工站, nPoint2);

            //左上点
            NPoint nPoint3 = new NPoint();
            nPoint3.name = _IsFront == true ? "前下料小车左上点" : "后下料小车左上点";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint3);
            nPoint3.pos[0] = nPoint1.pos[0] + startRowOffset;
            nPoint3.pos[1] = nPoint1.pos[1] - startColOffset;
            _Motion.SetPoint(stationID_下料XY工站, nPoint3);

            //右上点
            NPoint nPoint4 = new NPoint();
            nPoint4.name = _IsFront == true ? "前下料小车右上点" : "后下料小车右上点";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint4);
            nPoint4.pos[0] = nPoint3.pos[0] + _ColOffset * (_Col - 1);
            nPoint4.pos[1] = nPoint3.pos[1];
            _Motion.SetPoint(stationID_下料XY工站, nPoint4);

            //左下点
            NPoint nPoint5 = new NPoint();
            nPoint5.name = _IsFront == true ? "前下料小车左下点" : "后下料小车左下点";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint5);
            nPoint5.pos[0] = nPoint3.pos[0];
            nPoint5.pos[1] = nPoint3.pos[1] - _RowOffset * (_Row - 1);
            _Motion.SetPoint(stationID_下料XY工站, nPoint5);

            //右下点
            NPoint nPoint6 = new NPoint();
            nPoint6.name = _IsFront == true ? "前下料小车右下点" : "后下料小车右下点";
            _Motion.GetPoint(stationID_下料XY工站, ref nPoint6);
            nPoint6.pos[0] = nPoint4.pos[0];
            nPoint6.pos[1] = nPoint5.pos[1];
            _Motion.SetPoint(stationID_下料XY工站, nPoint6);

            //计算变距点
            NPoint nPoint7 = new NPoint();
            nPoint7.name = "下料小车校准快示教点";
            _Motion.GetPoint(stationID_下料变距XY工站, ref nPoint7);  

            NPoint nPoint8 = new NPoint();
            nPoint8.name = "下料小车变距点";
            _Motion.GetPoint(stationID_下料变距XY工站, ref nPoint8);
            double a = m_reg.GetDValue("小车变距校准块列间距");
            double b = m_reg.GetDValue("小车变距校准块行间距");
            nPoint8.pos[0] = m_reg.GetDValue("小车变距校准块列间距") - _ColOffset * _TrayNozzleColOffset + nPoint7.pos[0]; 
            nPoint8.pos[1] = m_reg.GetDValue("小车变距校准块行间距") - _RowOffset * _TrayNozzleRowOffset + nPoint7.pos[1]; 
            _Motion.SetPoint(stationID_下料变距XY工站, nPoint8);
        }
    }
}
