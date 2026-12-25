using LINGYUN.Abp.DataProtection;
using LINGYUN.Abp.Exporter;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Rcs;

[DependsOn(
    typeof(AbpDddApplicationModule),
    typeof(AbpDataProtectionModule),
    typeof(AbpRcsDomainModule),
    typeof(AbpExporterApplicationModule),
    typeof(AbpRcsApplicationContractsModule))]
public class AbpRcsApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<AbpRcsApplicationModule>();
    }
}
