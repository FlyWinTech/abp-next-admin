using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Rcs.Robots;

public enum Operation
{
    JackLoad=10, //顶升设备
    ForkLoad,//辊筒设备
    Script,
    GoPGV,//在二维码上进行调整
    WaitDI,
    SetDO,//不推荐,推荐使用脚本
    JackUnload,
    Wait,//（不做动作）
    /// <summary>
    /// 辊筒设备
    /// </summary>
    RollerLoad,//（辊筒加载货物）
    RollerUnload,//（辊筒卸载货物）
    RollerRoll,//(辊筒转动, 对应的direction 只有 left和right)
    RollerPreLoad,// (辊筒预加载货物)
    RollerStop,// (辊筒停止）
    RollerPass,//（向左/右通过。2挡板均放，通过后辊筒停止转动，挡板不升起,，对应direction只有 left和right）
    RollerInverse,//（设置辊筒转动方向对换）
    RollerInverseReset,//（把辊筒设置为默认转动方向）

    /// <summary>
    ///         控制牵引设备的动作，支持的动作
    /// </summary>
    HookLoad,//（牵引货物）
    HookUnload,// (卸载货物)
    Roatate,//旋转
}

