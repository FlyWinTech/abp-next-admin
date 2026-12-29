using TouchSocket.Core;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class CustomFixedHeaderPackageAdapter : FixedHeaderPackageAdapter
{
    protected override async ValueTask PreviewReceivedAsync<TReader>(TReader reader)
    {
        int index = 16;
        int length = 0;
        while (reader.BytesRemaining > 0)
        {
            if (reader.GetSpan(1).ToHexString() == "5A")
            {
                var ar = reader.GetSpan(index).ToArray();
                byte[] b = new byte[4];
                for (int i = 4; i < 8; i++)
                {
                    b[i - 4] = ar[i];
                }
                length = b.ToHexString().ByHexStringToInt32();
                var recedSurPlusLength = (int)(reader.BytesRemaining - index);
                if (recedSurPlusLength >= length)
                {
                    var memory = reader.GetMemory(index + length).Slice(index, length);
                    await this.GoReceivedAsync(memory, null).ConfigureDefaultAwait();
                    reader.Advance(index + length);
                }
                else //半包
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }
    }
}
