using Elsa.Features.Services;
using LINGYUN.Abp.ElsaNext.RobotTasks.Features;
using System;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Extensions;

public static class ModuleExtensions
{
    public static IModule UseAbpRobotTasks(this IModule configuration, Action<RobotTasksFeature>? configure = null)
    {
        configuration.Configure(configure);
        return configuration;
    }
}
