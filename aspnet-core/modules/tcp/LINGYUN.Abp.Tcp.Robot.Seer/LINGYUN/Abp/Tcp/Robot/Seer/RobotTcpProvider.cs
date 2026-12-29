using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TouchSocket.Core;
using TouchSocket.Sockets;
using Volo.Abp.Json;

namespace LINGYUN.Abp.Tcp.Robot.Seer;

public class RobotTcpProvider : IRobotTcpProvider
{
    public TcpClient? _client;
    public WaitingTcpClient m_tcpClient;
    private readonly IJsonSerializer _jsonSerializer;
    public ILogger<RobotTcpProvider> _logger { protected get; set; }
    public RobotTcpProvider(IJsonSerializer jsonSerializer)
    {
        _client = new TcpClient();
        _logger = NullLogger<RobotTcpProvider>.Instance;
        _jsonSerializer = jsonSerializer;
    }

    public async Task<byte[]> GetRequestData<T>(ReqTBase<T> reqBase)
    {
        var newmsg = new SeerMessage();
        newmsg.head = SeerMessageHelper.bytesToStructure<SeerMessageHead>(SeerMessageHelper.hexStrTobyte(reqBase.Head));
        newmsg.data = reqBase.Body is not null ? SeerMessageHelper.normalStrToHexByte(_jsonSerializer.Serialize(reqBase.Body)) : SeerMessageHelper.normalStrToHexByte(_jsonSerializer.Serialize(reqBase.Data));
        var heads = SeerMessageHelper.seerMessageHeadToBytes(newmsg.head);
        byte[] request = new byte[heads.Length + newmsg.data.Length];
        Array.Copy(heads, request, heads.Length);
        Array.Copy(newmsg.data, 0, request, heads.Length, newmsg.data.Length);
        return request;
    }
    public byte[] RemoveHeadSpan(byte[] data, int n = 16)
    {
        if (data == null || n <= 0) return data;
        if (n >= data.Length) return Array.Empty<byte>();
        return data.AsSpan(n).ToArray();
    }
    public async Task<T> SendThenResponseAsync<T>(IPHost iPHost, byte[] requestData)
    {
        var client = await this.GetWaitingTcpClient(iPHost);
        var waitingOptions = await this.GetWaitingOptions();
        CancellationTokenSource cts = new CancellationTokenSource(5000);
        using var response = await client.SendThenResponseAsync(requestData, waitingOptions, cancellationToken: cts.Token);
        var result = JsonSerializer.Deserialize<T>(this.RemoveHeadSpan(response.Memory.ToArray(), 16).ToString(Encoding.UTF8));
        return result;
    }
    public async Task<WaitingOptions> GetWaitingOptions()
    {
        var waitingOptions = new WaitingOptions()
        {
            FilterFuncAsync = async (response) =>
            {
                var memory = response.Memory;
                if (!memory.IsEmpty)
                {
                    var str = memory.Span.ToString(Encoding.UTF8);
                    if (true)
                    {
                        return true;
                    }
                    else
                    {
                        var requestInfo = response.RequestInfo;
                        //数据不符合要求，waitingClient继续等待

                        //如果需要在插件中继续处理，在此处触发插件

                        await this.m_tcpClient.PluginManager.RaiseAsync(typeof(ITcpReceivedPlugin), this.m_tcpClient, new ReceivedDataEventArgs(memory, requestInfo)).ConfigureAwait(false);
                    }
                }
                return false;
            }
        };
        return waitingOptions;
    }
    public async Task<WaitingTcpClient> GetWaitingTcpClient(IPHost iPHost)
    {
        try
        {
            if (this.m_tcpClient is not null)
            {
                if (this.m_tcpClient.RemoteIPHost == iPHost)
                {
                    if (this.m_tcpClient?.Online == true)
                    {
                        await this.m_tcpClient.CloseAsync();
                        var connectResult = await this.m_tcpClient.TryConnectAsync();
                        return this.m_tcpClient;
                    }
                }
                await this.m_tcpClient.CloseAsync();
            }
            this.m_tcpClient = new WaitingTcpClient();

            this.m_tcpClient.Received = async (client, e) =>
            {
                ////此处不能await，否则也会导致死锁
                //_ = Task.Run(async () =>
                //{
                //    var waitingClient = (WaitingTcpClient)client;
                //    using var bytes = await waitingClient.SendThenResponseAsync("hello");
                //});

                await Task.CompletedTask;
            };

            await this.m_tcpClient.SetupAsync(new TouchSocketConfig()
                .ConfigurePlugins(a =>
                {
                    a.Add(typeof(ITcpReceivedPlugin), (ReceivedDataEventArgs e) =>
                    {
                        Console.WriteLine($"PluginReceivedData:{e.Memory.Span.ToString(Encoding.UTF8)}");
                    });
                })
                 .SetRemoteIPHost(iPHost));

            await this.m_tcpClient.ConnectAsync();
            return this.m_tcpClient;
        }
        catch (Exception ex)
        {
            return this.m_tcpClient;
        }
    }

