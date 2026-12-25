using Volo.Abp.Application.Services;

namespace LINGYUN.Abp.Rcs;
public abstract class RcsApplicationServiceBase : ApplicationService
{
    protected RcsApplicationServiceBase()
    {
        LocalizationResource = typeof(AbpRcsApplicationModule);
        ObjectMapperContext = typeof(AbpRcsApplicationModule);
    }
}
