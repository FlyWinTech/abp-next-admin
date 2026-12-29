using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class NavigationProvider : INavigationProvider
{
    private readonly IConfigureProvider _configureProvider;
    private readonly IRobotTcpProvider _robotTcpProvider;
    private const int port = 19206;

    public NavigationProvider(IConfigureProvider configureProvider, IRobotTcpProvider robotTcpProvider)
    {
        _configureProvider = configureProvider;
        _robotTcpProvider = robotTcpProvider;
    }

    public async Task<RobotTaskTargetPathRes> GetTargetPath(ReqTBase<RobotTaskTargetPathReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        input.Head = "5A 01 00 01 00 00 00 1F 0F A5 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotTaskTargetPathRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        if (result == null || result.ret_code != 0)
        {
            throw new BusinessException(
                code: result.ret_code.ToString(), message: result.err_msg);
        }
        return result;

    }

    public async Task<RobotTaskGoTargetRes> GoTarget(ReqTBase<RobotTaskGoTargetReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        input.Head = "5A 01 00 00 00 00 00 00 0B EB 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotTaskGoTargetRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        if (result == null || result.ret_code != 0)
        {
            throw new BusinessException(
                code: result.ret_code.ToString(), message: result.err_msg);
        }
        return result;
    }

    public async Task<RobotTaskGoTargetListRes> GoTargetList(ReqTBase<RobotTaskGoTargetListReq> input)
    {
        await _configureProvider.Lock(new ReqTBase<RobotConfigLockReq> { RobotIp = input.RobotIp });
        input.Head = "5A 01 00 01 00 00 00 00 0B FA 00 00 00 00 00 00";
        var result = await _robotTcpProvider.SendThenResponseAsync<RobotTaskGoTargetListRes>($"{input.RobotIp}:{port}", input.GetRequestData());
        if (result == null || result.ret_code != 0)
        {
            throw new BusinessException(
                code: result.ret_code.ToString(), message: result.err_msg);
        }
        return result;

    }
}
