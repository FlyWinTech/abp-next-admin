using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Services;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class StatusProvider : IStatusProvider
{
    public Task<RobotStatusCurrentLockRes> CurrentLock(ReqTBase<RobotStatusCurrentLockReq> input)
    {
        throw new NotImplementedException();
    }

    public Task<RobotStatusTaskRes> StatusTask(ReqTBase<RobotStatusTaskReq> input)
    {
        throw new NotImplementedException();
    }
}
