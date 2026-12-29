using System;
using System.Collections.Generic;
using System.Text;
using TouchSocket.Sockets;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface IRobotTcpProvider : ITransientDependency// ISingletonDependency
{
    Task<TcpClient> Setup();
    //Task<WaitingTcpClient> GetWaitingTcpClient();
    //Task<WaitingOptions> GetWaitingOptions();
    //Task<byte[]> GetRequestData<T>(ReqTBase<T> reqBase);
    //byte[] RemoveHeadSpan(byte[] data, int n);
    Task<T> SendThenResponseAsync<T>(IPHost iPHost, byte[] requestData);

}
