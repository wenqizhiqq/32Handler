using System;
using System.Windows.Forms;
using NLog;
using System.IO;
using HandlerUI;
using NsDemo.WorkModule;
using HandlerLog;

namespace NsDemo
{
    static class Program
    {
		///程序异常停止，变量模块可能不会保存，
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
			//77
            try
            {
                using (System.Threading.Mutex mx = new System.Threading.Mutex(true, "e2d6cdc5-5b55-412c-9e88-f82a7ace810e"))
                {
					if (!mx.WaitOne(TimeSpan.Zero, true))
					{
						if (MessageBox.Show("软件只能打开一个, 如果需要多开, 请点否 ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
						{
							return;
						}
					}
					try
					{
						Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
						AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
						Application.ThreadException += Application_ThreadException;
						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(false);
						_ = CoreWork.Instance;
						var frm = new FormMain();
						Application.Run(frm);
					}
					catch (Exception ex)
					{
                        System.Windows.Forms.MessageBox.Show("窗体发生不可逆异常: " + ex.ToString() + ex.Message + "\n即将退出..", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						Log.WriteLine("NsDemo::Main() 崩溃异常:位置{0}{1}", Log.Error, ex.ToString(), ex.Message);
					}
                }        
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Program 异常.");
                Log.WriteLine("NsDemo:: Main() Program 异常，位置：{0}", Log.Error, ex.Message);
            }
		}

		private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
		{
			string path = "D:\\崩溃记录";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string dumpFile = System.IO.Path.Combine(path, string.Format("dump{0}.txt", DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")));
			//MiniDumper.Write(dumpFile);//防止dbghelp.dll不兼容用不了
			System.IO.File.AppendAllText(dumpFile, e.ToString());
		}

		private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			string path = "D:\\崩溃记录";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string dumpFile = System.IO.Path.Combine(path, string.Format("dump{0}.txt", DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")));
			// MiniDumper.Write(dumpFile); //防止dbghelp.dll不兼容用不了
			System.IO.File.AppendAllText(dumpFile, e.ToString());
		}
	}
}
