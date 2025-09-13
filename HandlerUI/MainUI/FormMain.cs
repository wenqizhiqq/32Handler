using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using NLicense;
using NVarConfig;
using NUser;
using NProcUnit;
using NervousSystem;
using HandlerUI.品种设定.UI;
using HandlerUI.单元设定.UI;
using HandlerUI.诊断.UI;
using HandlerUI.维护配置.UI;
using HandlerUI.设定模式.UI;
using HandlerUI.温度设定.UI;
using HandlerUI.状态显示.UI;
using HandlerLog;
using HandlerData.FileOperation;
using HandlerData.UIData;
using HandlerData.TrayNozzleManager;

namespace HandlerUI
{
	public partial class FormMain : Form, NLanguage.ILangChanged
	{
		MLogin m_login;
		public UserManager m_users;
		private LoginStatus m_callLogin;
        SLicense m_license = SLicense.GetInstance();
		BtnSelEnum m_selectID = BtnSelEnum.NO_SEL;
		string[] m_lang = {"zh-CN", "en-US", "vi-VN", "ko-KR", "ja-JP","zh-TW" };
		private NervousSystem.NSMain NMain;
        private VarInteface m_reg = VarInteface.GetInstance();
        public FormMain()
		{
			FormStart formStart = new FormStart();
			new Thread(()=> formStart.ShowDialog()) { IsBackground = true }.Start();
			NMain = new NervousSystem.NSMain();
			NMain.Init(formStart);
			InitializeComponent();
			InitEvent();
			Init();
			InitObject(formStart);
			TrayManager.GetInstance().InitMaterials();
			TopMost = true;
			formStart.CloseWin();
		}

		private void MainView_Load(object sender, EventArgs e)
		{
			NMain.SetExternUse();
            m_login = new MLogin();
			NervousSystem.HotKey.RegisterHotKey(Handle, 120, NervousSystem.HotKey.KeyModifiers.Alt, Keys.L);
			m_users = UserManager.GetInstance();
			m_callLogin = new LoginStatus(LoginCallBack);
			UserManager.GetInstance().RegisterCallBack(m_callLogin);
			LoginCallBack(false);
			timer1.Start();
			GetTime(null, null);
			NLanguage.LanguageHelper.Instance.AddControl(this);
			//切换语言
			SetLanguagebyId(VarCommu.GetInstance().GetCValue("多语言设置"));

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            InitProc();
			TopMost = false;
		}
		private void Init()
		{
            VarietySettingInfo._CurVarietySettingInfoName = m_reg.GetCValue("当前配方");
            HandlerInfo.Instance.LoadInit();
            VarietyMaintenance.Instance.SetVarietyChangeCallBack(mainView1.OnVarietyNameChanged);
			VarietyMaintenance.Instance.UpdateAllVarietyName();
		}
		public void SetLanguage(string lang)
		{
			NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", this);
			elementHost_ChildChanged(null, null);
			ContextMenu_LanguageChanged();
        }
        /// <summary>
        /// 更新所有ContextMenu菜单语言
        /// </summary>
        private void ContextMenu_LanguageChanged()
		{
            foreach (var component in this.components.Components)
            {
                if (component is ContextMenuStrip contextMenu)
                {
                    foreach (ToolStripItem item in contextMenu.Items)
                    {
                        if (item is ToolStripMenuItem menuItem && menuItem.Tag != null)
                        {
							//Console.WriteLine(menuItem.Tag.ToString());
                            menuItem.Text = GetResxString(menuItem.Tag.ToString());
                        }
                    }
                }
            }
        }

