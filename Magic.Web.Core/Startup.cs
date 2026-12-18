using FreeRedis;
using Furion;
using Hangfire;
using Hangfire.Redis.StackExchange;
using Magic.Application;
using Magic.Core;
using Magic.Core.Service;
using Magic.Core.SqlSugar;
using Magic.Web.Core.Handlers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Yitter.IdGenerator;

namespace Magic.Web.Core;

[AppStartup(9)]
public class Startup : AppStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        MapsterConfiguration.RegisterMappings();

        services.AddConfigurableOptions<JWTSettingsOptions>();
        services.AddConfigurableOptions<SnowIdOptions>();
        services.AddConfigurableOptions<UploadFileOptions>();
        services.AddConfigurableOptions<OAuthOptions>();
        services.AddConfigurableOptions<ExtendApi>();

        #region 上传文件大小限制
        long maxRequestBodySize = Convert.ToInt64(App.Configuration["MaxRequestBodySize"]);
        services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = maxRequestBodySize;
        });
        services.Configure<IISServerOptions>(options =>
        {
            options.MaxRequestBodySize = maxRequestBodySize;
        });

        services.Configure<FormOptions>(o =>
        {
            o.MultipartBodyLengthLimit = maxRequestBodySize;
        }); 
        #endregion

        services.AddResponseCompression();

        //services.SqlSugarScopeConfigure();
        services.InitSqlSugar();

        services.AddJwt<JwtHandler>(enableGlobalAuthorize: true);

        services.AddCorsAccessor();

        // 配置远程请求
        services.AddRemoteRequest(option =>
        {
            // 配置天气预报GZIP
            option.AddHttpClient("wthrcdn", c =>
            {
                c.BaseAddress = new Uri("http://wthrcdn.etouch.cn/");
            }).ConfigurePrimaryHttpMessageHandler(_ =>
                new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip });
        });
        services.AddControllersWithViews()
                //.AddMvcFilter<RequestActionFilter>()
                .AddInjectWithUnifyResult<RestfulResultProvider>()
                .AddJsonOptions(options =>
                {
                    //options.JsonSerializerOptions.DefaultBufferSize = 10_0000;//返回较大数据数据序列化时会截断，原因：默认缓冲区大小（以字节为单位）为16384。
                    options.JsonSerializerOptions.Converters.AddDateFormatString(CommonConst.DateTimeFormat);
                    options.JsonSerializerOptions.Converters.Add(new LongJsonConverter()); // 配置过长的整数类型返回前端会丢失精度的问题
                    options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; // 忽略循环引用 仅.NET 6支持
                });

        services.AddViewEngine();
        services.AddSignalR();
        services.AddSingleton<IRedisClient>(provider =>
        {
            var conn = App.Configuration.GetConnectionString("RedisConn");

            var redis = new RedisClient(conn)
            {
                // (可选) 配置序列化器，推荐使用 System.Text.Json
                Serialize = obj => JsonSerializer.Serialize(obj),
                Deserialize = (json, type) => JsonSerializer.Deserialize(json, type)
            };

            return redis;
        });

        // 设置雪花id的workerId，确保每个实例workerId都应不同
        var workerId = ushort.Parse(App.GetOptions<SnowIdOptions>().WorkerId);
        YitIdHelper.SetIdGenerator(new IdGeneratorOptions { WorkerId = workerId });

        var prefix = App.HostEnvironment.IsProduction() ? "hf:" : "thf:";
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseRedisStorage(App.Configuration.GetConnectionString("HangfireRedisConn"), new RedisStorageOptions
            {
                Db = 12,
                Prefix = prefix
            }));
        services.AddHangfireServer();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        CommonConst.ApiHost = App.Configuration["ApiHost"];
        CommonConst.BgHost = App.Configuration["BgHost"];
        CommonConst.JingHaoBgHost = App.Configuration["JingHaoBgHost"];
        CommonConst.TestPhones = App.Configuration.GetSection("TestPhones").Get<List<string>>();

        // 添加状态码拦截中间件
        app.UseUnifyResultStatusCodes();

        //app.UseHttpsRedirection(); // 强制https
        app.UseStaticFiles();

        app.UseRouting();

        app.UseCorsAccessor();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseResponseCompression();

        app.UseInject(string.Empty);

        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
        });

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHub<DeviceHub>("/hubs/deviceHub");
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        });

        //每晚9点自动补传最近1天未正常结束的训练
        RecurringJob.AddOrUpdate<StudentLoginService>("AutoCompleteTrain", o => o.AutoCompleteTrain(), Cron.Daily(13, 0));
    }
}
