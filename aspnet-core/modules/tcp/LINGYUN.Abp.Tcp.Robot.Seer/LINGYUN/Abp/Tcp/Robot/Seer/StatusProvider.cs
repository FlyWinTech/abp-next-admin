using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TouchSocket.Core;
using TouchSocket.Sockets;
using Volo.Abp.Domain.Services;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class StatusProvider : IStatusProvider
{
    private readonly IRobotTcpProvider _robotTcpProvider;
    public StatusProvider(IRobotTcpProvider robotTcpProvider)
    {
        _robotTcpProvider = robotTcpProvider;
    }
   

    public async Task<RobotStatusCurrentLockRes> CurrentLock(ReqTBase<RobotStatusCurrentLockReq> input)
    {
        input.Head = "5A 01 00 01 00 00 00 00 04 24 00 00 00 00 00 00";
        //var _tcpClient = await _robotTcpProvider.Setup();
        //var _client = _tcpClient.CreateWaitingClient();

        //_tcpClient.Logger.Log(LogLevel.Info, null, "客户端成功连接", null);

        //var _client = new WaitingTcpClient();
        //await _client.ConnectAsync("tcp://192.168.1.69:19204");
        //#region WaitingClient筛选函数重新触发插件
        //var waitingOptions = new WaitingOptions()
        //{
        //    FilterFuncAsync = async (response) =>
        //    {
        //        var byteBlock = response.Memory;
        //        var requestInfo = response.RequestInfo;

        //        if (true)//如果满足某个条件，则响应WaitingClient
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            //否则
        //            //数据不符合要求，waitingClient继续等待
        //            //如果需要在插件中继续处理，在此处触发插件
        //            //await _client.PluginManager.RaiseAsync(typeof(ITcpReceivedPlugin), _client, new ReceivedDataEventArgs(byteBlock, requestInfo));

        //            return false;
        //        }
        //    }
        //};
        //#endregion
        var _client = await _robotTcpProvider.GetWaitingTcpClient();
        var waitingOptions = await _robotTcpProvider.GetWaitingOptions();
        CancellationTokenSource cts = new CancellationTokenSource(5000);
        using var response = await _client.SendThenResponseAsync(input.GetRequestData(), waitingOptions, cancellationToken: cts.Token);
        var a = _robotTcpProvider.RemoveHeadSpan(response.Memory.ToArray(), 16).ToString(Encoding.UTF8);
        //_tcpClient.Logger.Log(LogLevel.Info, null, $"客户端接收到信息：{response.Memory.Span.ToString(Encoding.UTF8)}", null);
        throw new NotImplementedException();
    }

    public Task<RobotStatusTaskRes> StatusTask(ReqTBase<RobotStatusTaskReq> input)
    {
        throw new NotImplementedException();
    }
}
