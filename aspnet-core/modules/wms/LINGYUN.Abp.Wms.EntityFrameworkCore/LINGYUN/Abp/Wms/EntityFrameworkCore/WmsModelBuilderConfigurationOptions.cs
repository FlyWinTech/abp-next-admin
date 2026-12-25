using JetBrains.Annotations;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace LINGYUN.Abp.Wms.EntityFrameworkCore;
public class WmsModelBuilderConfigurationOptions : AbpModelBuilderConfigurationOptions
{
    public WmsModelBuilderConfigurationOptions(
        [NotNull] string tablePrefix = "",
        [CanBeNull] string? schema = null)
        : base(
            tablePrefix,
            schema)
    {

    }
}
