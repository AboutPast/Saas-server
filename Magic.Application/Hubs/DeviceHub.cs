using Furion.LinqBuilder;
using Magic.Application.Entity.Device;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Magic.Application
{
    [AllowAnonymous]
    public class DeviceHub : Hub
    {
        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public override async Task OnConnectedAsync()
        {
            var query = Context.GetHttpContext().Request.Query;
            var deviceIdStr = query["deviceId"].ToString();

            if (deviceIdStr.IsNullOrEmpty())
            {
                Context.Abort();
                return;
            }

            //var tenantIdStr = query["tenantId"].ToString();

            //if (deviceIdStr.IsNullOrEmpty() || tenantIdStr.IsNullOrEmpty())
            //{
            //    Context.Abort();
            //    return;
            //}

            await Groups.AddToGroupAsync(Context.ConnectionId, deviceIdStr);
            //var db = SqlSugarFactory.GetClient(nameof(Device), tenantIdStr.ParseToLong());
            //var deviceId = deviceIdStr.ParseToLong();
            //await db.Updateable<Device>().Where(o => o.Id == deviceId).SetColumns(o => new Device
            //{
            //    Online = true,
            //    LoginStudent = null,
            //    EndTime = DateTime.Now
            //}).ExecuteCommandAsync();
        }

        ///// <summary>
        ///// 断开
        ///// </summary>
        ///// <param name="exception"></param>
        ///// <returns></returns>
        //public override async Task OnDisconnectedAsync(Exception exception)
        //{
        //    var query = Context.GetHttpContext().Request.Query;
        //    var deviceIdStr = query["deviceId"].ToString();
        //    var tenantIdStr = query["tenantId"].ToString();

        //    if (deviceIdStr.IsNullOrEmpty() || tenantIdStr.IsNullOrEmpty())
        //    {
        //        return;
        //    }

        //    var db = SqlSugarFactory.GetClient(nameof(Device), tenantIdStr.ParseToLong());
        //    var deviceId = deviceIdStr.ParseToLong();
        //    await db.Updateable<Device>().Where(o => o.Id == deviceId).SetColumns(o => new Device
        //    {
        //        Online = false,
        //        EndTime = DateTime.Now
        //    }).ExecuteCommandAsync();
        //}

        //public async Task SendMessage(string message)
        //{
        //    // 处理客户端发送的消息
        //    await Clients.All.SendAsync("ReceiveMessage", message);
        //}
    }
}
