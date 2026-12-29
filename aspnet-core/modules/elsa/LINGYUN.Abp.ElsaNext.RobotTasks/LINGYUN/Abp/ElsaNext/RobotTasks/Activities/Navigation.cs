using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;
using LINGYUN.Abp.Rcs.Robots;
using LINGYUN.Abp.Tcp.Robot;
using LINGYUN.Abp.Tcp.Robot.Seer;
using Microsoft.Extensions.DependencyInjection;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Activities;

[Activity("Elsa", "RobotTasks", "Navigation", Kind = ActivityKind.Task)]
public class Navigation : CodeActivity
{
    [Input(Description = "Start Point")]
    public Input<string?> StartPoint { get; set; } = default!;
    [Input(Description = "End Point")]
    public Input<string> EndPoint { get; set; } = default!;

    [Input(Description = "Path")]
    public Input<string> Path { get; set; } = default!;

    [Input(Description = "RobotId")]
    public Input<Guid?> RobotId { get; set; } = default!;
    [Input(Description = "RobotType")]
    public Input<RobotType?> RobotType { get; set; } = default!;
    protected async override ValueTask ExecuteAsync(ActivityExecutionContext context)
    {
        var ServiceScopeFactory = context.GetRequiredService<IServiceScopeFactory>();
        using var scope = ServiceScopeFactory.CreateScope();
        var _statusProvider = scope.ServiceProvider.GetRequiredService<IStatusProvider>();
        var _navigationProvider = scope.ServiceProvider.GetRequiredService<INavigationProvider>();


        var startPoint = StartPoint is null ? null : StartPoint.Get(context);
        var endPoint = EndPoint is null ? null : EndPoint.Get(context);
        var path = Path is null ? null : Path.Get(context);
        string[] routes = [];
        if (path.IsNullOrEmpty())
        {
            routes = (await _navigationProvider.GetTargetPath(new ReqTBase<RobotTaskTargetPathReq> { RobotIp = "192.168.1.69" })).path;
        }
        else
        {
            routes = path.Split(",").ToArray();
        }
        await _navigationProvider.GoTargetList(new ReqTBase<RobotTaskGoTargetListReq>
        {
            RobotIp = "192.168.1.69",
            Data = new RobotTaskGoTargetListReq(routes, new Guid().ToString())
        });
        await this.NavigatingMonitor(_statusProvider);
    }
    private async Task NavigatingMonitor(IStatusProvider _statusProvider)
    {
        while (true)
        {
            var taskInfo = await _statusProvider.StatusTask(new ReqTBase<RobotStatusTaskReq> { RobotIp = "192.168.1.69", Data = new RobotStatusTaskReq { simple = true } });

            await Task.Delay(500);
        }
    }
}
