using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface IStatusProvider : ISingletonDependency
{
    Task<RobotStatusCurrentLockRes> CurrentLock(ReqTBase<RobotStatusCurrentLockReq> input);

}
