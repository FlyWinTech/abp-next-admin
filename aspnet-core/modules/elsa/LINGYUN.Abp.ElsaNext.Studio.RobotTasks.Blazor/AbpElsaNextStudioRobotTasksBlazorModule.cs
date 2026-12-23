using LINGYUN.Abp.ElsaNext.Studio.Blazor;
using LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Extensions;
using LINGYUN.Abp.ElsaNext.RobotTasks;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor;

[DependsOn(
    typeof(AbpElsaNextRobotTasksModule),
    typeof(AbpElsaNextStudioBlazorModule))]
public class AbpElsaNextStudioRobotTasksBlazorModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddRobotTasksUIHintHandlers();
    }
}
