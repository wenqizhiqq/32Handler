using Ew.Communication.Enums;
using Ew.Communication.Interfaces;
using Ew.Communication.Models;
using Ew.Communication.SerialPorts;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Communication.Factorys
{
    public class CommunicationFactory
    {
        private static readonly Lazy<CommunicationFactory> _instance = new Lazy<CommunicationFactory>(() => new CommunicationFactory());
        public static CommunicationFactory Instance => _instance.Value;

        public CommunicationFactory()
        {

        }

        //TCP_CommunicationInfo communicationInfo;
        //public void SetSerialPortCommunication(TCP_CommunicationInfo tCP_Communication)
        //{
        //    communicationInfo=
        //    //_portName = tCP_Communication.PortName;
        //    //_baudRate = tCP_Communication.BaudRate;
        //    //_parity = tCP_Communication.Parity;
        //    //_dataBits = tCP_Communication.DataBits;
        //    //_stopBits = tCP_Communication.StopBits;
        //    //_writeTimeOut = tCP_Communication.WriteTimeOut;
        //    //_readTimeOut = tCP_Communication.ReadTimeout;
        //}

        /// <summary>
        /// 创建通讯协议实例
        /// </summary>
        /// <param name="type">协议类型</param>
        /// <param name="config">配置参数</param>
        /// <returns>通讯协议实例</returns>
        public ICommunicationProtocol Create(CommunicationType type, CommunicationInfo communicationInfo)
        {
            switch (type)
            {
                case CommunicationType.SerialPort:
                    return new SerialPortCommunication(communicationInfo);
                //case CommunicationType.TCPClient:
                //    return new TcpClientProtocol(config);
                //case CommunicationType.TCPServer:
                //    return new TcpServerProtocol(config);
                //case CommunicationType.GPIB:
                //    return new GpibProtocol(config);
                //case CommunicationType.NI4882:
                //    return new Ni4882Protocol(config);
                //case CommunicationType.VISA:
                //    return new VisaProtocol(config);
                //case CommunicationType.TTL:
                //    return new TtlProtocol(config);
                default:
                    throw new ArgumentException("不支持的通讯协议类型");
            }
        }
    }
}
