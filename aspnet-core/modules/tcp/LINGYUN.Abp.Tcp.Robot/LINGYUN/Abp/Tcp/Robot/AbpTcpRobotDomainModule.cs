using LINGYUN.Abp.Tcp.Localization;
using Volo.Abp.Domain;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Tcp.Robot;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(AbpTcpDomainModule))]
public class AbpTcpRobotDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {

        // 分布式事件
        //Configure<AbpDistributedEntityEventOptions>(options =>
        //{
        //    options.AutoEventSelectors.Add<Text>();
        //    options.EtoMappings.Add<Text, TextEto>();
        //});

       
    }
}
