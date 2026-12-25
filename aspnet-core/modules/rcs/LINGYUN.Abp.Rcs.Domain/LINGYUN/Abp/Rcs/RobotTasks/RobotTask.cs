using LINGYUN.Abp.DataProtection;
using LINGYUN.Abp.Rcs.Robots;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities.Auditing;

namespace LINGYUN.Abp.Rcs.RobotTasks;

public class RobotTask : AuditedAggregateRoot<Guid>, IDataProtected
{
    public string Code { get; set; } = default!;
    public RobotTaskType RobotTaskType { get; set; }
    public string? StartPoint { get; set; }
    public string EndPoint { get; set; }
    public string? CurrentPoint { get; set; }
    public Guid? RobotId { get; set; }
    public RobotType? RobotType { get; set; }
    /// <summary>整条路线，有序途经点集合（Way）</summary>
    public List<RobotWaypoint> Way { get; set; } = new();
    protected RobotTask()
    {
        ExtraProperties = new ExtraPropertyDictionary();
    }
    public RobotTask(
        Guid id,
        string code
      )
        : base(id)
    {
        Code = code;
        ExtraProperties = new ExtraPropertyDictionary();
    }
}