    /// <summary>
    /// 连接状态
    /// </summary>
    public bool IsConnected {
        get {
            //客户端对象不为空并且客户端已连接则返回true
            if (_client == null)
            {
                return false;
            }
            return _client.Online;
        }
    }
    /// <summary>
    /// 连接
    /// </summary>
    /// <returns></returns>
    public async Task<bool> Connect()
    {
        try
        {
            //_client.Connect();//调用连接，当连接不成功时，会抛出异常。

            var result = await _client.TryConnectAsync();//或者可以调用TryConnectAsync
            if (result.IsSuccess)
            {
                _client.Logger.LogInformation($"成功连接,开始接受推送数据");
            }
            else
            {
                _client.Logger.LogError($"{result.Message}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Connect(),Error");
            return false;
        }

        return IsConnected;
    }

    /// <summary>
    /// 断开
    /// </summary>
    /// <returns></returns>
    public bool Close()
    {
        try
        {
            _client?.CloseAsync();
            _logger.LogInformation($"Close()");
            return !IsConnected;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Close(),Error");
            return false;
        }
    }

    /// <summary>
    /// 释放
    /// </summary>
    public void Dispose()
    {
        try
        {
            _client?.Dispose();
            // Suppress finalization.
            GC.SuppressFinalize(this);

            _logger.LogInformation($"Dispose()");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Dispose(),Error");
        }
    }
    public async Task<TcpClient> Setup()
    {
        _client = new TcpClient();
        _client.Connecting = (client, e) =>
        {
            //_logger.LogInformation($"19301：客户端Connecting{robot.IpAddress} {e.Count}");
            return EasyTask.CompletedTask;
        };//即将连接到服务器，此时已经创建socket，但是还未建立tcp
        _client.Connected = (client, e) =>
        {
            _logger.LogInformation($"{e.Count}");
            //_robotManager.SetOnLine(robot.RobotId);
            return EasyTask.CompletedTask;
        };//成功连接到服务器

        _client.Closing = (client, e) =>
        {
            _logger.LogInformation($"{e.Message}");
            return EasyTask.CompletedTask;
        };//即将从服务器断开连接。此处仅主动断开才有效。
        _client.Closed = (client, e) =>
        {
            _logger.LogInformation($"{e.Message}");
            //_robotManager.SetOffLine(robot.RobotId);
            //this.Close();
            return EasyTask.CompletedTask;
        };

        //载入配置
        await _client.SetupAsync(new TouchSocketConfig()
                .SetRemoteIPHost($"192.168.1.69:19204")
                .SetSingleStreamDataHandlingAdapter(() => new CustomFixedHeaderPackageAdapter()
                {
                    //MinPackageSize=200,
                    MaxPackageSize = 2048, // 最大包大小 10MB
                    CacheTimeoutEnable = true,         // 启用缓存超时
                    FixedHeaderType = FixedHeaderType.Byte, // 固定头类型为 Int32

                })
                //.ConfigureContainer(a =>
                //{
                //    a.AddConsoleLogger();//添加一个日志注入
                //})
                .SetKeepAliveValue(options =>
                {
                    options.AckInterval = 2000;
                    options.Interval = 20 * 1000;
                })
                .ConfigurePlugins(plugins =>
                {
                    plugins.UseTcpSessionCheckClear(option =>
                    {
                        option.CheckClearType = CheckClearType.All;
                        option.Tick = TimeSpan.FromSeconds(5);
                    });
                    plugins.UseReconnection<TcpClient>(option =>
                    {
                        option.PollingInterval = TimeSpan.FromSeconds(5); // 轮询间隔
                        option.MaxRetryCount = -1;                 // 无限重连
                        option.BaseInterval = TimeSpan.FromSeconds(5);
                        option.MaxInterval = TimeSpan.FromSeconds(5);               // 间隔1s
                        option.ConnectTimeout = TimeSpan.FromSeconds(5); // 单次连接超时（4.3新增）
                        option.Strategy = ReconnectionStrategy.LinearBackoff;
                        option.UseLinearBackoff();
                        //option.UseCustom(async (client, ct) =>
                        //{
                        //    await client.ConnectAsync($"{robot.IpAddress}:19301");
                        //});
                        option.CheckAction = async (client) =>
                        {
                            Result c = await _client.TryConnectAsync();//或者可以调用TryConnectAsync
                            var result = c.IsSuccess ? ConnectionCheckResult.Alive : ConnectionCheckResult.Dead;
                            return result;
                        };
                        // 4.3.x新增：统一日志回调（成功/失败/放弃都进这里，推荐）
                        option.OnLog = async (client, args) =>
                        {
                            // args.Status: Successed / Failed / GiveUp
                            switch (args.Type)
                            {
                                case ReconnectionLogType.Success:
                                    _logger.LogInformation($"重连成功");
                                    break;
                                case ReconnectionLogType.Failed:
                                    //_logger.LogWarning($"19301：{robot.IpAddress}重连失败，已尝试:{args.Attempts}");
                                    break;
                                case ReconnectionLogType.GiveUp:
                                    client.Logger.LogError($"达到最大重试次数，放弃重连");
                                    break;
                            }
                            await Task.CompletedTask;
                        };
                    });

                })
                );

        await this.Connect();
        return this._client;
    }


}
