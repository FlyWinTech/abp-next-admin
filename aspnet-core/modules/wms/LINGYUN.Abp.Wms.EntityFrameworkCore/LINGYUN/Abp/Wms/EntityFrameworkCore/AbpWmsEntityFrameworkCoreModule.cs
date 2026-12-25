using LINGYUN.Abp.DataProtection.EntityFrameworkCore;
using LINGYUN.Abp.Wms.Authors;
using LINGYUN.Abp.Wms.Books;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Wms.EntityFrameworkCore;

[DependsOn(
    typeof(AbpWmsDomainModule),
    typeof(AbpDataProtectionEntityFrameworkCoreModule))]
public class AbpWmsEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<WmsDbContext>(options =>
        {
            // 
            options.AddRepository<Author, EfCoreAuthorRepository>();
            options.AddRepository<Book, EfCoreBookRepository>();

            options.AddDefaultRepositories();
        });
    }
}
