using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using HslCommunication;
using HslCommunication.ModBus;

namespace NsDemo
{
	public class AcceleratModelHelper
	{
		ModbusTcpNet _modbus;
		bool _bInit;
		bool _bRunning;
		int _dataAddr;

		/// <summary>
		/// 采样成功事件
		/// </summary>
		public event Action Sampled;

		/// <summary>
		/// 采样完成或结束事件
		/// </summary>
		public event Action Done;

		/// <summary>
		/// 积分出来的路程
		/// </summary>
		public double Journey { get; private set; }

		/// <summary>
		/// 速度采样间隔时间(ms)
		/// </summary>
		public int SamplingTimespin { get; set; }

		/// <summary>
		/// 当前经历的采样时间(ms)
		/// </summary>
		public int SamplingTimes { get; private set; }
		
		/// <summary>
		/// 初始化, 本机作为客户端
		/// </summary>
		/// <param name="ip">服务器ip地址</param>
		/// <param name="port">服务器端口</param>
		/// <param name="dataAddr">传输数据地址</param>
		/// <returns></returns>
		public int Init(string ip, int port, int dataAddr)
		{
			int res = 1;
			Journey = 0;
			SamplingTimes = 0;
			_dataAddr = dataAddr;
			SamplingTimespin = 5;
			_bInit = false;
			_bRunning = false;
			_modbus = new ModbusTcpNet(ip, port);
			_modbus.ConnectTimeOut = 100;
			var ret = _modbus.ConnectServer();
			if (ret.IsSuccess)
			{
				_bInit = true;
				res = 0;
			}
			return res;
		}

		/// <summary>
		/// 启动采样
		/// </summary>
		/// <param name="samplingTimes">采样总时间</param>
		public void Start(int samplingTimes = 200)
		{
			if (_bInit && !_bRunning)
			{
				SamplingTimes = 0;
				Journey = 0;
				_bRunning = true;
				new Thread(new ThreadStart(() => MonitThread(samplingTimes))).Start();
			}
		}

		/// <summary>
		/// 终止采样
		/// </summary>
		public void Stop()
		{
			if (_bInit)
			{
				_bRunning = false;
			}
		}

		private void MonitThread(int samplingTimes)
		{
			int iTime = 0;
			double journey = 0, simp = 1000 / SamplingTimespin;
			while (_bRunning)
			{
				if (iTime++ >= SamplingTimespin)
				{
					try
					{
						var res = _modbus.ReadFloat(_dataAddr.ToString());
						if (res.IsSuccess)
						{
							journey += res.Content / simp;
							Journey = journey / 1000.0;
							if (Sampled != null) Sampled.Invoke();
						}
						else
						{//错误

						}
					}
					catch (Exception)
					{//异常

					}
					iTime = 0;
				}
				if (SamplingTimes++ > samplingTimes)
				{
					break;
				}
				Thread.Sleep(1);
			}
			if (Done != null) Done.Invoke();
		}
	}
}
