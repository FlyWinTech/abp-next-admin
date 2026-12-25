using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Rcs.RobotTasks;

public enum RobotTaskType
{
    转运=10,
    入库,
    出库,
    自动充电,
    解除充电,
    停靠
}
