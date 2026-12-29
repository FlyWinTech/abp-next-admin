namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class RobotStatusTaskReq
{
    /// <summary>
    /// 是否只返回简单数据, true = 是，false = 否，缺省则为否
    /// </summary>
    public bool simple { get; set; } = false;
}
