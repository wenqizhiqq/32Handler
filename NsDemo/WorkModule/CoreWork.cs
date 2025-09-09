using System;
using System.Windows.Forms;
using System.Threading;
using NProcUnit;
using NVarConfig;
using NDataBase;
using NStructConfig;
using NMotionCtrl;
using HandlerData.Trays;
using HandlerData.Materials;
using System.Collections.Generic;
using csLTDMC;
using NsDemo.MyMessageBox;
using HandlerData.TrayNozzleManager;
using HandlerData.FileOperation;
using HandlerDB;
using NsDemo.伺服飞拍;
using System.Linq;
using HandlerData.Nozzles;

namespace NsDemo.WorkModule
{
	public delegate int SendDataHandler(string name, object obj);

	internal class CoreWork
	{
		public event SendDataHandler SendDatas;//事件
		/// <summary>
		/// 流程
		/// </summary>
		private Unit _procunit;
		/// <summary>
		/// 变量
		/// </summary>
		private VarInteface m_reg = VarInteface.GetInstance();
		/// <summary>
		/// 结构体
		/// </summary>
		private StructManage m_structMgr = StructManage.GetInstance();
		/// <summary>
		/// 数据库
		/// </summary>
		private DataBaseInterface m_dataBase = DataBaseInterface.GetInstance();
		/// <summary>
		/// 
		/// </summary>
        private MotionCtrl m_motion = MotionCtrl.GetInstance();
        private readonly object m_CameraLock = new object();
        private readonly object m_FrontCarryLock = new object();
        private readonly object m_BackCarryLock = new object();

        private readonly object m_LoadAreaLock = new object();
        private readonly object m_CheckAreaLock = new object();
        private readonly object m_ULoadAreaLock = new object();

        public static CoreWork Instance { get; private set; }
        MyMessageBox_Tray myMessageBox_Tray = new MyMessageBox_Tray();

        private FryCCD_ByDriver _FrontCar_CCD { get;set; }
        private FryCCD_ByDriver _BackCar_CCD { get;set; }

        static CoreWork()
		{
			Instance = new CoreWork();
		}
       
        private CoreWork()
		{
			_procunit = Unit.GetInstance();
			_procunit.RegistNotifyEvent(Notify);
            _ = SendProcess.Instance;
            _procunit.BeforeWarnMessageEventHandler += _procunit_BeforeWarnMessageEventHandler;
            _procunit.AfterWarnMessageEventHandler += _procunit_AfterWarnMessageEventHandler;
            _procunit.BeforeMoveMarginEventHandler += _procunit_BeforeMoveMarginEventHandler;
            NMessageBox.NMessageBox.setLanguageResourceAssembly(System.Reflection.Assembly.GetExecutingAssembly());

        }
        /// <summary>
        /// 获取流程报警信息
        /// </summary>
        /// <param name="procID"></param>
        /// <param name="msg"></param>
        private void _procunit_BeforeWarnMessageEventHandler(int procID, WarningMessage msg)
        {
            //try
            //{
            //	if (procID == 0)
            //	{
            //		MessageBox.Show(" warn OK");
            //	}
            //}
            //catch (Exception ex)
            //{

            //}
        }

        private void _procunit_AfterWarnMessageEventHandler(int procID, WarningMessage msg)
        {
            //try
            //{
            //	if (procID == 0)
            //	{
            //		MessageBox.Show(" warn OK");
            //	}
            //}
            //catch (Exception ex)
            //{

            //}
        }
        /// <summary>
        /// 指令运动的安全空间判断
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        private int _procunit_BeforeMoveMarginEventHandler(NotifyInfo info)
        {
            if (info != null)
            {
                if (info.Name.Contains("test1"))
                {
                    return -1;
                }
            }
            return 0;
        }
        /// <summary>
        /// 流程报警前信息事件
        /// </summary>
        /// <param name="procID"></param>
        /// <param name="msg"></param>
        private void _procunit_BeforeWarnMessageEventHandler(int procID/*, WarningMessage msg*/)
		{
			try
			{
				if (procID == 0)
				{
                    MessageBox.Show(" warn OK");
				}
			}
			catch (Exception ex)
			{
				NLog.Log.WriteLine(ex.Message);
			}
		}

