using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface IOtherProvider: ISingletonDependency
{
    Task<RobotOtherSetDORes> SetDO(ReqTBase<RobotOtherSetDOReq> input);
    Task<RobotOtherSetDOSRes> SetDOS(ReqTBase<RobotOtherSetDOSReq> input);
    Task<RobotOtherGetDIRes> GetDI(ReqTBase<RobotOtherGetDIReq> input);
}
