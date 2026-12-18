using CSRedis;
using Furion;
using Magic.Core.ConfigOption;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Core.Cache
{
    public static class RedisServer
    {
        public static CSRedisClient Cache;
        public static CSRedisClient Sequence;
        public static CSRedisClient Session;
        public static CSRedisClient StudentSession;

        public static void Initalize()
        {
            Cache = new CSRedisClient(AppSettings.Configuration["Cache:RedisCacheConnectionString"]);
            Sequence = new CSRedisClient(AppSettings.Configuration["Cache:RedisSequenceConnectionString"]);
            Session = new CSRedisClient(AppSettings.Configuration["Cache:RedisSessionConnectionString"]);
            StudentSession = new CSRedisClient(AppSettings.Configuration["Cache:RedisStudentSessionConnectionString"]);
        }
    }
}
