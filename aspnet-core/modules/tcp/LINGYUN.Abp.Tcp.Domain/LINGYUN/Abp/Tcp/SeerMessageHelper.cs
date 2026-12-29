using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace LINGYUN.Abp.Tcp;

public static class SeerMessageHelper
{
    public static T bytesToStructure<T>(byte[] bytesBuffer)
    {
        if (bytesBuffer.Length < Marshal.SizeOf(typeof(T)))
        {
            throw new ArgumentException("size error");
        }

        IntPtr bufferHandler = Marshal.AllocHGlobal(bytesBuffer.Length);
        for (int index = 0; index < bytesBuffer.Length; index++)
        {
            Marshal.WriteByte(bufferHandler, index, bytesBuffer[index]);
        }
        T structObject = (T)Marshal.PtrToStructure(bufferHandler, typeof(T));
        Marshal.FreeHGlobal(bufferHandler);
        return structObject;
    }

    public static byte[] seerMessageToBytes(SeerMessage msg)
    {
        byte[] bytes = new byte[msg.length()];
        IntPtr structPtr = Marshal.AllocHGlobal(msg.length());
        Marshal.StructureToPtr(msg, structPtr, false);
        Marshal.Copy(structPtr, bytes, 0, msg.length());
        Marshal.FreeHGlobal(structPtr);
        return bytes;
    }

    public static byte[] seerMessageHeadToBytes(SeerMessageHead msg)
    {
        var hsize = Marshal.SizeOf(msg);
        byte[] bytes = new byte[hsize];
        IntPtr structPtr = Marshal.AllocHGlobal(hsize);
        Marshal.StructureToPtr(msg, structPtr, false);
        Marshal.Copy(structPtr, bytes, 0, hsize);
        Marshal.FreeHGlobal(structPtr);
        return bytes;
    }

    public static byte[] hexStrTobyte(string hexString)
    {
        hexString = hexString.Replace(" ", "");
        if ((hexString.Length % 2) != 0)
            hexString += " ";
        byte[] returnBytes = new byte[hexString.Length / 2];
        for (int i = 0; i < returnBytes.Length; i++)
            returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2).Trim(), 16);
        return returnBytes;
    }

    public static byte[] normalStrToHexByte(string str)
    {
        byte[] result = new byte[str.Length];

        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(str);
        for (int i = 0; i < buffer.Length; i++)
        {
            result[i] = Convert.ToByte(buffer[i].ToString("X2"), 16);
        }
        return result;
    }

    public static string normalStrToHexStr(string str)
    {
        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(str);
        string result = string.Empty;
        for (int i = 0; i < buffer.Length; i++)
        {
            result += buffer[i].ToString("X2") + " ";
        }
        return result;
    }
}
