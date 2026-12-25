using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface IConfigureProvider : ISingletonDependency
{
    Task<RobotConfigLockRes> Lock(ReqTBase<RobotConfigLockReq> input);
    Task<RobotConfigUnLockRes> UnLock(ReqTBase<RobotConfigUnLockReq> input);

}