		/// <summary>
		/// 流程报警后信息事件
		/// </summary>
		/// <param name="procID"></param>
		/// <param name="msg"></param>
		private int _procunit_AfterWarnMessageEventHandler(NotifyInfo info/*, WarningMessage msg*/)
		{
			try
			{
				if (info.ProcID == 0)
				{
					MessageBox.Show(" warn OK");
					return 1;
				}
			}
			catch (Exception ex)
			{
                NLog.Log.WriteLine(ex.Message);
                return 1;
            }
            return 1;
        }
       
		/// <summary>
		/// 回调到上一层处理, 比如OpDlg里面
		/// </summary>
		/// <param name="name"></param>
		/// <param name="obj"></param>
		private void Do(string name, object obj)
		{
			SendDatas(name, obj);
		}

		public void Sleep(int milliseconds)
		{
			Thread.Sleep(milliseconds);
		}
		private int Notify(NotifyInfo info)
		{
			if (info != null)
			{
				return PtProcess(info);
			}
			return 0;
		}
       
        private int PtProcess(NotifyInfo info)
		{
            if (SendProcess.Instance._CodeFunctionMap.TryGetValue(info.Name, out Func<NotifyInfo, int> function))
            {
                return function(info);
            }
            //判断跳转，判断名称，有重名指令，则多条同名称指令执行同一处理
            //跳转唯一，需要判断流程，步骤，点位id
            if (info.Name.Contains("上料搬运盘  穴位是否启用:")) 
            {
                //固定名称，简化写法，不要随意改 修改注意界面发送处理消息名称
                bool isEnable = true;
                short Num = (short)(Convert.ToInt16(info.Name.Split(':')[1]) - 1);
                if (info.Name.Contains("前上料搬运盘")){
                    isEnable = TrayAcupointsIsHaveMaterial(TrayManager.GetInstance().m_FrontCarryLoadTray, Num);}
                else if(info.Name.Contains("后上料搬运盘")){
                    isEnable = TrayAcupointsIsHaveMaterial(TrayManager.GetInstance().m_BackCarryLoadTray, Num);}

                if (isEnable) {
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
                }
                else{
                    _procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 2));
                }
            }
            else if (info.Name.Equals("配置软锁存"))
            {
                StartSoftLatch(0, 0, 0, 9, 1, 0);
                StartSoftLatch(0, 0, 1, 23, 1, 0);
                StartSoftLatch(0, 0, 2, 32, 1, 0);
            }
            else if (info.Name.Equals("读取软锁存信息"))
            {
                double[] doubles1 = null;
                double[] doubles2 = null;
                double[] doubles3 = null;
                GetSoftLatchData(0, 0, 0, ref doubles1);
                GetSoftLatchData(0, 0, 1, ref doubles2);
                GetSoftLatchData(0, 0, 2, ref doubles3);
            }
            else if (info.Name.Equals("发送消息1") && info.StepID == 0 && info.PointID == 1)
			{
				//sleep(5000);
				m_reg.SetDValue(5, m_reg.GetDValue(5) + 1);
				Do("test", 555);
				_procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
			}
            else if (info.ProcID == 0 && info.StepID == 0 && info.PointID == 4)//流程id需要对应指令上的流程id，可修改，proid默认为3112356，后改为0
			{
				m_reg.SetDValue(6, m_reg.GetDValue(6) + 1);
				_procunit.PJumpStep(info.ProcID, 0, 0);
			}
            else if (info.Name.Equals("数据库操作"))
			{
				// 创建表
				ColParam[] col = new ColParam[3] { new ColParam(), new ColParam(), new ColParam() };
				col[0].colName = "日期";
				col[0].colType = SQLiteTypeEnum.String;
				col[1].colName = "SN";
				col[1].colType = SQLiteTypeEnum.String;
				col[2].colName = "VAL";
				col[2].colType = SQLiteTypeEnum.String;
				string tablename = DateTime.Now.ToString("yyyy-MM-dd");
				m_dataBase.CreateTable(tablename, col);
				//或者可以这样创建
				bool res = false;
				m_dataBase.IsTableExist("2022-09-14", ref res);

				m_dataBase.ExecuteSQLStatement("create table fil11m(title, length, year, starring)");
				_procunit.PJumpStep(info.ProcID, 0, 0);
			}
            else if (info.Name.Equals("发送消息2"))
			{
				_procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
			}
            else if (info.Name.Equals("发送处理消息Pan"))
			{
				int proc = info.ProcID;
				_procunit.PJumpStep(proc, (short)info.StepID, (short)(info.PointID + 2));
			}
			else if (info.Name.Contains("消息 PASS++") || info.Name.Contains("消息 NG++"))
			{
				//int structID = (int)m_reg.GetDValue("产量数据");
				//if (structID <= 0)
				//	return 0;
				////NStruct stData = m_structMgr.StructList[(short)structID];
				//if (stData.ItemCount != 25)
				//	return 0;

				//string name = stData.ItemList[0].DataList[0].Cval;
				//string strDate = DateTime.Now.ToString("yyyyMMdd");
				//if (string.IsNullOrEmpty(name) || !name.Contains(strDate))
				//{
				//	Do("DataUph.SaveYieldData", null);
				//	m_structMgr.SetStructCval((short)structID, 0, 0, strDate);
				//	for (int i = 1; i <= 24; i++)
				//	{
				//		m_structMgr.SetStructDval((short)structID, (short)i, 0, 0);
				//		m_structMgr.SetStructDval((short)structID, (short)i, 1, 0);
				//	}
				//}
				//double dok = 0, dng = 0;
				//m_structMgr.GetStructDval((short)structID, (short)(DateTime.Now.Hour + 1), 0, ref dok);
				//m_structMgr.GetStructDval((short)structID, (short)(DateTime.Now.Hour + 1), 1, ref dng);
				//if (info.Name.Contains("消息 PASS++"))
				//	m_structMgr.SetStructDval((short)structID, (short)(DateTime.Now.Hour + 1), 0, ++dok);
				//else if (info.Name.Contains("消息 NG++"))
				//	m_structMgr.SetStructDval((short)structID, (short)(DateTime.Now.Hour + 1), 01, ++dng);
				//_procunit.PJumpStep(info.ProcID, (short)info.StepID, (short)(info.PointID + 1));
			}
            NLog.Log.WriteLine("消息:{0} 触发", NLog.Log.Info, info.Name);
			return 0;
		}

        /// <summary>
        /// 操作名称类似的IO，
        /// </summary>
        /// <param name="IOName">IO基础名字</param>
        /// <param name="num">个数</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        public bool WriteIOs(string IOName,int num,short value)
        {
            for (int i = 0; i < num; i++)
            {
                if (MCErrorCode.Success != m_motion.WriteIO($"{IOName}{i+1}", value))
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 读取IO，用于集体判断输入信号 有一个值不对，输出false
        /// </summary>
        /// <param name="IOName"></param>
        /// <param name="num"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool ReadIOs(string IOName, short num, short value)
        {
            for (int i = 0; i < num; i++)
            {
                if(m_motion.ReadIO($"{IOName}{i}") != value)
                { return false; }
            }
            return true;
        }

        /// <summary>
        /// 根据取放料数据操作气缸
        /// </summary>
        /// <param name="tray"></param>
        /// <param name="SensorUpDown"> 0 下 1 上</param>
        /// <returns></returns>
        public bool WriteIO_ByMaterialsInfo(bool[,] info, string SensorName, short SensorUpDown)
		{
			short count = 1;
			for (int i = 0; i < info.GetLength(0); i++)
			{
				for (int j = 0; j < info.GetLength(1); j++)
				{
					if (info[i, j] == true)
					{
                        Console.WriteLine($"气缸操作  行{i}列{j} 检测 {SensorName}_{count}  操作值为{SensorUpDown}");
                        if (MCErrorCode.Success != m_motion.WriteIO($"{SensorName}{count}", SensorUpDown))
                        {
                            return false;
                        }
                    }
                    count++;
				}
			}
			return true;
		}
        public bool WriteIO_ByMaterialsStatus(Material[,] materials, string SensorName, short SensorUpDown)
        {
            short count = 0;
            for (int i = 0; i < materials.GetLength(0); i++)
            {
                for (int j = 0; j < materials.GetLength(1); j++)
                {
                    if (materials[i, j] != null)
                    {
                        Console.WriteLine($"气缸操作  行{i}列{j} 检测 {SensorName}_{count}  操作值为{SensorUpDown}");
                        if (MCErrorCode.Success != m_motion.WriteIO($"{SensorName}{count}", SensorUpDown))
                        {
                            return false;
                        }
                    }
                    count++;
                }
            }
            return true;
        }
        public bool ReadIO_ByMaterialsStatus(Material[,] materials, string SensorName, short SensorValue,  ref List<string> pos)
        {
            if (m_reg.GetCValue("工作模式") == "空跑模式") return true;
            short row = (short)materials.GetLength(0);
            short col = (short)materials.GetLength(1);
            short count = 0;
            bool isSuccess = true;
            for (short i = 0; i < row; i++)
            {
                for (short j = 0; j < col; j++)
                {
                    if (materials[i, j] != null)
                    {
                        Console.WriteLine($"真空检测    行{i}列{j} 检测 {SensorName}_{count}  判断值为{SensorValue}");
                        if (SensorValue != m_motion.ReadIO($"{SensorName}{count}"))
                        {
                            short num = -1;
                            RowColToNum(row, col, i, j, ref num);
                            pos.Add(num.ToString());
                            isSuccess = false;
                        }
                    }
                    count++;
                }
            }
            return isSuccess;
        }
        public bool ReadIO_All(string SensorName, short SensorValue, ref List<string> pos)
        {
            if (m_reg.GetCValue("工作模式") == "空跑模式") return true;
            short row = (short)m_reg.GetDValue("检测模组行数");
            short col = (short)m_reg.GetDValue("检测模组列数");
            short count = 0;
            bool isSuccess = true;
            for (short i = 0; i < row; i++)
            {
                for (short j = 0; j < col; j++)
                {
                    Console.WriteLine($"真空检测    行{i}列{j} 检测 {SensorName}_{count}  判断值为{SensorValue}");
                    if (SensorValue != m_motion.ReadIO($"{SensorName}{count}"))
                    {
                        short num = -1;
                        RowColToNum(row, col, i, j, ref num);
                        pos.Add(num.ToString());
                        isSuccess = false;
                    }
                    count++;
                }
            }
            return isSuccess;
        }
        /// <summary>
        /// 根据取料结果，检测真空信号
        /// </summary>
        /// <param name="result">取料结果</param>
        /// <param name="SensorName">真空IO起始名</param>
        /// <param name="SensorValue">IO值</param>
        /// <returns></returns>
        public bool ReadIO_ByMaterialsInfo(bool[,] info, string SensorName, short SensorValue, ref bool[,] NozzleStatusVacuum, ref List<string> pos)
		{
            if (m_reg.GetCValue("工作模式") == "空跑模式") return true;
            NozzleStatusVacuum = (bool[,])info.Clone();
            short count = 0; 
			bool isSuccess = true;
            for (short i = 0; i < info.GetLength(0); i++)
            {
                for (short j = 0; j < info.GetLength(1); j++)
                {
                    if (info[i, j] == true)
                    {
						Console.WriteLine($"真空检测    行{i}列{j} 检测 {SensorName}_{count}  判断值为{SensorValue}");
                        if (SensorValue != m_motion.ReadIO($"{SensorName}{count}"))
                        {
                            short num = -1;
                            RowColToNum((short)info.GetLength(0), (short)info.GetLength(1), i,j,ref num);
                            pos.Add(num.ToString());
                            isSuccess = false;
                            NozzleStatusVacuum[i, j] = false;
                        }
                        else
                        {
                            NozzleStatusVacuum[i, j] = true;
                        }
                    }
                    count++;
                }
            }
            return isSuccess;
		}
        public bool TakeMaterials_CheckVacuum(bool[,] info, string SensorName, short SensorValue)
        {
            short count = 0;
            bool isSuccess = true;
            for (int i = 0; i < info.GetLength(0); i++)
            {
                for (int j = 0; j < info.GetLength(1); j++)
                {
                    if (info[i, j] == true)
                    {
                        Console.WriteLine($"真空检测    行{i}列{j} 检测 {SensorName}_{count}  判断值为{SensorValue}");
                        if (SensorValue != m_motion.ReadIO($"{SensorName}{count}"))
                            isSuccess = false;
                    }
                    count++;
                }
            }
            return isSuccess;
        }

        /// <summary>
        /// 使用相机上锁，0前 1后  返回0上锁成功  1失败
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public short CameraLock(short id)
        {
            if (0 == id)
            {
                lock (m_CameraLock)
                {
                    short num = (short)m_reg.GetDValue("后使用相机");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("前使用相机", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_CameraLock)
                {
                    short num = (short)m_reg.GetDValue("前使用相机");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("后使用相机", 1);
                    }
                }
                return 1;
            }
            return 1;
        }
        /// <summary>
        /// 前检测区 上锁， 返回 0上锁成功， 1 失败 
        /// </summary>
        /// <param name="id">0 上料搬运  1 下料搬运  </param>
        /// <returns></returns>
        public short FrontCarryLock(short id)
        {
            if (0 == id)
            {
                lock (m_FrontCarryLock)
                {
                    short num = (short)m_reg.GetDValue("前下料在检测区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("前上料在检测区", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_FrontCarryLock)
                {
                    short num = (short)m_reg.GetDValue("前上料在检测区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("前下料在检测区", 1);
                    }
                }
                return 1;
            }
            return 1;
        }
        /// <summary>
        /// 后检测区 上锁， 返回 0上锁成功， 1 失败 
        /// </summary>
        /// <param name="id">0 上料搬运  1 下料搬运  </param>
        /// <returns></returns>
        public short BackCarryLock(short id)
        {
            if (0 == id)
            {
                lock (m_BackCarryLock)
                {
                    short num = (short)m_reg.GetDValue("后下料在检测区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("后上料在检测区", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_BackCarryLock)
                {
                    short num = (short)m_reg.GetDValue("后上料在检测区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("后下料在检测区", 1);
                    }
                }
                return 1;
            }
            return 1;
        }

        /// <summary>
        /// 上料区位置上锁，   返回 0上锁成功， 1 失败 
        /// </summary>
        /// <param name="id">0 搬运 1 上料模组</param>
        /// <returns></returns>
        public short LoadAreaLock(short id)
        {
            if (id == 0)
            {
                lock (m_LoadAreaLock)
                {
                    short num = (short)m_reg.GetDValue("上料模组在上料区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("搬运模组在上料区", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_LoadAreaLock)
                {
                    short num = (short)m_reg.GetDValue("搬运模组在上料区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("上料模组在上料区", 1);
                    }
                }
                return 1;
            }
            return 1;
        }
        /// <summary>
        /// 检测区位置上锁，   返回 0上锁成功， 1 失败 
        /// </summary>
        /// <param name="id">0 前压头 1 后压头</param>
        /// <returns></returns>
        public short CheckAreaLock(short id)
        {
            if (id == 0)
            {
                lock (m_CheckAreaLock)
                {
                    short num = (short)m_reg.GetDValue("后压头在干涉区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("前压头在干涉区", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_CheckAreaLock)
                {
                    short num = (short)m_reg.GetDValue("前压头在干涉区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("后压头在干涉区", 1);
                    }
                }
                return 1;
            }
            return 1;
        }



        /// <summary>
        /// 下料区位置上锁，   返回 0上锁成功， 1 失败 
        /// </summary>
        /// <param name="id">0 搬运 1 下料模组</param>
        /// <returns></returns>
        public short ULoadAreaLock(short id)
        {
            if (id == 0)
            {
                lock (m_ULoadAreaLock)
                {
                    short num = (short)m_reg.GetDValue("下料模组在下料区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("搬运模组在下料区", 1);
                    }
                }
                return 1;
            }
            else if (1 == id)
            {
                lock (m_ULoadAreaLock)
                {
                    short num = (short)m_reg.GetDValue("搬运模组在下料区");
                    if (num == 0)
                    {
                        return m_reg.SetDValue("下料模组在下料区", 1);
                    }
                }
                return 1;
            }
            return 1;
        }

        /// <summary>
        /// 判断料盘穴位是否有物料 有为True 
        /// </summary>
        /// <param name="tray">料盘</param>
        /// <param name="num">穴位编号</param>
        /// <returns></returns>
        public bool TrayAcupointsIsHaveMaterial(AbstractTray tray, short num)
        {
            //short row = -1, col = -1;

            //Console.WriteLine($"编号：{num} 转化后：行号{row}，列号：{col}");
            //if (tray is FrontCarryLoadTray frontCarryLoadTray)
            //{
            //    var trayPos = frontCarryLoadTray.NumToRowCol(num);
            //    if (trayPos.HasValue)
            //    {
            //        (row, col) = trayPos.Value;
            //        return frontCarryLoadTray._Materials[row, col] != null;
            //    }
               
            //}
            //else if (tray is BackCarryLoadTray backCarryLoadTray)
            //{
            //    var trayPos = backCarryLoadTray.NumToRowCol(num);
            //    if (trayPos.HasValue)
            //    {
            //        (row, col) = trayPos.Value;
            //        return backCarryLoadTray._Materials[row, col] != null;
            //    }
            //}
            return false;
        }

        /// <summary>
        /// 震料，传入IO名字
        /// </summary>
        /// <param name="IOName"></param>
        public void VibratingMaterial(string IOName)
        {
            short num = (short)m_reg.GetDValue("震料次数");
            for (int i = 0; i < num; i++)
            {
                m_motion.WriteIO(IOName, 1);
                Sleep(100);
                m_motion.WriteIO(IOName, 0);
                Sleep(100);
            }
        }
        public bool RowColToNum(short allRow,short allCol , short row, short col, ref short num)
        {
            if (row < 0 || row >= allRow || col < 0 || col > allCol) return false;
            num = (short)(row * (allCol - 1) + col + row);
            if (num < 0 || num >= (allRow * allCol))
            {
                num = -1;
                return false;
            }
            return true;
        }
        /// <summary>
        /// 开启软件锁存     0 成功  other 错误码
        /// </summary>
        /// <param name="CardNo">卡号</param>
        /// <param name="AxisNo">轴号</param>
        /// <param name="latchNo">锁存器号(0-3) 最多四组</param>
        /// <param name="latchinBitNo">锁存IO号</param>
        /// <param name="latchMode">锁存模式0 - 单次锁存，1 - 连续锁存</param>
        /// <param name="latchLogic">锁存边沿0-下降沿，1-上升沿，2-双边沿</param>
        /// <returns></returns>
        public short StartSoftLatch(ushort CardNo, ushort AxisNo, ushort latchNo, ushort latchinBitNo, ushort latchMode, ushort latchLogic)
        {
            short ret = 0;
            ret = LTDMC.dmc_softltc_set_mode(CardNo, latchNo, 1, latchMode, latchinBitNo, latchLogic, 0);
            ret = LTDMC.dmc_softltc_set_source(CardNo, latchNo, AxisNo, 0);
            ret = LTDMC.dmc_softltc_reset(CardNo, latchNo);
            return ret;
        }
        /// <summary>
        /// 读取软件锁存数据   0 成功  other 错误码
        /// </summary>
        /// <param name="CardNo">卡号</param>
        /// <param name="AxisNo">轴号</param>
        /// <param name="latchNo">锁存器号(0-3) 最多四组</param>
        /// <param name="latchData">锁存数据  Lenth 代表个数</param>
        /// <returns></returns>
        public short GetSoftLatchData(ushort CardNo, ushort AxisNo, ushort latchNo, ref double[] latchData)
        {
            int latchNumber = 0;
            double[] My_latch_Value;
            short ret = LTDMC.dmc_softltc_get_number(CardNo, latchNo, AxisNo, ref latchNumber);
            if (latchNumber > 0)
            {
                My_latch_Value = new double[latchNumber];
                for (int i = 0; i < latchNumber; i++)
                {
                    LTDMC.dmc_softltc_get_value_unit(CardNo, latchNo, AxisNo, ref My_latch_Value[i]);
                }
                latchData = My_latch_Value;
            }
            return ret;
        }
        /// <summary>
        /// 动态设置吸嘴工作点位
        /// </summary>
        /// <param name="stationId"></param>
        /// <param name="nozzleRow"></param>
        public void SetNozzleWorkPoint(short stationId, short nozzleRow, bool[,] takeMaterialsInfo, string UpPtName, string DownPtName, string TargetPtName, double TakeStackThem = 0)
        {
            bool[,] takeInfo = (bool[,])takeMaterialsInfo.Clone();
            NPoint initPt = new NPoint();
            NPoint standPt = new NPoint();
            NPoint targetPt = new NPoint();

            initPt.name = UpPtName;
            m_motion.GetPoint(stationId, ref initPt);
            standPt.name = DownPtName;
            m_motion.GetPoint(stationId, ref standPt);
            targetPt.name = TargetPtName;
            m_motion.GetPoint(stationId, ref targetPt);

            for (int col = 0; col < takeInfo.GetLength(1); col++) 
            {
                if (takeInfo[nozzleRow, col] == true)
                {
                    targetPt.pos[col] = standPt.pos[col] + TakeStackThem; // 给下降高度
                }
                else
                {
                    targetPt.pos[col] = initPt.pos[col];  //给安全高度
                }
            }
            m_motion.SetPoint(stationId, targetPt);
        }
        /// <summary>
        /// 动态设置吸嘴工作点位
        /// </summary>
        /// <param name="stationId"></param>
        /// <param name="nozzleRow"></param>
        public void SetLoadNozzleWorkPoint_ByNgPos(List<string> ngPoss)
        {
            bool[,] takeInfo = new bool[TrayManager.GetInstance().m_LoadNozzle._Row, TrayManager.GetInstance().m_LoadNozzle._Col];
            double TakeStackThem = HandlerInfo.Instance._UnitSetInfo._LoadULoadArmInfo._LoadArmInfo._TakeStackThem;
            foreach (var item in ngPoss)
            {
                var rowCol = TrayManager.GetInstance().m_LoadNozzle.NumToRowCol(Convert.ToInt16(item));
                if (rowCol.HasValue)
                {
                    (short row, short col) = rowCol.Value;
                    takeInfo[row, col] = true;
                }
            }
            SetNozzleWorkPoint(3, 0, takeInfo, "初始位", "上料料盘取放料基准点", "上料料盘取放料点", TakeStackThem);
            SetNozzleWorkPoint(4, 1, takeInfo, "初始位", "上料料盘取放料基准点", "上料料盘取放料点", TakeStackThem);
        }


        /// <summary>
        /// 是否在某个点位附近  
        /// </summary>
        /// <returns></returns>
        public bool IsNearPoint(short stationId,string pointName,ushort AxisNumber)
        {
            double Distance = 0.1;
            NPoint point = new NPoint();
            point.index = -1;
            m_motion.GetPoint(stationId, ref point);

            NPoint point1 = new NPoint();
            point1.name = pointName;

            for (int axis = 0; axis < AxisNumber; axis++)
            {
                if (Math.Abs(point.pos[axis] - point1.pos[axis]) > Distance) 
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 上料区域是否无料
        /// </summary>
        /// <returns></returns>
        public bool LoadAreaIsEmpty()
        {
            if (TrayManager.GetInstance().m_LoadTray.TrayIsEmpty() &&
                TrayManager.GetInstance().m_LoadRotateTray.TrayIsEmpty()&&
                TrayManager.GetInstance().m_TempTray1.TrayIsEmpty() &&
                TrayManager.GetInstance().m_TempTray2.TrayIsEmpty() &&
                TrayManager.GetInstance().m_LoadNozzle.NozzleArrIsEmpty()
                )
            {
                return true; 
            }
            return false;
        }

      
        /// <summary>
        /// 飞拍
        /// </summary>
        /// <param name="type"></param>
        public void FrontCar_FryCCD_Function(FryType type)
        {
            ushort slaveid = 1008;
            string StationName = "前梭车X";
            int pulse_num = 500;//脉冲当量
            string[] pointName = { "飞拍1", "飞拍2", "飞拍3", "飞拍4" };
            PolarityComparison workComplareMode = PolarityComparison.Positive_Direction;
            DO Doi = DO.DO1;
            short id = m_motion.GetStationIDByName(StationName);
            if (FryType.Start == type)
            {
                if (_FrontCar_CCD == null)
                {
                    _FrontCar_CCD = new FryCCD_ByDriver(slaveid);
                }
                foreach (var name in pointName)
                {
                    NPoint nPoint_get = new NPoint();
                    nPoint_get.name = name;
                    m_motion.GetPoint(id, ref nPoint_get);
                    if (!_FrontCar_CCD.isContainPoint((int)nPoint_get.pos[0] * pulse_num)) 
                    {
                        _FrontCar_CCD.ClearPoint();
                        break;
                    }
                }
                if (!_FrontCar_CCD.isExiistPoint)
                {
                    _FrontCar_CCD.ClearPoint();
                    NPoint nPoint = new NPoint();
                    for (int K = 0; K < pointName.Count(); K++)
                    {
                        nPoint.name = pointName[K];
                        m_motion.GetPoint(id, ref nPoint);
                        _FrontCar_CCD.AddPoint((int)nPoint.pos[0] * pulse_num, workComplareMode, Doi);
                    }
                }

                NPoint nPoint1 = new NPoint();
                nPoint1.index = -1;
                m_motion.GetPoint(id, ref nPoint1);//获取当前工站位置
                //开始飞拍
                _FrontCar_CCD.StartRun((int)nPoint1.pos[0] * pulse_num);
            }
            else if (FryType.End == type) 
            {
                if (_FrontCar_CCD != null)
                {
                    _FrontCar_CCD.StopRun();
                }
            }
        }

    }

	public class StationData
	{
		public int _total;
		public int _ok;
		public int _ng;
		public double _yeild;
		public double _ct;

		public StationData()
		{
			_total = 0;
			_ok = 0;
			_ng = 0;
			_yeild = 0;
			_ct = 0;
		}

		public void StDataReset(StationData stdata)
		{
			stdata._total = 0;
			stdata._ok = 0;
			stdata._ng = 0;
			stdata._yeild = 0;
			stdata._ct = 0;
            
		}
	}
   
}