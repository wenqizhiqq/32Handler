


using log4net;
using log4net.Config;
using log4net.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Log4Nets
{
    /// <summary>
    /// Log4net 日志记录
    /// </summary>
    public class LogHelper
    {
        private static ILog logger;
        /// <summary>
        /// 仓库名 定义
        /// </summary>
        public static readonly string loggerRepositoryName = "NND_LoggerRepository";

        static LogHelper()
        {
            // 加载 log4net 配置
            var log4netConfigPath = AppDomain.CurrentDomain.BaseDirectory + "log4net.config";
            XmlConfigurator.Configure(new FileInfo(log4netConfigPath));
        }

        static object lockObj = new object();
        static ILoggerRepository loggerRepository = null;
        /// <summary>
        /// 加载配置
        /// </summary>
        private static void ConfigureLog4Net()
        {
            try
            {
                lock (lockObj)
                {
                    loggerRepository = LogManager.CreateRepository(loggerRepositoryName);
                    string configFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config");
                    XmlConfigurator.ConfigureAndWatch(loggerRepository, new FileInfo(configFilePath));
                    //创建日志记录对象方式1  
                }

            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, ex.Message + ex.StackTrace);
            }
        }

        /// <summary>
        /// 获取记录器 记录日志所在文件类中
        /// </summary>
        public static ILog GetLogger(Type type)
        {
            lock (lockObj)
            {
                if (loggerRepository != null)
                {
                    logger = LogManager.GetLogger(loggerRepositoryName, type);
                }
            }

            return logger;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Log4NetInit()
        {
            Task.Run(() =>
            {
                lock (lockObj)
                {
                    ConfigureLog4Net();
                }
            });
            Thread.Sleep(100);
        }

        /// <summary>
        /// 关闭log4net
        /// </summary>
        public static void Log4NetShutdown()
        {
            // 关闭 log4net
            log4net.LogManager.Shutdown();
        }

        #region  level-Info
        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Info(Type source, object message)
        {
            //  Task.Run(() =>
            //  {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {

                    logger.Info($"{message}");
                }
            }
            //  });
        }

        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Info(Type source, object message, Exception exception)
        {
            //  Task.Run(() =>
            // {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Info($"{exception}- {message}");
                }
            }
            // });
        }
        #endregion

        #region  level-Debug
        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Debug(Type source, object message)
        {
            //  Task.Run(() =>
            //  {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Debug($"{message}");
                }
            }
            // });
        }

        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Debug(Type source, object message, Exception exception)
        {
            // Task.Run(() =>
            //{
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Debug($"[{exception}]- {message}");
                }
            }
            // });
        }
        #endregion

        #region  level-Warn
        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Warn(Type source, object message)
        {
            //   Task.Run(() =>
            //   {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Warn($"{message}");
                }
            }
            //  });
        }

        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Warn(Type source, object message, Exception exception)
        {
            //Task.Run(() =>
            //    {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Warn($"[{exception}]- {message}");
                }
            }
            // });
        }
        #endregion

        #region  level-Error
        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Error(Type source, object message)
        {
            //  Task.Run(() =>
            // {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);

                if (logger != null)
                {

                    logger.Error($"{message}");
                }
            }
            //});
        }

        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Error(Type source, object message, Exception exception)
        {
            // Task.Run(() =>
            // {
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {

                    logger.Error($"[{exception}]-{message}");
                }
            }
            //});
        }
        #endregion


        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Fatal(Type source, object message)
        {
            // Task.Run(() =>
            //{
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Fatal($"{message}");
                }
            }
            // });
        }

        /// <summary>
        /// 关键信息
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="message">message</param>
        /// <param name="exception">ex</param>
        public static void Fatal(Type source, object message, Exception exception)
        {
            // Task.Run(() =>
            //{
            lock (lockObj)
            {
                string sourceName = source.GetType().FullName;
                logger = GetLogger(source);
                if (logger != null)
                {
                    logger.Fatal($"[{exception}]- {message}");
                }
            }
            //  });
        }



    }
}
