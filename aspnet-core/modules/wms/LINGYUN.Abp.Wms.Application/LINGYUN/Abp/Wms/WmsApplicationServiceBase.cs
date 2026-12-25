using Volo.Abp.Application.Services;

namespace LINGYUN.Abp.Wms;
public abstract class WmsApplicationServiceBase : ApplicationService
{
    protected WmsApplicationServiceBase()
    {
        LocalizationResource = typeof(AbpWmsApplicationModule);
        ObjectMapperContext = typeof(AbpWmsApplicationModule);
    }
}
