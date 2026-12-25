using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Rcs.RobotTasks;

public class RobotTaskDetail
{
    public Guid RobotTaskId { get; set; }
    public Guid? RobotId { get; set; }
    public string Code { get; set; }
    public string? StartPoint { get; set; }
    public string EndPoint { get; set; }
    public string? CurrentPoint { get; set; }

    /// <summary>整条路线，有序途经点集合（Way）</summary>
    public List<RobotWaypoint> Way { get; set; } = new();

    public int TimeoutSeconds { get; set; }
    public string CallbackUrl { get; set; }
}
