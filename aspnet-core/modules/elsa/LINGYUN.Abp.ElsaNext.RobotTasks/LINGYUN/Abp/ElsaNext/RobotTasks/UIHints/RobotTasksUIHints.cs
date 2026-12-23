namespace LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;

public static class RobotTasksUIHints
{
    public const string RobotTaskPicker = "RobotTask-picker";
    /// <summary>
    /// 机器人动作类型
    /// 顶升、下降、设置DO、获取DI、
    /// </summary>
    public const string RobotActionTypePicker = "RobotActionType-picker";
    public const string NavigationPointTypePicker = "NavigationPointType-picker";
}
public enum RobotActionType
{
    /// <summary>
    /// 设置DO
    /// </summary>
    DO = 10,
    /// <summary>
    /// 获取DI
    /// </summary>
    DI,
    TCPSend,
    TCPReceive,
    /// <summary>
    /// 顶升
    /// </summary>
    JackLoad,
    /// <summary>
    /// 下降
    /// </summary>
    JackUnload,
    DOs,
    /// <summary>
    /// 
    /// </summary>
    WaitModbus,
    ReadModbus,
    /// <summary>
    /// 充电
    /// </summary>
    ChargeOn,
    /// <summary>
    /// 取消充电
    /// </summary>
    ChargeOff,
}
/// <summary>
/// 导航点位类型
/// </summary>
public enum NavigationPointType
{ 
    /// <summary>
    /// 起点
    /// </summary>
    StartPoint=10,
    /// <summary>
    /// 途径点
    /// </summary>
    WayPoint,
    /// <summary>
    /// 目标点
    /// </summary>
    EndPoint
}
