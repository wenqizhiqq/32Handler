using Ew.Communication.Interfaces;
using Ew.Communication.Models;
using Ew.Communication.SerialPorts.Clients;
using EW.Hanlder.Common.Log4Nets;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ew.Communication.SerialPorts
{
    public class SerialPortCommunication : ICommunicationProtocol
    { 
        public SerialPortCommunication(CommunicationInfo tCP_Communication)
        {
            _portName = tCP_Communication.PortName;
            _baudRate = tCP_Communication.BaudRate;
            _parity = tCP_Communication.Parity;
            _dataBits = tCP_Communication.DataBits;
            _stopBits = tCP_Communication.StopBits;
            _writeTimeOut = tCP_Communication.WriteTimeOut;
            _readTimeOut = tCP_Communication.ReadTimeout;
        }


        #region 基础变量
        private SerialPort _serialPort;
        private string _portName;
        private int _baudRate;
        private Parity _parity;
        private int _dataBits;
        private StopBits _stopBits;
        private Handshake _handshake;
        private int _writeTimeOut = 1000;
        private int _readTimeOut = 1000;
        public bool IsConnected => _serialPort?.IsOpen ?? false;

        /// <summary>
        /// 串口连接状态改变事件
        /// </summary>
        public event EventHandler<bool> ConnectionStatusChanged;

        /// <summary>
        /// 数据接收事件
        /// </summary>
        public event EventHandler<string> DataReceived;
        #endregion
          
        public bool Connect()
        {
            try
            {
                if (_serialPort == null)
                {
                    _serialPort = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits)
                    {
                        Handshake = _handshake,
                        ReadTimeout = _readTimeOut,
                        WriteTimeout = _writeTimeOut
                    };
                    _serialPort.DataReceived += SerialPort_DataReceived;
                }
                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    ConnectionStatusChanged?.Invoke(this, true);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"SerialPort打开异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
                return false;
            }
        }

        public bool Disconnect()
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    ConnectionStatusChanged?.Invoke(this, false);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"SerialPort断开异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
                return false;
            }
        }

        public void Dispose()
        {
            try
            {

                if (_serialPort != null)
                {
                    // if (_serialPort.IsOpen)
                    //{
                    _serialPort.Close();
                    // }
                    _serialPort.Dispose();
                    _serialPort = null;
                }

            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"SerialPort释放异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
            }
        }

        public int Query(byte[] sendData, out byte[] receiveData, int timeout = 1000)
        {
            int rData = 0;
            receiveData = Array.Empty<byte>();
            try
            {
                if (Send(sendData) <= 0)
                {
                    return -1;
                }
                rData = Received(out receiveData, timeout);
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"Query查询数据异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
            }

            return rData;
        }

        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="data"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public int Received(out byte[] data, int timeout = 1000)
        {
            data = Array.Empty<byte>();
            if (!IsConnected)
            {
                return -1;
            }

            try
            {
                _serialPort.ReadTimeout = timeout;
                var buffer = new byte[_serialPort.BytesToRead];
                int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);
                data = buffer;
                return bytesRead;
            }
            catch (TimeoutException)
            {
                return 0;
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"Received数据异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
                return -1;
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public int Send(byte[] data)
        {
            if (!IsConnected)
            {
                return -1;
            }

            try
            {
                _serialPort.Write(data, 0, data.Length);
                return data.Length;
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"Send数据异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
                return -1;
            }
        }

        /// <summary>
        /// 获取可用串口列表
        /// </summary>
        /// <returns>可用串口名称数组</returns>
        public string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames();
        }

        public void Write(int deviceAddress, string command)
        {
            throw new NotImplementedException();
        }

        public string Read(int deviceAddress)
        {
            if (!IsConnected)
            {
                return "";
            }
            try
            {
                return _serialPort.ReadExisting();
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"读取数据异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
                return string.Empty;
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(100); // 等待数据接收完成
                string receivedData = _serialPort.ReadExisting();
                DataReceived?.Invoke(this, receivedData);
            }
            catch (Exception ex)
            {
                LogHelper.Error(MethodBase.GetCurrentMethod().DeclaringType, $"SerialPort_DataReceived数据异常：{ex.Message}\r\nStackTrace:{ex.StackTrace}");
            }
        }
    }

}
