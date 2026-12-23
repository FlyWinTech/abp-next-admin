using Elsa.Extensions;
using Elsa.Features.Abstractions;
using Elsa.Features.Services;

namespace LINGYUN.Abp.ElsaNext.RobotTasks.Features;

public class RobotTasksFeature : FeatureBase
{
    public RobotTasksFeature(IModule module) : base(module)
    {
    }

    public override void Configure()
    {
        Module.AddActivitiesFrom<RobotTasksFeature>();
    }
}
