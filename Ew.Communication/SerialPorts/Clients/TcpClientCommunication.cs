using Ew.Communication.Interfaces;
using Ew.Communication.Models;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ew.Communication.SerialPorts.Clients
{
    public class TcpClientCommunication : ICommunicationProtocol
    {
        public bool IsConnected => throw new NotImplementedException();

        public bool Connect()
        {
            throw new NotImplementedException();
        }

        public bool Disconnect()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public int Query(byte[] sendData, out byte[] receiveData, int timeout = 1000)
        {
            throw new NotImplementedException();
        }

        public string Read(int deviceAddress)
        {
            throw new NotImplementedException();
        }

        public int Received(out byte[] data, int timeout = 1000)
        {
            throw new NotImplementedException();
        }

        public int Send(byte[] data)
        {
            throw new NotImplementedException();
        }

        public void Write(int deviceAddress, string command)
        {
            throw new NotImplementedException();
        }
    }
}
