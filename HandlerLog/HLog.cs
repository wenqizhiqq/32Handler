using NVarConfig;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace HandlerLog
{
    public class HLog
    {
        private readonly log4net.ILog ilogUI = log4net.LogManager.GetLogger("loggerUI"); //保存UI操作信息
        private readonly log4net.ILog ilogUIError = log4net.LogManager.GetLogger("loggerUIError"); //保存UI错误信息

        private readonly log4net.ILog ilogMaterial = log4net.LogManager.GetLogger("logMaterial"); //物料信息记录
        private readonly log4net.ILog ilogMaterialError = log4net.LogManager.GetLogger("logMaterialError"); //物料错误信息记录

        private readonly log4net.ILog ilogInfo = log4net.LogManager.GetLogger("logInfo"); //信息记录
        private readonly log4net.ILog ilogError = log4net.LogManager.GetLogger("logError"); //错误信息记录

        public static HLog Instance { get { return _instance; } }
        private static readonly HLog _instance = new HLog();
        /// <summary>
        /// 变量11
        /// </summary>
        private VarInteface m_reg = VarInteface.GetInstance();
        private HLog()
        {
            ///在这要加载，AssemblyInfo加载不到
            log4net.Config.XmlConfigurator.Configure(new FileInfo("HandlerLog4net.config"));
        }
        /// <summary>
        /// UI操作信息
        /// </summary>
        /// <param name="info"></param>
        public void WriteLogUI(string info)
        {
            info = $"用户:【{m_reg.GetCValue("登录用户名称")}】" + info;
            ilogUI.Info(info);
        }
        /// <summary>
        /// UI异常信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="ex"></param>
        public void WriteLogUI_Error(string info,Exception ex = null)
        {
            try
            {
                //MessageBox.Show(info, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                info = GetCallerInfo() + info;
                if (ex != null)
                {
                    ilogUIError.Error(info, ex);
                }
                else
                {
                    ilogUIError.Error(info);
                }
            }
            catch (Exception)
            {
            }
        }
        /// <summary>
        /// 物料取放料信息
        /// </summary>
        /// <param name="info"></param>
        public void WriteLog_MaterialInfo(string info)
        {
            //ilogMaterial.Info(info);
        }
        /// <summary>
        /// 物料取放信息异常信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="ex"></param>
        public void WriteLog_MaterialInfoError(string info, Exception ex = null)
        {
            try
            {
                info = GetCallerInfo() + info;
                if (ex != null)
                {
                    ilogMaterialError.Error(info, ex);
                }
                else
                {
                    ilogMaterialError.Error(info);
                }
            }
            catch (Exception)
            {
            }
        }
        /// <summary>
        /// 记录其他通用信息
        /// </summary>
        /// <param name="info"></param>
        public void WriteLog_Info(string info)
        {
            //ilogInfo.Info(info);
        }
        /// <summary>
        /// 记录通用异常信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="ex"></param>
        public void WriteLog_Error(string info, Exception ex = null)
        {
            try
            {
                info = GetCallerInfo() + info;
                if (ex != null)
                {
                    ilogError.Error(info, ex);
                }
                else
                {
                    ilogError.Error(info);
                }
            }
            catch (Exception)
            {
            }
        }
        /// <summary>
        /// 用于记录出现异常的地方 快速定位问题
        /// </summary>
        /// <returns></returns>
        private static string GetCallerInfo()
        {
            try
            {
                StackTrace stackTrace = new StackTrace(true);
                StackFrame callerFrame = stackTrace.GetFrame(2);
                if (callerFrame == null)
                {
                    return "无法获取调用者信息";
                }
                MethodBase callerMethod = callerFrame.GetMethod();
                if (callerMethod == null)
                {
                    return "无法获取调用者方法信息";
                }
                string className = callerMethod.DeclaringType?.Name ?? "未知类";
                string methodName = callerMethod.Name;
                int lineNumber = callerFrame.GetFileLineNumber();
                return $"调用者：类={className}, 方法={methodName}, 行号={lineNumber}";
            }
            catch (Exception ex )
            {
                return "获取调用者信息异常" + ex.Message;
            }
        }
    }
}
