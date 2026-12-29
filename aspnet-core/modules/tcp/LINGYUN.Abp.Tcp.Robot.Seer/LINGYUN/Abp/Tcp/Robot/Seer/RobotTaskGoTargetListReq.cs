using LINGYUN.Abp.Rcs.Robots;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class RobotTaskGoTargetListReq
{
    public RobotTaskGoTargetListReq(List<MoveTask> move_task_list)
    {
        this.move_task_list = move_task_list;
    }
    /// <summary>
    /// 旋转和在原地执行operation
    /// </summary>
    public RobotTaskGoTargetListReq(string task, Operation Operation, double move_angle)
    {
        move_task_list = new List<MoveTask>();
        var time = DateTime.Now.ToString("yyMMddHHmmssfff");
        if (Operation == Operation.Roatate)
        {
            var robotTurn = new MoveTask("SELF_POSITION", "SELF_POSITION", task + "_" + time + "_" + 0);
            robotTurn.setTurn((Math.PI / 180) * move_angle);
            move_task_list.Add(robotTurn);
        }
        else
        {
            var operation = new MoveTask("SELF_POSITION", "SELF_POSITION", task + "_" + time + "_" + 0);
            operation.setOperation(Operation.ToString());
            move_task_list.Add(operation);
        }
    }


    public RobotTaskGoTargetListReq(string[] routes, string task)
    {
        var time = DateTime.Now.ToString("yyMMddHHmmssfff");
        move_task_list = routes
            .Take(routes.Count() - 1)
            .Select((route, index) =>
                new MoveTask(index < routes.Count() - 1 ? routes[index + 1] : "", route, task + "_" + time + "_" + index))
            .ToList();
    }
    public List<MoveTask> move_task_list { get; set; }
}
public class MovaTaskBase
{
    /// <summary>
    /// 目标站点 ID
    /// </summary>
    public string id { get; protected set; }

    /// <summary>
    /// 源站点 ID
    /// </summary>
    public string source_id { get; protected set; }

    /// <summary>
    /// 任务 ID
    /// </summary>
    public string task_id { get; protected set; }

    //正常的路径导航
    public MovaTaskBase(string id, string source_id, string task_id)
    {
        this.id = id;
        this.source_id = source_id;
        this.task_id = task_id;
    }
}
public class MoveTask : MovaTaskBase
{

    public MoveTask(string id, string source_id, string task_id) : base(id, source_id, task_id)
    {

    }
    //在原地执行opration
    public MoveTask(string task_id, Operation operation) : base("SELF_POSITION", "SELF_POSITION", task_id)
    {
        setOperation(operation.ToString());
    }

    public void setOperation(string operation)
    {
        this.operation = operation;
    }

    /// <summary>
    /// 顶升高度
    /// </summary>
    /// <param name="height"></param>
    public void setJackLoadHeight(double height)
    {
        this.jack_height = height;
    }

    public void setDirection(Direction direction)
    {
        this.direction = direction.ToString();
    }
    public void setTurn(double angle)
    {
        move_angle = angle;
        skill_name = "GoByOdometer";
        speed_w = 0.5;
        loc_mode = 1;
    }

    /// <summary>
    /// 执行脚本
    /// </summary>
    /// <param name="script_name"></param>
    /// <param name="script_args"></param>
    public void setScript(ScriptName script_name, object script_args)
    {
        this.script_name = $"syspy/{script_name.ToString()}.py";
        this.script_args = script_args;
        operation = "Script";
    }

    /// <summary>
    /// 操作类型
    /// </summary>
    public string? operation { get; protected set; }
    /// <summary>
    /// 通过上视二维码进行二次定位
    /// </summary>
    public bool? use_up_pgv { get; protected set; }
    /// <summary>
    /// 通过下视pgv进行位置的二次调整
    /// </summary>
    public bool? use_down_pgv { get; protected set; }

    /// <summary>
    /// 升降高度
    /// </summary>
    public double? jack_height { get; protected set; }

    /// <summary>
    /// 机器人通过滚筒在direction侧卸载货物
    /// 
    /// </summary>
    public string? direction { get; protected set; }
    /// <summary>
    /// 旋转角度
    /// 转动的角速度(机器人坐标系), 正为逆时针转, 负为顺时针转 单位 rad/s
    /// 这个方法只有逆时针
    /// </summary>
    public double? move_angle { get; protected set; }
    /// <summary>
    ///任务类型，只能为 GoByOdometer 
    /// </summary>
    public string? skill_name { get; protected set; }

    /// <summary>
    /// 角速度
    /// </summary>
    public double? speed_w { get; protected set; }
    /// <summary>
    /// 定位模式。1 表示激光定位，0 或者其他 表示按里程定位。
    /// </summary>
    public double? loc_mode { get; protected set; }

    public string? script_name { get; protected set; }
    public object? script_args { get; protected set; }
}
