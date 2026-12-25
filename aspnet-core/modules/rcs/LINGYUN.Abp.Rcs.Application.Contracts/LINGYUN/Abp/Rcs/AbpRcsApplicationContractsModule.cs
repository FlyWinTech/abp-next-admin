using LINGYUN.Abp.DataProtection;
using LINGYUN.Abp.Exporter;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Rcs;

[DependsOn(
    typeof(AbpDataProtectionAbstractionsModule),
    typeof(AbpExporterApplicationContractsModule),
    typeof(AbpAuthorizationAbstractionsModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpRcsDomainSharedModule))]
public class AbpRcsApplicationContractsModule : AbpModule
{
}
