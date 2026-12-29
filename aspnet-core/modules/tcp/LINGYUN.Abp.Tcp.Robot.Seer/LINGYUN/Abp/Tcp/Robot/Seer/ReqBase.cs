using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ReqBase
{
    public string RobotIp { get; set; }
    public string Head { get; set; }
    public ReqBase()
    {
       
    }
    public string Body { get; set; }


}
