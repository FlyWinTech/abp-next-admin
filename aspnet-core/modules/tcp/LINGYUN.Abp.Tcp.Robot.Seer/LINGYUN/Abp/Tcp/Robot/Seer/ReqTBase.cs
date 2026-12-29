using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class ReqTBase<T> : ReqBase
{
    public T? Data { get; set; }
    public byte[] GetRequestData()
    {
        var newmsg = new SeerMessage();
        newmsg.head = SeerMessageHelper.bytesToStructure<SeerMessageHead>(SeerMessageHelper.hexStrTobyte(this.Head));
        newmsg.data = [];
        if (this.Data is not null)
            newmsg.data = SeerMessageHelper.normalStrToHexByte(JsonSerializer.Serialize(this.Data));
        var heads = SeerMessageHelper.seerMessageHeadToBytes(newmsg.head);
        byte[] request = new byte[heads.Length + newmsg.data.Length];
        Array.Copy(heads, request, heads.Length);
        Array.Copy(newmsg.data, 0, request, heads.Length, newmsg.data.Length);
        return request;
    }
}