        private void elementHost_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
		{
			VarietyBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/品种设定.png");
            VarietyBtn.Text = GetResxString("VarietyBtn.Text");

			UnitBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/单元设定.png");
			UnitBtn.Text = GetResxString("UnitBtn.Text");

			DiagnosisBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/账号诊断.png");
			DiagnosisBtn.Text = GetResxString("DiagnosisBtn.Text");

			MaintenanceBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/维护配置.png");
			MaintenanceBtn.Text = GetResxString("MaintenanceBtn.Text");

			ModeSetBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/模式设定.png");
			ModeSetBtn.Text = GetResxString("ModeSetBtn.Text");

			TemBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/温度设定.png");
			TemBtn.Text = GetResxString("TemBtn.Text");

			LoginBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/登录.png");
			LoginBtn.Text = GetResxString("LoginBtn.Text");

            StatusDisplayBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/状态显示.png");
            StatusDisplayBtn.Text = GetResxString("StatusDisplayBtn.Text");

            InfoBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/信息记录.png");
			InfoBtn.Text = GetResxString("InfoBtn.Text");

			LangageBtn.SetSource(@"pack://application:,,,/HandlerUI;component/Resources/多语言.png");
        }
        //获取控件资源
        private string GetResxString(string key)
		{
			string name = GetType().Name;

            return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", GetType().Name, key);
		}
		private void MainView_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (DialogResult.Cancel == NMessageBox.NMessageBox.Show(GetResxString("MainView_FormClosing_Msg.Text"),GetResxString("Msgbox_Tips.Text"), MessageBoxButtons.OKCancel, MessageBoxIcon.Question, "", GetResxString("msg_btn_ok.Text"), GetResxString("msg_btn_cancel.Text")))//"确定要退出吗？", "提示"
			{
				this.Visible = true;
				e.Cancel = true;
				return;
			}
			
		
			NMain.ExitSystem();
		}
		private void ExitProc()
		{
			int id = (int)VarInteface.GetInstance().GetDValue("退出流程");
			Unit.GetInstance().SetWarmOut(null);//注销状态回调
			//Unit.GetInstance().PRun(id, 3);
			//while (true)
			//{
			//    Unit.GetInstance().PGetProcStatus(id, ref status);
			//    if (status.status == ActionStatus.IDE || status.status == ActionStatus.STOP)
			//    {
			//        break;
			//    }
			//    Thread.Sleep(500);
			//}
		}

		private void InitProc()
		{
			int id = (int)VarInteface.GetInstance().GetDValue("初始化UI流程");
			if (id >= 0)
			{
				Unit.GetInstance().SetWarmOut(null);//注销状态回调
				Unit.GetInstance().PRun(id, 3);
			}
		}

		protected override void WndProc(ref Message m)
		{
			const int WM_HOTKEY = 0x0312;
			switch (m.Msg)
			{
				case WM_HOTKEY:
					if ((int)m.WParam == 100)
					{//alt + z

						DisPlay();
                        HLog.Instance.WriteLogUI($"按下 alt + z ");
                    }
                    else if ((int)m.WParam == 120)
					{//alt + L
						if (m_login.Visible)
						{
							m_login.Hide();
						}
						else
						{
							m_login.ShowWin(true);
						}
					}
					break;
			}
			base.WndProc(ref m);
		}

		private void LoginCallBack(bool flag)
		{
			string levelstr = GetResxString("UserLevel0.Text");//"OP"
			if (flag)
			{
				if (m_users.GetGurUserLevel() == (short)UserGroup.OpLimit)
				{
					levelstr = GetResxString("UserLevel1.Text");//"操作员:"
				}
				else if (m_users.GetGurUserLevel() == (short)UserGroup.AdminLimit)
				{
					levelstr = GetResxString("UserLevel2.Text");//"管理员:"
				}
				else if (m_users.GetGurUserLevel() == (short)UserGroup.SystemLimit)
				{
					levelstr = GetResxString("UserLevel3.Text");//"系统管理员:"
				}
				else if (m_users.GetGurUserLevel() == (short)UserGroup.RootLimit)
				{
					levelstr = GetResxString("UserLevel4.Text");//"超级用户:"
				}

				LabSWUser.Text = levelstr + m_users.GetCurUser();
				SetBtnSelect(BtnSelEnum.LOGIN_SEL, true);
			}
			else
			{
				LabSWUser.Text = GetResxString("LabSWUser.Text"); //"请登录";
				SetBtnSelect(BtnSelEnum.LOGIN_SEL, false);
			}
			VarInfo vinfo = VarCommu.GetInstance().GetVarInfo("登录用户名称");
			if (null != vinfo)
			{
				vinfo.varCval = m_users.GetCurUser();
				VarCommu.GetInstance().SetVarInfo(vinfo);
			}
		}

