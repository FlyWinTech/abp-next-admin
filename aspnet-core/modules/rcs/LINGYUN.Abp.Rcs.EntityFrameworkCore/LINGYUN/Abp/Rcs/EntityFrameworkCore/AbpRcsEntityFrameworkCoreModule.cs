using LINGYUN.Abp.DataProtection.EntityFrameworkCore;
using LINGYUN.Abp.Rcs.Authors;
using LINGYUN.Abp.Rcs.Books;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Rcs.EntityFrameworkCore;

[DependsOn(
    typeof(AbpRcsDomainModule),
    typeof(AbpDataProtectionEntityFrameworkCoreModule))]
public class AbpRcsEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<RcsDbContext>(options =>
        {
            // 
            options.AddRepository<Author, EfCoreAuthorRepository>();
            options.AddRepository<Book, EfCoreBookRepository>();

            options.AddDefaultRepositories();
        });
    }
}
