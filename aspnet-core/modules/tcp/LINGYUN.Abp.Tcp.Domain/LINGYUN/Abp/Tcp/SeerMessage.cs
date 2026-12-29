using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace LINGYUN.Abp.Tcp;

public struct SeerMessage
{
    public SeerMessageHead head;
    public byte[] data;
    public int length()
    {
        return data.Length + Marshal.SizeOf(head);
    }
}