		private void GetTime(object sender, EventArgs e)
		{
			string date, time;
			DateTime dt = DateTime.Now;

			date = dt.ToString("yyyy-MM-dd");
			time = dt.ToString("HH:mm:ss");

			Date.Text = date;
			Time.Text = time;
		}

		private void DisPlay()
		{
			long res = m_license.CheckLicense();
			if (res > 0)
			{
				if (this.Visible)
				{
					this.Visible = false;
				}
				else
				{
					this.Visible = true;
					this.WindowState = FormWindowState.Normal;
					this.TopMost = true;
					this.Invalidate();
					this.TopMost = false;
				}
			}
			else
			{
				this.Visible = false;
			}
		}

		private void panelUserCtrl_Paint(object sender, PaintEventArgs e)
		{
			ControlPaint.DrawBorder(e.Graphics, panelUserCtrl.ClientRectangle, Color.FromArgb(255, 213, 223, 229), ButtonBorderStyle.Solid);
		}

		private void SetBtnSelect(BtnSelEnum selID, bool bsel)
		{
			
		}

        public BtnSelEnum GetBtnSelect()
        {
            return m_selectID;
        }
		
		
		private void buttonLog_MouseUp(object sender, MouseEventArgs e)
        {
			if (e.Button == MouseButtons.Right)
			{
				if (panelUserCtrl.Controls.Count <= 0)
				{
					return;
				}
				Form thf = panelUserCtrl.Controls[0] as Form;
				if (thf is LogView)
				{
					panelUserCtrl.Controls.Clear();
					thf.TopLevel = true;
					thf.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
					thf.Dock = DockStyle.None;
					thf.Size = new Size(1000, 700);
					thf.WindowState = FormWindowState.Normal;
					thf.Location = new Point(300, 100);
					thf.Visible = true;
				}
			}
		}
		/// <summary>
		/// 初始化按钮事件
		/// </summary>
        private void InitEvent()
        {
			this.VarietyBtn.Click += new EventHandler(VarietyBtn_Click);
			this.UnitBtn.Click += new EventHandler(UnitBtn_Click);
			this.DiagnosisBtn.Click += new EventHandler(DiagnosisBtn_Click);
			this.MaintenanceBtn.Click += new EventHandler(MaintenanceBtn_Click);
			this.ModeSetBtn.Click += new EventHandler(ModeSetBtn_Click);
            this.TemBtn.Click += new EventHandler(TemBtn_Click);
			this.LoginBtn.Click += new EventHandler(LoginBtn_Click);
			this.StatusDisplayBtn.Click += new EventHandler(StatusDisplayBtn_Click);
            this.InfoBtn.Click += new EventHandler(InfoBtn_Click);
			this.LangageBtn.Click += new EventHandler(LangageBtn_Click);
		}
		/// <summary>
		/// 状态显示
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        private void StatusDisplayBtn_Click(object sender, EventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            var pt = btn.PointToScreen(new System.Windows.Point(0, 0));
            contextMenu_StatusDisplay.Show((int)pt.X, (int)(pt.Y + tableLayoutPanel3.Height));
            HLog.Instance.WriteLogUI($"点击了主界面 状态显示 下弹框按钮");

        }

