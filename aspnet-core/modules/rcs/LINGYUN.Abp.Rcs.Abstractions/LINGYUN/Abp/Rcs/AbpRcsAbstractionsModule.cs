using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Rcs;

[DependsOn(
    typeof(AbpDddApplicationModule))]
public class AbpRcsAbstractionsModule : AbpModule
{
    
}
