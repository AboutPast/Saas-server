using FreeRedis;
using Furion.LinqBuilder;
using Magic.Core.Entity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace Magic.Core.Hubs
{
    public class LoginHub : Hub
    {
        private readonly SqlSugarRepository<OnlineUser> _sysOnlineUerRep;  // 在线用户表仓储
        private readonly IRedisClient _redisClient;

        public LoginHub(SqlSugarRepository<OnlineUser> sysOnlineUerRep, IRedisClient redisClient)
        {
            _sysOnlineUerRep = sysOnlineUerRep;
            _redisClient = redisClient;
        }

        public void Send(string client)
        {
            _redisClient.Set(client, Context.ConnectionId, CommonConst.CacheDay30);
        }
        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public override async Task OnConnectedAsync()
        {
            var deviceCode = Context.GetHttpContext().Request.Query["deviceCode"].ToString();

            if (deviceCode.IsNullOrEmpty())
            {
                Context.Abort();
            }
            else
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, deviceCode);
            }
        }

        /// <summary>
        /// 断开
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
        }

        public async Task SendMessage(string message)
        {
            // 处理客户端发送的消息
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
