using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Communication.Enums
{
    /// <summary>
    /// 通讯协议类型枚举
    /// </summary>
    public enum CommunicationType
    {
        SerialPort,
        TCPClient,
        TCPServer,
        GPIB,
        VISA,
        TTL,
        DIO
    }
}
