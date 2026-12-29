namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class RobotStatusTaskRes:ResBase
{
    /// <summary>
    /// 
    /// </summary>
    public task_status task_status { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public task_type task_type { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string target_id { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public List<string> finished_path { get; set; } = new List<string>();
    /// <summary>
    /// 
    /// </summary>
    public List<string> unfinished_path { get; set; } = new List<string>();
}
/// <summary>
/// 导航类型
/// </summary>
public enum task_type
{
    没有导航 = 0, 自由导航到任意点 = 1, 自由导航到站点 = 2, 路径导航到站点 = 3, 平动转动 = 7, 其他 = 100
}
/// <summary>
/// Seer Task Definition
/// </summary>
public enum task_status
{
    /// <summary>
    /// 新建
    /// </summary>
    NONE = 0,       // 新建
    /// <summary>
    /// 等待
    /// </summary>
    WAITING = 1,    // 等待
    /// <summary>
    /// 运行
    /// </summary>
    RUNNING = 2,    // 运行
    /// <summary>
    /// 暂停
    /// </summary>
    SUSPENDED = 3,  // 暂停
    /// <summary>
    /// 完成
    /// </summary>
    COMPLETED = 4,  // 完成
    /// <summary>
    /// 失败
    /// </summary>
    FAILED = 5,     // 失败
    /// <summary>
    /// 取消
    /// </summary>
    CANCELED = 6,   // 取消
}
