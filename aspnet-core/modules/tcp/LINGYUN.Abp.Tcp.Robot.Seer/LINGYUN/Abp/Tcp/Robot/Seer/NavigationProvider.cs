using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class NavigationProvider : INavigationProvider
{
    private readonly IConfigureProvider _configureProvider;

    public NavigationProvider(IConfigureProvider configureProvider)
    {
        _configureProvider = configureProvider;
    }

    public async Task<RobotTaskTargetPathRes> GetTargetPath(ReqTBase<RobotTaskTargetPathReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        throw new NotImplementedException();
    }

    public async Task<RobotTaskGoTargetRes> GoTarget(ReqTBase<RobotTaskGoTargetReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        throw new NotImplementedException();
    }

    public async Task<RobotTaskGoTargetListRes> GoTargetList(ReqTBase<RobotTaskGoTargetListReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        throw new NotImplementedException();
    }
}
