using JetBrains.Annotations;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace LINGYUN.Abp.Rcs.EntityFrameworkCore;
public class RcsModelBuilderConfigurationOptions : AbpModelBuilderConfigurationOptions
{
    public RcsModelBuilderConfigurationOptions(
        [NotNull] string tablePrefix = "",
        [CanBeNull] string? schema = null)
        : base(
            tablePrefix,
            schema)
    {

    }
}
