using LINGYUN.Abp.Tcp.Localization;
using Volo.Abp.Domain;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(AbpTcpDomainModule))]
public class AbpTcpRobotSeerDomainModule : AbpModule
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
