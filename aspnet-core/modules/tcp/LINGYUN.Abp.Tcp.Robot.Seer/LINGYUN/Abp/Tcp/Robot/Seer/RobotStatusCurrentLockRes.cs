namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class RobotStatusCurrentLockRes : ResBase
{
    public bool Locked { get; set; }
    public string Ip { get; set; }
    public int Port { get; set; }
    public byte Type { get; set; }
    public string Nick_Name { get; set; }
    public long Time_T { get; set; }
    public string Desc { get; set; }
}
