using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;
using Elsa.Workflows.UIHints;
using LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Activities;

[Activity("Elsa", "RobotTasks", "Set NavigationPoint.", Kind = ActivityKind.Task)]
public class NavigationPoint : CodeActivity
{
    [Input(
        Description = "Unique name of the RobotTask.",
        UIHint = RobotTasksUIHints.NavigationPointTypePicker)]
    public Input<string> NavigationPointType { get; set; } = default!;

    [Input(Description = "Data to send.")]
    public Input<object> RobotTaskData { get; set; } = default!;

    [Input(Description = "If true, It sends the exact same data as the parameter to clients.")]
    public Input<bool?> SendExactSameData { get; set; } = default!;

    [Input(Description = "If true, RobotTask will only contain given headers. If false given headers will be added to predefined headers in subscription.")]
    public Input<bool?> UseOnlyGivenHeaders { get; set; } = default!;

    [Input(
        Description = "That headers will be sent with the RobotTask.",
        UIHint = InputUIHints.Dictionary)]
    public Input<Dictionary<string, string>> Headers { get; set; } = default!;

    protected async override ValueTask ExecuteAsync(ActivityExecutionContext context)
    {

        var navigationPointType = NavigationPointType.Get(context);
        var robotTaskData = RobotTaskData.Get(context);
        var sendExactSameData = SendExactSameData.GetOrDefault(context) ?? true;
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
