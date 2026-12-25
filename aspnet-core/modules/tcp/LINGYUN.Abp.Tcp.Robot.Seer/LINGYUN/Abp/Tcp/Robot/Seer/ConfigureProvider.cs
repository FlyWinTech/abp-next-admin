using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ConfigureProvider : IConfigureProvider
{
    private readonly IStatusProvider _statusProvider;

    public ConfigureProvider(IStatusProvider statusProvider)
    {
        _statusProvider = statusProvider;
    }

    public async Task<RobotConfigLockRes> Lock(ReqTBase<RobotConfigLockReq> input)
    {
        var currentLock = await _statusProvider.CurrentLock(new ReqTBase<RobotStatusCurrentLockReq> { RobotIp = input.RobotIp });
        if (!currentLock.Locked || currentLock.Nick_Name != "srd-seer-mizhan")
        {
            return new RobotConfigLockRes();
        }
        return new RobotConfigLockRes();
    }

    public async Task<RobotConfigUnLockRes> UnLock(ReqTBase<RobotConfigUnLockReq> input)
    {
        var currentLock = await _statusProvider.CurrentLock(new ReqTBase<RobotStatusCurrentLockReq> { RobotIp = input.RobotIp });
        if (currentLock.Locked && currentLock.Nick_Name == "srd-seer-mizhan")
        {
            return new RobotConfigUnLockRes();
        }
        await this.UnLock(new ReqTBase<RobotConfigUnLockReq> { RobotIp=input.RobotIp });
        return new RobotConfigUnLockRes();

    }
}
