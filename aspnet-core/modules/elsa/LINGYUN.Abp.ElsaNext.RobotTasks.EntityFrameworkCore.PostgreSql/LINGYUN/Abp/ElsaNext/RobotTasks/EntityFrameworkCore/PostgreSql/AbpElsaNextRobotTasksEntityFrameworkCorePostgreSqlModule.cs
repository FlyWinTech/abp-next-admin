using Elsa.Persistence.EFCore;
using Elsa.RobotTasks.Persistence.EFCore.Features;
using Elsa.RobotTasks.Persistence.EFCore.PostgreSql.Extensions;
using LINGYUN.Abp.ElsaNext.EntityFrameworkCore.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.EntityFrameworkCore.PostgreSql;

[DependsOn(typeof(AbpElsaNextRobotTasksEntityFrameworkCoreModule))]
public class AbpElsaNextRobotTasksEntityFrameworkCorePostgreSqlModule : AbpModule
{
    private const string DefaultConnectionString = "Host=127.0.0.1;Database=elsa;Username=postgres;Password=123qwe;";
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        if (context.IsElsaFeatureEnabled("RobotTasks:EfCore:PostgreSql"))
        {
            PreConfigure<EFCoreRobotTasksPersistenceFeature>(efCore =>
            {
                efCore.UsePostgreSql(sp =>
                {
                    var configuration = sp.GetRequiredService<IConfiguration>();
                    return
                        configuration["Elsa:RobotTasks:EfCore:PostgreSql:ConnectionString"]
                        ?? configuration.GetConnectionStringOrDefault("Workflow")
                        ?? DefaultConnectionString;
                });
            });
        }
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddScoped<IEntityModelCreatingHandler, FixForPostgreSql>();
    }
}
