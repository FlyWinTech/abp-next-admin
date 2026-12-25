using Elsa.Common.Models;
using Elsa.Workflows.Management;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Requests;
using LINGYUN.Abp.Rcs.RobotTasks;
using Volo.Abp.BackgroundJobs;

namespace LINGYUN.Abp.MicroService.AllInOne.BackgroundJobs;

public class RobotTaskExecuteJob : AsyncBackgroundJob<RobotTaskCreatedArgs>, ITransientDependency
{
    public IAbpLazyServiceProvider LazyServiceProvider { get; set; } = default!;

    public RobotTaskExecuteJob(IAbpLazyServiceProvider lazyServiceProvider)
    {
        LazyServiceProvider = lazyServiceProvider;
    }
   
    public override async Task ExecuteAsync(RobotTaskCreatedArgs args)
    {
        var definitionId = "3a25bcbb58e30339a5f8f66edd47a196";
        var _workflowDefinitionService = LazyServiceProvider.GetRequiredService<IWorkflowDefinitionService>();
        var workflowGraph = await _workflowDefinitionService.FindWorkflowGraphAsync(definitionId, VersionOptions.Published);

        if (workflowGraph == null)
            throw new($"Workflow definition with ID '{definitionId}' not found");

        var input1 = new Dictionary<string, object?>
        {
            ["AgvTaskId"] = "agvTaskId",
            ["StartPoint"] = "P001",
            ["ActionType"] = "Dock"
        };
        var _workflowDispatcher = LazyServiceProvider.GetRequiredService<IWorkflowDispatcher>();

        var dispatchResult = await _workflowDispatcher.DispatchAsync(new DispatchWorkflowDefinitionRequest(workflowGraph.Workflow.Identity.Id)
        {

            Input = input1,
            CorrelationId = "agvTaskId.ToString()", // 业务主键关联
            InstanceId = null,
        }, new DispatchWorkflowOptions());

        if (!dispatchResult.Succeeded)
        {
            throw new UserFriendlyException("工作流调度失败：");
        }

    }
}
