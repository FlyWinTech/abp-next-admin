using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TouchSocket.Core;
using Volo.Abp;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ConfigureProvider : IConfigureProvider
{
    private readonly IStatusProvider _statusProvider;
    private readonly IRobotTcpProvider _robotTcpProvider;
    private const int port = 19207;

    public ConfigureProvider(IStatusProvider statusProvider, IRobotTcpProvider robotTcpProvider)
    {
        _statusProvider = statusProvider;
        _robotTcpProvider = robotTcpProvider;
    }

    public async Task<RobotConfigLockRes> Lock(ReqTBase<RobotConfigLockReq> input)
    {
        var currentLock = await _statusProvider.CurrentLock(new ReqTBase<RobotStatusCurrentLockReq> { RobotIp = input.RobotIp });
        if (!currentLock.Locked || currentLock.Nick_Name != "srd-seer-mizhan")
        {
            input.Head = "5A 01 00 01 00 00 00 1F 0F A5 00 00 00 00 00 00";
            input.Data = new RobotConfigLockReq
            {
                nick_name = "srd-seer-mizhan"
            };
            var result = await _robotTcpProvider.SendThenResponseAsync<RobotConfigLockRes>($"{input.RobotIp}:{port}", input.GetRequestData());
            if (result == null || result.ret_code != 0)
            {
                throw new BusinessException(
                    code: result.ret_code.ToString(), message: result.err_msg);
            }
            return result;
        }
        return new RobotConfigLockRes();
    }

    public async Task<RobotConfigUnLockRes> UnLock(ReqTBase<RobotConfigUnLockReq> input)
    {
        var currentLock = await _statusProvider.CurrentLock(new ReqTBase<RobotStatusCurrentLockReq> { RobotIp = input.RobotIp });
        if (!(currentLock.Locked && currentLock.Nick_Name == "srd-seer-mizhan"))
        {
            await this.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp =input.RobotIp });
        }
        input.Head = "5A 01 00 01 00 00 00 00 0F A6 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotConfigUnLockRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        if (result == null || result.ret_code != 0)
        {
            throw new BusinessException(
                code: result.ret_code.ToString(), message: result.err_msg);
        }
        return result;

    }
}
