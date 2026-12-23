using Elsa.Studio.Extensions;
using LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRobotTasksUIHintHandlers(this IServiceCollection services)
    {
        services.AddUIHintHandler<RobotActionTypePickerHandler>();
        services.AddUIHintHandler<NavigationPointTypePickerHandler>();
        return services.AddUIHintHandler<RobotTaskPickerHandler>();
    }
}
