using System;
using System.Collections.Generic;
using System.Text;

namespace LINGYUN.Abp.Tcp;

public struct SeerMessageHead
{
    public byte sync;
    public byte version;
    public UInt16 number;
    public UInt32 length;
    public UInt16 type;
    private byte ref0;      //保留
    private byte ref1;      //保留
    private byte ref2;      //保留
    private byte ref3;      //保留
    private byte ref4;      //保留
    private byte ref5;      //保留

};
