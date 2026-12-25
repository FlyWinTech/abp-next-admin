using LINGYUN.Abp.DataProtection;
using LINGYUN.Abp.Exporter;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Wms;

[DependsOn(
    typeof(AbpDddApplicationModule),
    typeof(AbpDataProtectionModule),
    typeof(AbpWmsDomainModule),
    typeof(AbpExporterApplicationModule),
    typeof(AbpWmsApplicationContractsModule))]
public class AbpWmsApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddMapperlyObjectMapper<AbpWmsApplicationModule>();
    }
}
