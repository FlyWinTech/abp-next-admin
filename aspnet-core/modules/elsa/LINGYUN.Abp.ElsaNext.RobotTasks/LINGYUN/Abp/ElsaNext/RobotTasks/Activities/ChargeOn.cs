using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;
using LINGYUN.Abp.Tcp.Robot;
using LINGYUN.Abp.Tcp.Robot.Seer;
using Microsoft.Extensions.DependencyInjection;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Activities;

[Activity("Elsa", "RobotTasks", "ChargeOn", Kind = ActivityKind.Task)]
public class ChargeOn : CodeActivity
{
    [Input(Description = "Start Point")]
    public Input<string> StartPoint { get; set; } = default!;
    [Input(Description = "DO Number")]
    public Input<int> DONumber {  get; set; }
    [Input(Description = "Is Open DO")]
    public Input<int> IsOpenDO {  get; set; }
    protected async override ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        var ServiceScopeFactory = context.GetRequiredService<IServiceScopeFactory>();
        using var scope = ServiceScopeFactory.CreateScope();

        var startPoint = StartPoint is null ? null : StartPoint.Get(context);

        var _statusProvider = scope.ServiceProvider.GetRequiredService<IStatusProvider>();
        var _navigationProvider = scope.ServiceProvider.GetRequiredService<INavigationProvider>();

       

        //RobotTaskHeader? RobotTaskHeader = null;
        //var headers = Headers.GetOrDefault(context);
        //if (headers != null)
        //{
        //    var useOnlyGivenHeaders = UseOnlyGivenHeaders.GetOrDefault(context) ?? false;
        //    RobotTaskHeader = new RobotTaskHeader
        //    {
        //        UseOnlyGivenHeaders = useOnlyGivenHeaders,
        //        Headers = headers,
        //    };
        //}


    }
}
