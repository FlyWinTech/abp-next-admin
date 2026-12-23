using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;
using Elsa.Workflows.UIHints;
using LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Activities;

[Activity("Elsa", "RobotTasks", "Navigation", Kind = ActivityKind.Task)]
public class Navigation : CodeActivity
{
    [Input(Description = "Start Point")]
    public Input<string?> StartPoint { get; set; } = default!;
    [Input(Description = "End Point")]
    public Input<string> EndPoint { get; set; } = default!;
    protected async override ValueTask ExecuteAsync(ActivityExecutionContext context)
    {

        var startPoint = StartPoint is null?null: StartPoint.Get(context);
        var endPoint = EndPoint is null ? null : EndPoint.Get(context);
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
