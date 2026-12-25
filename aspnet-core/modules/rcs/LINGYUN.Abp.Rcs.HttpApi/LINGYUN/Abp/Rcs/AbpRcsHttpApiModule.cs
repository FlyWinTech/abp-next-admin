using LINGYUN.Abp.Rcs.Localization;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.Localization;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Rcs;

[DependsOn(
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpRcsApplicationContractsModule))]
public class AbpRcsHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(AbpRcsHttpApiModule).Assembly);
        });

        PreConfigure<AbpMvcDataAnnotationsLocalizationOptions>(options =>
        {
            options.AddAssemblyResource(
                typeof(RcsResource),
                typeof(AbpRcsApplicationContractsModule).Assembly);
        });
    }
}
