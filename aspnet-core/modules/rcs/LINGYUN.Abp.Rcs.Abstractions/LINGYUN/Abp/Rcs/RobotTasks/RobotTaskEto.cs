using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.EventBus;

namespace LINGYUN.Abp.Rcs.RobotTasks;

[EventName("LINGYUN.Abp.Rcs.RobotTasks.RobotTask")]
public class RobotTaskEto
{
    public string Code {  get; set; }
}
