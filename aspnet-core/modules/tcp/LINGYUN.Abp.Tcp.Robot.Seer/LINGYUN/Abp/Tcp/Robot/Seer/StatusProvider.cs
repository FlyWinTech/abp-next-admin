using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TouchSocket.Core;
using TouchSocket.Sockets;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class StatusProvider : IStatusProvider
{
    private readonly IRobotTcpProvider _robotTcpProvider;
    private const int port = 19204;
    public StatusProvider(IRobotTcpProvider robotTcpProvider)
    {
        _robotTcpProvider = robotTcpProvider;
    }
    public async Task<RobotStatusCurrentLockRes> CurrentLock(ReqTBase<RobotStatusCurrentLockReq> input)
    {
        input.Head = "5A 01 00 01 00 00 00 00 04 24 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotStatusCurrentLockRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        return result;
    }
    public async Task<RobotStatusTaskRes> StatusTask(ReqTBase<RobotStatusTaskReq> input)
    {
        input.Head = "5A 01 00 01 00 00 00 00 03 FC 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotStatusTaskRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        if (result == null || result.ret_code != 0)
        {
            throw new BusinessException(
                code: result.ret_code.ToString(), message: result.err_msg);
        }
        return result;
    }
}
