using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.DependencyInjection;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public interface INavigationProvider : ITransientDependency// ISingletonDependency
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<RobotTaskGoTargetRes> GoTarget(ReqTBase<RobotTaskGoTargetReq> input);

    /// <summary>
    /// 编号: 3066 (0x0BFA)
    /// 指定路径导航
    /// 通常这个api需要配合查询机器人任务状态，来查询当前机器人到点状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<RobotTaskGoTargetListRes> GoTargetList(ReqTBase<RobotTaskGoTargetListReq> input);
    /// <summary>
    /// - 编号: 3053 (0x0BED)
    /// 获取路径导航的路径
    /// </summary>
    /// <returns></returns>
    Task<RobotTaskTargetPathRes> GetTargetPath(ReqTBase<RobotTaskTargetPathReq> input);

}
