using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ReqBase
{
    public ReqBase()
    {
    }
    public string RobotIp { get; set; }

    public ReqBase(string robotIp)
    {
        RobotIp = robotIp;
    }
    public object? Body { get; set; }


}
