using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ResBase
{
    /// <summary>
    /// API 错误码
    /// </summary>
    public int ret_code { get; set; } = 0;
    /// <summary>
    /// API 上传时间戳
    /// </summary>
    public string? create_on { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string? err_msg { get; set; }

    public bool IsSuccess()
    {
        return ret_code == 0;
    }

    public void ThrowIfError()
    {
        if (!IsSuccess())
        {
            throw new BusinessException(message: $"Error occurred: {err_msg} (Code: {ret_code})");
        }
    }
}
