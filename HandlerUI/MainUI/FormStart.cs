using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace HandlerUI
{
	public partial class FormStart : Form, NervousSystem.IStartPage, NLanguage.ILangChanged
	{
		AnimateImage animateImage;
		int loadCount = 0;

		public FormStart()
		{
			InitializeComponent();
			NLanguage.LanguageHelper.Instance.AddControl(this);
		}

		private void FormStart_Load(object sender, EventArgs e)
		{
			animateImage = new AnimateImage(Properties.Resources.loading_gif);
			animateImage.OnFrameChanged += AnimateImage_OnFrameChanged;
			animateImage.Play();
		}

		private void AnimateImage_OnFrameChanged(object sender, EventArgs e)
		{
			Invalidate();
		}

		public void SetLanguage(string lang)
		{
			NLanguage.LanguageHelper.Instance.SetContainerControlLanguage(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", this);
		}

		//获取控件资源
		private string GetResxString(string key)
		{
			return NLanguage.LanguageHelper.Instance.GetString(System.Reflection.Assembly.GetExecutingAssembly(), "Language.MainUI", GetType().Name, key);
		}

		public void ReportLog(string msg)
		{
			string defMsg = "..." + msg;
			Invoke(new Action<string>(Log), defMsg);
		}

		private void Log(string msg)
		{
			progressBarControl1.Text = msg;
			int val = (int)(100 * (loadCount / 34.0f));
			progressBarControl1.Value = val > 100 ? 100 : val;
			loadCount++;
		}

		public void CloseWin()
		{
			Invoke(new Action(() => Close()));
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{

		}
		
	}
}
