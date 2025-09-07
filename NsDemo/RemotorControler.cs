using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace NsDemo
{
	public enum EMSpeed
	{
		LOW,
		MID,
		HIGH
	}

	public enum RemoteKey
	{
		NULL = 0,	//没有按键按下
		RUN = 1,
		STOP,
		RESET,
		LOCK,
		SIMULATE,
		GLUE,
		UP,
		LOCATE,
		TEACH,
		DOWN,
		RP,
		YP,
		ZP,
		XN,
		SPEED,
		XP,
		RN,
		YN,
		ZN,
		PSTART,
		PARC,
		PLINE,
		PEND,
		INSERT,
		SINGLE,
		F1,
		F2,
		F3
	}

	public enum Light
	{
		LIGHT_LOCK = 0,
		LIGHT_START = 1,
		LIGHT_STOP = 2,
		LIGHT_LOW = 4,
		LIGHT_MID = 5,
		LIGHT_HIGH = 7,
	}

    public delegate void ControlerStatusCallBack(bool OnLine);

    public delegate void KeyStatusCallBack(RemoteKey k, bool KeyDown, double dval = 0);

	public class RemotorControler
	{
		[DllImport("PHBX.dll", CallingConvention = CallingConvention.StdCall)]
		static extern int XOpen(IntPtr parent);

		[DllImport("PHBX.dll")]
		static extern void Xinit();

		[DllImport("PHBX.dll")]
		static extern void XClose();

		[DllImport("PHBX.dll", CallingConvention = CallingConvention.StdCall)]
		static extern int XSendOutput(byte[] mapData, byte[] length);

		const int WM_NOTIFY = 1024 + 177;
		const int WM_USBLST = 1024 + 178;
		const int WM_DEVLST = 1024 + 179;
		const int WM_DEVSLP = 1024 + 180;

		IntPtr m_pParent;

		byte m_lightStatus = 0;

		EMSpeed m_spCur = EMSpeed.LOW;

		bool m_bLock, m_bOnLine;

		RemoteKey m_kCur = RemoteKey.NULL;

		KeyStatusCallBack m_dKSCB;

		ControlerStatusCallBack m_dCSCB;

		/// <summary>
		/// 父窗口必须继承IMessageFilter接口, 在构造函数增加Application.AddMessageFilter(this);语句
		/// 重写PreFilterMessage方法, 在PreFilterMessage方法里调用MessageProcess成员方法
		/// </summary>
		/// <param name="parent">父窗口的句柄</param>
		/// <param name="dKSCB">按键状态回调</param>
		/// <param name="dCSCB">手柄在线状态回调</param>
		public RemotorControler(IntPtr parent, KeyStatusCallBack dKSCB, ControlerStatusCallBack dCSCB)
		{
			m_pParent = parent;
			if (dKSCB != null) m_dKSCB = new KeyStatusCallBack(dKSCB);
			if (dCSCB != null) m_dCSCB = new ControlerStatusCallBack(dCSCB);
		}

		public int Open()
		{
			int ret = 0;
			try
			{
				Xinit();
				ret = XOpen(m_pParent);
				if (ret != 0)
				{
					return -1;
				}
				SetSpeedLight(m_spCur);
			}
			catch (Exception)
			{
				return -1;
			}
			return 0;
		}

		public void Close()
		{
			try
			{
				UpdateLightStatus(0);
				XClose();
			}
			catch (Exception)
			{
			}
		}

		public void MessageProcess(int msg, long lParam)
		{
			if (msg == WM_NOTIFY)
			{//上线
				if (!m_bOnLine)
				{
					m_bOnLine = !m_bOnLine;
					if (m_dCSCB != null)
					{
						m_dCSCB.Invoke(m_bOnLine);
					}
				}
				ProcessKey((RemoteKey)(lParam & 0xff));
			}
			else if (msg == WM_DEVLST)
			{//断线
				if (m_bOnLine)
				{
					m_bOnLine = !m_bOnLine;
					if (m_dCSCB != null)
					{
						m_dCSCB.Invoke(m_bOnLine);
					}
				}
			}
			else if (msg == WM_USBLST)
			{//断线
				if (m_bOnLine)
				{
					m_bOnLine = !m_bOnLine;
					if (m_dCSCB != null)
					{
						m_dCSCB.Invoke(m_bOnLine);
					}
				}
			}
			else if (msg == WM_DEVSLP)
			{//断线
				if (m_bOnLine)
				{
					m_bOnLine = !m_bOnLine;
					if (m_dCSCB != null)
					{
						m_dCSCB.Invoke(m_bOnLine);
					}
				}
			}
		}

		public void SetSpeedLight(EMSpeed sp)
		{
			Light l = Light.LIGHT_HIGH;
			switch (sp)
			{
				case EMSpeed.LOW:
					l = Light.LIGHT_LOW;
					break;
				case EMSpeed.MID:
					l = Light.LIGHT_MID;
					break;
				case EMSpeed.HIGH:
					l = Light.LIGHT_HIGH;
					break;
				default:
					break;
			}

			m_lightStatus = (byte)(m_lightStatus & 0x4F);//0100 1111

			LightCtrl(l, true);

			m_spCur = sp;
		}

		private int UpdateLightStatus(byte status)
		{
			byte[] sta = { status };
			byte[] len = { 2 };
			try
			{
				if (XSendOutput(sta, len) != 0) return -1;
			}
			catch (Exception)
			{
				return -1;
			}
			return 0;
		}

		public void LightCtrl(Light l, bool open = false)
		{
			int x = (int)l;
			x = 1 << x;
			byte b = (byte)~(byte)x;
			if (open)
			{
				m_lightStatus = (byte)(m_lightStatus | x);
			}
			else
			{
				m_lightStatus = (byte)(m_lightStatus & b);
			}
			UpdateLightStatus(m_lightStatus);
		}

		public void ProcessKey(RemoteKey k)
		{
			if (k != m_kCur)
			{
				if (k != RemoteKey.NULL && m_kCur == RemoteKey.NULL)
				{//按键按下
					m_kCur = k;
					if (m_kCur == RemoteKey.LOCK)
					{
						m_bLock = !m_bLock;
						LightCtrl(Light.LIGHT_LOCK, m_bLock);
					}
					else
					{
						if (!m_bLock)
						{
							ProcessKey(k, true);
						}
					}
				}
				else if (k == RemoteKey.NULL && m_kCur != RemoteKey.NULL)
				{//按键抬起
					if (!m_bLock)
					{
						ProcessKey(m_kCur, false);
					}
					m_kCur = k;
				}
			}
		}

		private void ProcessKey(RemoteKey k, bool status, int dval = 0)
		{
			if (m_dKSCB != null)
			{
				m_dKSCB(k, status, dval);
			}
			switch (k)
			{
				case RemoteKey.RUN:
					LightCtrl(Light.LIGHT_START, status);
					break;
				case RemoteKey.STOP:
					LightCtrl(Light.LIGHT_STOP, status);
					break;
				case RemoteKey.SPEED:
					if (status)
					{
						if (m_spCur == EMSpeed.LOW)
						{
							SetSpeedLight(EMSpeed.MID);
						}
						else if (m_spCur == EMSpeed.MID)
						{
							SetSpeedLight(EMSpeed.HIGH);
						}
						else if (m_spCur == EMSpeed.HIGH)
						{
							SetSpeedLight(EMSpeed.LOW);
						}
					}
					if (m_dKSCB != null)
					{
						m_dKSCB(k, status, (int)m_spCur);
					}
					break;
			}
		}
	}
}
