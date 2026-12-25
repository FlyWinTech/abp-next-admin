using Volo.Abp.Domain.Entities.Auditing;

namespace LINGYUN.Abp.Rcs.RobotTasks;

public class RobotWaypoint : AuditedAggregateRoot<Guid>
{
    public string PointCode { get; set; }
    public WaypointAction WaypointAction { get; set; }
    public int WaitMs { get; set; }
}
