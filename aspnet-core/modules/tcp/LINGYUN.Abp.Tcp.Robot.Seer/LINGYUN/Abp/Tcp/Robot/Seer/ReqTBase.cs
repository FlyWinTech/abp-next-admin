using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ReqTBase<T> : ReqBase
{
    public T? Data { get; set; }
}
