using Elsa.Extensions;
using Elsa.Features.Services;
using Elsa.RobotTasks.Persistence.EFCore.Extensions;
using Elsa.RobotTasks.Persistence.EFCore.Features;
using LINGYUN.Abp.ElsaNext.EntityFrameworkCore.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.EntityFrameworkCore;

[DependsOn(typeof(AbpElsaNextRobotTasksModule))]
public class AbpElsaNextRobotTasksEntityFrameworkCoreModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        if (context.IsElsaFeatureEnabled("RobotTasks:EfCore"))
        {
            var featureConfig = context.Services.GetPreConfigureActions<EFCoreRobotTasksPersistenceFeature>();
            PreConfigure<IModule>(elsa =>
            {
                elsa.UseRobotTasks(feature =>
                {
                    feature.UseEntityFrameworkCore(efCore =>
                    {
                        featureConfig.Configure(efCore);
                    });
                });
            });
        }
    }
}
