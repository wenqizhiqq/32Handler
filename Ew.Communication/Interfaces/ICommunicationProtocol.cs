using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Communication.Interfaces
{
    /// <summary>
    ///  通用通信接口定义
    /// </summary>
    public interface ICommunicationProtocol : IDisposable
    {
        /// <summary>
        /// 连接状态
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 打开连接
        /// </summary>
        /// <returns>是否成功</returns>
        bool Connect();

        /// <summary>
        /// 关闭连接
        /// </summary>
        bool Disconnect();

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data">要发送的数据</param>
        /// <returns>是否成功</returns>
        int Send(byte[] data);

        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="timeout">超时时间(毫秒)</param>
        /// <returns>接收到的数据</returns>
        int Received(out byte[] data, int timeout = 1000);

        int Query(byte[] sendData, out byte[] receiveData, int timeout = 1000);
         
        void Write(int deviceAddress, string command);

        string Read(int deviceAddress);
    }
}
