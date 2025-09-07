using NMotionCtrl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using NCard;
using System.Windows.Threading;
using NUser;
using NVarConfig;

namespace NsDemo
{
    /// <summary>
    /// motiondebug.xaml 的交互逻辑
    /// </summary>
    public partial class motiondebug : UserControl
    {
        private MotionDebugModel m_motionDebug = new MotionDebugModel();
        private MotionCtrl m_motionCtrl;
        private UserManager m_user = UserManager.GetInstance();
        private VarInteface m_var = VarInteface.GetInstance();
        //private StationTool m_stationTool;
        private int m_curTool;
        public short StationID { get { return m_motionDebug.StationID; } }
        public MotionDebugModel MotionDebug { get { return m_motionDebug; } }
        public motiondebug()
        {
            InitializeComponent();
            GridMain.DataContext = m_motionDebug;
            m_motionCtrl = MotionCtrl.GetInstance();
            lspeed_Click(null, null);
            short_Click(null, null);
        }

        private void comboxwarproc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboxstation.SelectedIndex < 0)
                return;
            short AxisCnt = m_motionCtrl.GetStationAxisCnt(StationID);
            m_motionDebug.VisableCtrAxisMoveByCnt(AxisCnt);
            //m_stationTool = new StationTool(StationID);
            InitToolCount();
            comboboxTool.SelectedIndex = 0;
        }

        private void comboboxTool_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {            
            if (comboboxTool.SelectedIndex < 0) return;
            m_curTool = (short)comboboxTool.SelectedIndex;
            SetTool(StationID);
        }
        public int SetTool(short stationid)
        {
            int res = 0;
            NPoint pt = new NPoint();

            if (m_curTool <= 0)
            {
                m_motionCtrl.SetTool(stationid, m_motionDebug.CurTool);
                return 0;
            }
            StationToolInfo sti = m_motionCtrl.GetToolInfo(stationid, m_curTool);
            if (null == sti)
            {
                return -1;
            }
            pt.pos[0] = sti.X;
            pt.pos[1] = sti.Y;
            pt.pos[2] = sti.Z;
            pt.pos[3] = sti.U;
            pt.pos[4] = sti.V;
            pt.pos[5] = sti.W;
            res = (int)m_motionCtrl.ModifTool(stationid, pt, m_motionDebug.CurTool);
            res += (int)m_motionCtrl.SetTool(stationid, m_motionDebug.CurTool);
            return res;
        }
        private int WorkToTool(int index, NPoint word, ref NPoint tool)
        {
            if (index <= 0)
            {
                return 0;
            }
            m_motionCtrl.WordToTool(StationID, (short)index, word, ref tool);
            return 0;
        }
        private void hspeed_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.SetSpeed(2);
        }

        private void mspeed_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.SetSpeed(1);
        }

        private void lspeed_Click(object sender, RoutedEventArgs e)
        {            
            m_motionDebug.SetSpeed(0);
        }

        private void aixsbutton_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            if (m_motionDebug.CurMoveType == 3)
            {
                m_motionCtrl.SetStatus(m_motionDebug.StationID, StSetType.Stop);
            }
        }

        private void aixsxl_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(0, false);
        }

        private void toolset_Click(object sender, RoutedEventArgs e)
        {
            InitToolCount();
            if (comboboxTool.Items.Count > 0 && m_curTool < comboboxTool.Items.Count)
            {
                m_curTool = m_curTool > 0 ? m_curTool : (short)0;
                comboboxTool.SelectedIndex = m_curTool;
            }
        }
        private void InitToolCount()
        {
            StationToolInfo toolinfo = m_motionCtrl.GetToolInfo(StationID, m_curTool);
            m_motionDebug.InitToolCount((short)m_motionCtrl.GetToolCount(StationID));
        }

        private void clearwarn_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionCtrl.SetStatus(m_motionDebug.StationID, StSetType.Stop);
            m_motionCtrl.SetStatus(m_motionDebug.StationID, StSetType.TReset);
        }

        private void axisxp_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.aixsx_MouseUp();
        }

        private void aixsxl_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.aixsx_MouseUp();
        }

        private void axisxp_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(0);
        }

        private void axisyp_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(1);
        }

        private void axisyl_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(1, false);
        }

        private void axiszp_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(2);
        }

        private void axiszl_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(2, false);
        }

        private void axisul_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(3);
        }

        private void axisup_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(3, false);
        }

        private void axisvl_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(4);
        }

        private void axisvp_Click(object sender, MouseButtonEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.MoveOffsetStep(4, false);
        }

        private void continue_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.SetMoveType(3);
        }

        private void long_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.SetMoveType(2);
        }

        private void middle_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            m_motionDebug.SetMoveType(1);
        }

        private void short_Click(object sender, RoutedEventArgs e)
        {            
            m_motionDebug.SetMoveType(0);
        }

        private void SHome_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cposx_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void cposy_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void cposz_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void cposu_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void cposv_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void axisHome_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckLimit(LimitName.工站操作.ToString())) return;
            if (IsAuto()) return;
            Button bt = sender as Button;
            string btname = bt.Name;
            string[] array = { "homex", "homey", "homez", "homeu", "homev", "Shome" };
            int homeindex = array.ToList().IndexOf(bt.Name);
            m_motionDebug.Home((short)homeindex);
        }

        public bool KeyProcess(RemoteKey k, bool KeyDown, double dval = 0)
        {
            if (k == RemoteKey.XP)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(0);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.XN)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(0, false);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.YP)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(1);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.YN)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(1, false);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.ZP)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(2);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.ZN)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(2, false);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.RP)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(4);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.RN)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(4, false);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            if (k == RemoteKey.F1)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(3);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.F2)
            {
                if (KeyDown)
                    MotionDebug.MoveOffsetStep(4, false);
                else
                    MotionDebug.aixsx_MouseUp();
            }
            else if (k == RemoteKey.STOP && KeyDown)
            {
                clearwarn_Click(null, null);
            }
            else if (k == RemoteKey.F3 && KeyDown)
            {
                if (m_motionDebug.CurMoveType == 0)
                {
                    middle_Click(null, null);
                    middle.IsChecked = true;
                }
                else if (m_motionDebug.CurMoveType == 1)
                {
                    long_Click(null, null);
                    longstep.IsChecked = true;
                }
                else if (m_motionDebug.CurMoveType == 2)
                {
                    continue_Click(null, null);
                    continuestep.IsChecked = true;
                }
                else if (m_motionDebug.CurMoveType == 3)
                {
                    short_Click(null, null);
                    shortstep.IsChecked = true;
                }
            }
            else
                return false;
            return true;
        }

        private bool IsAuto()
        {
            if (VarInteface.GetInstance().GetDValue("自动/手动") == 1.0)
            {
                MessageBox.Show("当前为自动模式，请切换到手动模式！", "提示", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return true;
            }
            return false;
        }

        bool CheckLimit(string strlimit)
        {
            if (string.IsNullOrEmpty(m_user.GetCurUser()))
            {
                MessageBox.Show("请先登录！", "提示", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }
            if (!m_user.GetCurUserRight(strlimit))
            {
                MessageBox.Show("无权限，请重新切换账户！", "提示", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }
            return true;
        }

    }

    ////工站调试类
    public class MotionDebugModel: INotifyPropertyChanged
    {
        private short stationid = 0;
        private int m_PreStatus = 0;
        private double []curpos = new double[6]{0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
        public double[] stepVal = new double[6]; //步进距离
        public Visibility[] Visibility = new Visibility[5];
        private int[] vel = { 2, 10, 20 };
        private MotionCtrl m_motionCtrl;
        private string stationstatus = "未初始化";
        private ObservableCollection<string> m_listStationName = new ObservableCollection<string>();
        private ObservableCollection<int> m_listTool = new ObservableCollection<int>();
        private short m_curTool = 0;
        string[] m_msg = new string[] { "就绪", "回原中", "运动中", "未回原", "触发正限位", "触发负限位",
            "主动停止", "暂停中", "伺服断电", "伺服报警", "出错", "未初始化", "运动未到位", "未连接" };
        public short StationID { set { stationid = value; } get { return stationid; } }

        private DispatcherTimer timer = new DispatcherTimer();
        public short SppedType { set; get; }

        public short CurMoveType { set; get; }
        public string Stationstatus { set { stationstatus = value; OnPropertyChanged("Stationstatus"); } get { return stationstatus; } }
        public string StationName { set; get; }
        public short CurTool { set { m_curTool = value; } get { return m_curTool; } }

        public ObservableCollection<string> StationNameList
        {
            get { return m_listStationName; }
        }
        public ObservableCollection<int> ToolList
        {
            get { return m_listTool; }
            set { m_listTool = value; OnPropertyChanged("ToolList"); }
        }
        public double PosX { set { curpos[0] = value; OnPropertyChanged("PosX"); } get { return curpos[0]; } }
        public double PosY { set { curpos[1] = value; OnPropertyChanged("PosY"); } get { return curpos[1]; } }
        public double PosZ { set { curpos[2] = value; OnPropertyChanged("PosZ"); } get { return curpos[2]; } }
        public double PosB { set { curpos[3] = value; OnPropertyChanged("PosB"); } get { return curpos[3]; } }
        public double PosC { set { curpos[4] = value; OnPropertyChanged("PosC"); } get { return curpos[4]; } }
        public double StepVal0 { set { stepVal[0] = value; OnPropertyChanged("StepVal0"); } get { return stepVal[0]; } }
        public double StepVal1 { set { stepVal[1] = value; OnPropertyChanged("StepVal1"); } get { return stepVal[1]; } }
        public double StepVal2 { set { stepVal[2] = value; OnPropertyChanged("StepVal2"); } get { return stepVal[2]; } }
        public double StepVal3 { set { stepVal[3] = value; OnPropertyChanged("StepVal3"); } get { return stepVal[3]; } }
        public double StepVal4 { set { stepVal[4] = value; OnPropertyChanged("StepVal4"); } get { return stepVal[4]; } }
        public double StepVal5 { set { stepVal[5] = value; OnPropertyChanged("StepVal5"); } get { return stepVal[5]; } }

        public Visibility VisibilityX { set { Visibility[0] = value; OnPropertyChanged("VisibilityX"); } get { return Visibility[0]; } }
        public Visibility VisibilityY { set { Visibility[1] = value; OnPropertyChanged("VisibilityY"); } get { return Visibility[1]; } }
        public Visibility VisibilityZ { set { Visibility[2] = value; OnPropertyChanged("VisibilityZ"); } get { return Visibility[2]; } }
        public Visibility VisibilityB { set { Visibility[3] = value; OnPropertyChanged("VisibilityB"); } get { return Visibility[3]; } }
        public Visibility VisibilityC { set { Visibility[4] = value; OnPropertyChanged("VisibilityC"); } get { return Visibility[4]; } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected internal virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        public MotionDebugModel()
        {
            m_motionCtrl = MotionCtrl.GetInstance();
            UpdateStationNameaList();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Monitor;
            timer.Start();
            //VisibilityX = System.Windows.Visibility.Collapsed;
        }
        public void SetSpeed(short type)
        {
            SppedType = type;
            m_motionCtrl.SetSpeed(StationID, 100, 100, 100, -1, SpeedType.Global);
            m_motionCtrl.SetSpeed(StationID, vel[SppedType], 95, 95);
        }
        public void SetMoveType(short type)
        {
            double[] step = { 0.1, 1, 10, 300 };
            CurMoveType = type;           
            StepVal0 = step[type];
            StepVal1 = step[type];
            StepVal2 = step[type];
            StepVal3 = step[type];
            StepVal4 = step[type];
        }
        public void MoveOffsetStep(short axisindex, bool Dir = true)
        {
            double step = Dir ? stepVal[axisindex] : -stepVal[axisindex];
            m_motionCtrl.AxisMotion(stationid, axisindex, step);
        }
        public void Home(short axisindex)
        {
            string msg = axisindex < 0? string.Format("确定工站【{0}】回原？", stationid):string.Format("确定工站【{0}】,轴【{1}】回原？", stationid, axisindex);
           
            if (MessageBoxResult.No == MessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Information))
            {
                return;
            }
            m_motionCtrl.Home(stationid, axisindex, false);
        }
        private void ShowStationStatus()
        {
            StationStatus pam = m_motionCtrl.GetStatus(stationid);
            if (null == pam) return;
            var iStatus = GetIStatus(pam.StStatus);

            if (m_PreStatus != iStatus)
            {
                Stationstatus = m_msg[iStatus];
                m_PreStatus = iStatus;
            }
        }
        private int GetIStatus(MotionStatus status)
        {
            int ists = 0;
            switch (status.HardwareStatus)
            {
                case HardwareStatus.IDLE:
                    break;
                case HardwareStatus.Moving:
                    ists = 2;
                    break;
                case HardwareStatus.AxisIsOff:
                    ists = 8;
                    break;
                case HardwareStatus.InP:
                    ists = 4;
                    break;
                case HardwareStatus.InN:
                    ists = 5;
                    break;
                case HardwareStatus.Alarm:
                    ists = 9;
                    break;
                default:
                    break;
            }
            switch (status.LogicStatus)
            {
                case LogicStatus.IDLE:
                    break;
                case LogicStatus.Homing:
                    if (ists <= 2) ists = 1;
                    break;
                case LogicStatus.ShouldHome:
                    if (ists < 2) ists = 3;
                    break;
                case LogicStatus.UserStop:
                    if (ists < 2) ists = 6;
                    break;
                case LogicStatus.Pause:
                    if (ists < 2) ists = 7;
                    break;
                case LogicStatus.Error:
                    if (ists < 2) ists = 10;
                    break;
                case LogicStatus.NOINIT:
                    if (ists < 2) ists = 11;
                    break;
                case LogicStatus.NoArraivd:
                    if (ists < 2) ists = 12;
                    break;
                case LogicStatus.NoConnect:
                    if (ists < 2) ists = 13;
                    break;
                default:
                    break;
            }
            return ists;
        }
        private void Monitor(object sender, EventArgs e)
        {
            ShowPos();
            ShowStationStatus();
        }
        private void ShowPos()
        {
            NPoint curPos = new NPoint();
            curPos.index = -1;
            m_motionCtrl.GetPoint(stationid, ref curPos);
            PosX = curPos.pos[0];
            PosY = curPos.pos[1];
            PosZ = curPos.pos[2];
            PosB = curPos.pos[3];
            PosC = curPos.pos[4];
        }
        public void VisableCtrAxisMoveByCnt(short axisCnt)
        {
            for (int i = 0; i < 5; i++)
            {
                if (i < axisCnt)
                {
                    Visibility[i] = System.Windows.Visibility.Visible;
                    Visibility[i] = System.Windows.Visibility.Visible;
                }
                else
                {
                    Visibility[i] = System.Windows.Visibility.Collapsed;
                    Visibility[i] = System.Windows.Visibility.Collapsed;
                }
            }
            VisibilityX = Visibility[0];
            VisibilityY = Visibility[1];
            VisibilityZ = Visibility[2];
            VisibilityB = Visibility[3];
            VisibilityC = Visibility[4];
        }
        public void StepTextChanged(short axisid, string textval)
        {

        }
        public void UpdateStationNameaList()
        {
            for (int i = 0; i < m_motionCtrl.StationInfo.Count; i++)
            {
                m_listStationName.Add(MotionCtrl.GetInstance().StationInfo[i].name);
            }
        }
        public void ResetStation()
        {
            m_motionCtrl.SetStatus(StationID, StSetType.Stop);
            m_motionCtrl.SetStatus(StationID, StSetType.TReset);
        }
        public void aixsx_MouseUp()
        {
            if (CurMoveType == 3)
            {
                m_motionCtrl.SetStatus(StationID, StSetType.Stop);
            }
        }
        public  void InitToolCount(short toolcnt)
        {
            m_listTool.Clear();
            for (int i = 0; i < toolcnt; i++)
            {
                m_listTool.Add(i);
            }
        }
    }
}
