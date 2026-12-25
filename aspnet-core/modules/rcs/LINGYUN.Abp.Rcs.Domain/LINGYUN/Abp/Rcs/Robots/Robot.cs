using LINGYUN.Abp.DataProtection;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities.Auditing;

namespace LINGYUN.Abp.Rcs.Robots;

public class Robot : AuditedAggregateRoot<Guid>, IDataProtected
{
    public string Code {  get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Ip { get; set; } = default!;
    public RobotType RobotType { get; set; }
    public RobotControlType RobotControlType { get; set; } = RobotControlType.仙工;
    protected Robot()
    {
        ExtraProperties = new ExtraPropertyDictionary();
    }
    public Robot(
        Guid id,
        string code,
        string name,
        string ip,
        RobotType robotType,
        RobotControlType robotControlType)
        : base(id)
    {
        Code = code;
        Name = name;
        Ip = ip;
        RobotType = robotType;
        RobotControlType = robotControlType;
        ExtraProperties = new ExtraPropertyDictionary();
    }
}