        /// <summary>
        /// 模式设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void ModeSetBtn_Click(object sender, EventArgs e)
        {
			ModeSetting.Instance.Show();
            HLog.Instance.WriteLogUI($"点击了主界面 模式设定 ");

        }
        /// <summary>
        /// 信息记录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InfoBtn_Click(object sender, EventArgs e)
        {

        }
		/// <summary>
		/// 温度设定
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        private void TemBtn_Click(object sender, EventArgs e)
        {
            TempSetting.Instance.Show();
            HLog.Instance.WriteLogUI($" 点击了主界面 温度设定 ");

        }
        /// <summary>
        /// 维护配置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MaintenanceBtn_Click(object sender, EventArgs e)
        {
			var btn = sender as System.Windows.Controls.Button;
            var pt = btn.PointToScreen(new System.Windows.Point(0, 0));
            contextMenu_MaintainConfig.Show((int)pt.X, (int)(pt.Y + tableLayoutPanel3.Height));
            HLog.Instance.WriteLogUI($" 点击了主界面 维护配置 下弹框按钮");
        }
        /// <summary>
        /// 诊断
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DiagnosisBtn_Click(object sender, EventArgs e)
        {
			Diagnosis.Instance.Show();
            HLog.Instance.WriteLogUI($" 点击了主界面 诊断 ");
        }
        /// <summary>
        /// 单元设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UnitBtn_Click(object sender, EventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            var pt = btn.PointToScreen(new System.Windows.Point(0, 0));
            contextMenu_UnitSetting.Show((int)pt.X, (int)(pt.Y + tableLayoutPanel3.Height));
            HLog.Instance.WriteLogUI($"  点击了主界面 单元设定 下弹框按钮");

        }
        /// <summary>
        /// 品种设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VarietyBtn_Click(object sender, EventArgs e)
		{
			var btn = sender as System.Windows.Controls.Button;
			var pt = btn.PointToScreen(new System.Windows.Point(0, 0));
			contextMenu_VarietySetting.Show((int)pt.X, (int)(pt.Y + tableLayoutPanel3.Height));
            HLog.Instance.WriteLogUI($"  点击了主界面 品种设定 下弹框按钮");

        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (m_login.Visible)
            {
                m_login.Hide();
            }
            else
            {
                m_login.ShowWin();
            }
        }

        /// <summary>
        /// 多语言切换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LangageBtn_Click(object sender, EventArgs e)
        {
            string newLang = "zh-CN";
            int lancnt = NLanguage.LanguageHelper.Instance.LanguageCount();
            var lan = VarCommu.GetInstance().GetCValue("多语言设置");//0:中文,1:英文,2:越南,3:韩语,4:日语
            for (int i = 0; i < lancnt; i++)
            {
                if (lancnt > m_lang.Count()) break;
                if (m_lang[i].Contains(lan))
                {
                    if (i + 1 < lancnt)
                    {
                        newLang = m_lang[i + 1];
                        break;
                    }
                    else
                    {
                        newLang = m_lang[0];
                        break;
                    }

                }
            }
			HLog.Instance.WriteLogUI($"  点击了主界面 多语言切换 切换前 {lan} 切换后：{newLang}");
            VarCommu.GetInstance().SetVarCval("多语言设置", newLang);
            SetLanguagebyId(newLang);
        }

        private void SetLanguagebyId(string lan)
        {
            string ret = NLanguage.LanguageHelper.Instance.SetLanguage(lan);
            if (!string.IsNullOrWhiteSpace(ret))
            {
                NMessageBox.NMessageBox.Show(GetResxString("SetLanguagebyId_Msg.Text") + ret, " ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, "", GetResxString("msg_btn_ok.Text"));//"设置语言错误: "
                lan = m_lang[0];
                VarCommu.GetInstance().SetVarCval("多语言设置", lan);
            }
            string[] setStr = lan.Split('-');
            LangageBtn.Text = setStr[1];
        }

        private void OnToolStripMenuItem_Click(object sender, EventArgs e)
        {
			var item = sender as ToolStripMenuItem;
			
			switch (item.Name)
			{
				//品种设定
				case "品种维护": { VarietyMaintenance.Instance.Show(); } break;
                case "测试模式": { TestMode.Instance.Show(); } break;
                case "料盘":	 { TrayDefinition.Instance.Show(); } break;
                case "测试臂":   { TestArm.Instance.Show(); } break;
                case "测试接口": { TestInterface.Instance.Show(); } break;
                case "温度":     { TempParam.Instance.Show();	} break;
                case "bin设定":  { BinSetting.Instance.Show(); } break;
				case "bin良率卡控": { BinYieldCardControl.Instance.Show(); } break;
				case "清洁盘":   { TestClean.Instance.Show(); } break;
				case "速度":  { SpeedSettingsForm.Instance.Show(); }
                    break;
                //
                //单元设定
                case "上下料臂": { LoadULoadArm.Instance.Show(); } break;
                case "小车":	 { CarryCar.Instance.Show(); } break;
                case "单元设定_测试臂": { TestArmSet.Instance.Show(); } break;
                case "料盘传送": { TrayConvey.Instance.Show(); } break;
                case "进出盘":   { InOutTray.Instance.Show(); } break;
				//维护配置
                case "安全设定": { SafetySettings.Instance.Show(); } break;
                case "温度偏移": { TempParam.Instance.Show();  } break;
                case "接触力校准": { ContactForceCalib.Instance.Show();  } break;
				//状态显示
				case "时间统计":
                    { HourStatisticsForm.Instance.Show(); }
                    break;
                case "进料区域": { LoadRegion.Instance.Show(); } break;
                case "检测区域": { TestRegion.Instance.Show(); } break;
                case "下料区域": { ULoadRegion.Instance.Show(); } break;
                case "批次数据统计": { CounterForm.Instance.Show(); } break;
                case "测试工位统计_Site": { TestingWorkstationStatistics.Instance.Show(); } break;
                case "测试工位统计_Bin": { TestCategoryTotal.Instance.Show(); } break;
                case "结果历史": { TesterDataForm.Instance.Show(); } break;
                case "温度检测": {	} break;
                case "料盘分类": { TrayCategoryForm.Instance.Show(); } break;
                case "报警统计": { NewJamData_Form.Instance.Show(); } break;
            }
			HLog.Instance.WriteLogUI($"  点击了主界面 {item.Name} 界面显示按钮");
        }
        private void InitObject(FormStart formStart)
		{
			formStart.ReportLog(GetResxString("加载品种设定模块开始"));
            _ = VarietyMaintenance.Instance;
            _ = TestMode.Instance;
            _ = TrayDefinition.Instance;
            _ = TestArm.Instance;
            _ = TempParam.Instance;
            _ = BinSetting.Instance;
            _ = TestClean.Instance;
            formStart.ReportLog(GetResxString("加载品种设定模块结束"));
            formStart.ReportLog(GetResxString("加载单元设定模块开始"));
            _ = LoadULoadArm.Instance;
            _ = CarryCar.Instance;
            _ = TestArmSet.Instance;
            _ = InOutTray.Instance;
            formStart.ReportLog(GetResxString("加载单元设定模块结束"));
            formStart.ReportLog(GetResxString("加载维护配置模块开始"));
            _ = SafetySettings.Instance;
            _ = ContactForceCalib.Instance;
            formStart.ReportLog(GetResxString("加载维护配置模块结束"));
            formStart.ReportLog(GetResxString("加载状态显示模块开始"));
            _ = LoadRegion.Instance;//长
            _ = TestRegion.Instance;
            _ = ULoadRegion.Instance;//长
            formStart.ReportLog(GetResxString("加载状态显示模块结束"));
            formStart.ReportLog(GetResxString("加载完成,程序即将打开.."));
            _ = Diagnosis.Instance;//长
            _ = ModeSetting.Instance;
            _ = TempSetting.Instance;

        }
    }

    [Serializable]
	public class WndPosInfo
	{
		public Point location;
		public Size wndsize;
	}

	public enum BtnSelEnum
	{
		NO_SEL = -1,
		HOME_SEL = 0,
		PARAMTER_SEL,
		ALAMER_SEL,
		DATA_SEL,
		EXCEL_SEL,
		LOG_SEL,
		LOGIN_SEL,
		START_SEL,
		PAUSE_SEL,
		STOP_SEL,

	}
}
