using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface IStatusProvider : ITransientDependency// ISingletonDependency
{
    Task<RobotStatusCurrentLockRes> CurrentLock(ReqTBase<RobotStatusCurrentLockReq> input);
    /// <summary>
    /// - 编号: 1020 (0x03FC)
    /// 查询机器人当前的导航状态, 导航站点, 
    /// 导航相关路径(已经经过的站点, 尚未经过的站点)等
    /// </summary>
    /// <param name="input">是否只返回简单数据, true = 是，false = 否，缺省则为否</param>
    /// <returns></returns>
    Task<RobotStatusTaskRes> StatusTask(ReqTBase<RobotStatusTaskReq> input);
}
