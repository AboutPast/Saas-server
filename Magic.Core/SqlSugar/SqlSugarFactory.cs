using Furion;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Core.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SqlSugar;
using System;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading;

namespace Magic.Core.SqlSugar
{
    public static class SqlSugarFactory
    {
        private static SqlSugarScope DefaultClient;
        private const int slowSqlThreshold = 100; //记录超过100毫秒的Sql语句

        private static readonly ConcurrentDictionary<long, Lazy<SqlSugarScope>> _tenantClients = new();

        /// <summary>
        /// SqlsugarScope的配置
        /// Scope必须用单例注入
        /// 不可以用Action委托注入
        /// </summary>
        /// <param name="services"></param>
        public static void InitSqlSugar(this IServiceCollection services)
        {
            var connStr = App.Configuration.GetConnectionString("DefaultDbString");
            if (connStr.IsNullOrEmpty()) throw Oops.Oh("未配置数据库连接 DefaultDbString");
            DefaultClient = GetNewClient(connStr);
            InitTables();

            //services.AddSingleton<ISqlSugarClient>(DefaultClient);
            // 注册 SqlSugar 仓储
            services.AddScoped(typeof(SqlSugarRepository<>));
            StaticConfig.EnableAllWhereIF = true; //允许清空表数据
        }

        private static void InitTables()
        {
            if (App.Configuration["InitTables"] != "1")
            {
                return;
            }
            
            //DefaultClient.CodeFirst.InitTables(typeof(SysLogEx));
            var d = DefaultClient.Queryable<SysTenant>().ToList();
            var connStr = App.Configuration.GetConnectionString("DefaultDbString");
            var type = typeof(SugarTable);

            foreach (var item in d)
            {
                var conn = connStr.Replace(CommonConst.DefaultDbName, item.Connection);
                var client = GetNewClient(conn);

                ////删除索引，注意：修改索引需要先删除之前的索引，就算同名也要这样
                //var indexName = "IX_StudentId_Iat_StartTime";

                //if (client.DbMaintenance.IsAnyIndex(indexName))
                //{
                //    client.DbMaintenance.DropIndex(indexName, "train_time_log");
                //}

                //if (!conn.Contains("gangwan"))
                //{
                //    continue;
                //}

                foreach (var c in App.EffectiveTypes)
                {
                    if (c.IsDefined(type, false))
                    {
                        switch (c.Name)
                        {
                            case "TrainTimeLog":
                                break;
                            default:
                                continue;
                        }

                        if (IsDefaultDb(c.Name))
                        {
                            DefaultClient.CodeFirst.InitTables(c);
                        }
                        else
                        {
                            client.CodeFirst.InitTables(c);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 判断指定表是否是默认数据库的表
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static bool IsDefaultDb(string entityName)
        {
            switch (entityName)
            {
                case nameof(SysTenant):
                case nameof(SysAllUser):
                case nameof(SysApp):
                case nameof(SysMenu):
                case nameof(SysFile):
                case nameof(SysDictData):
                case nameof(SysDictType):
                case nameof(SysConfig):
                case nameof(AgentTenant):
                case "Complaint"://投诉
                case "Product"://产品
                case "BaseGoods"://基础商品Channel
                case "Channel"://商品渠道
                case "AllStudent":
                case "Merchant"://商户
                case "BaseGoodsProduct"://基础商品-产品关联
                case "Order"://订单表
                case "TrainInventoryLog": //库存添加记录表
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 根据表名返回对应的数据库连接
        /// </summary>
        /// <param name="tt"></param>
        /// <returns></returns>
        public static SqlSugarScope GetSqlSugarClient<T>(this T tt) where T : class 
        {
            return GetClient(nameof(tt));
        }

        /// <summary>
        /// 根据表名返回对应的数据库连接
        /// </summary>
        /// <returns></returns>
        public static SqlSugarScope GetSqlSugarClient<T>() where T : class
        {
            return GetClient(typeof(T).Name);
        }

        /// <summary>
        /// 根据表名返回对应的数据库连接
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public static SqlSugarScope GetClient(string entityName, long? tenantId = null)
        {
            if (IsDefaultDb(entityName)) return DefaultClient;

            if (tenantId > 0)
            {

            }
            else
            {
                var loginUser = UserManager.GetLoginUser();
                tenantId = loginUser.TenantId;
                if (tenantId == null) throw Oops.Oh("未指定驾校");
            }

            // 使用 GetOrAdd + Lazy 确保线程安全且仅初始化一次
            var lazyClient = _tenantClients.GetOrAdd(tenantId.Value, id =>
                new Lazy<SqlSugarScope>(() =>
                {
                    // 这里只有在真正需要时才执行
                    var tenant = DefaultClient.Queryable<SysTenant>()
                        .Where(o => o.Id == id)
                        .First();

                    if (tenant == null || tenant.IsDeleted)
                    {
                        return null;
                    }

                    var connStr = App.Configuration.GetConnectionString("DefaultDbString");
                    connStr = connStr.Replace(CommonConst.DefaultDbName, tenant.Connection);

                    // 只在这里创建一次
                    return GetNewClient(connStr);
                }, LazyThreadSafetyMode.ExecutionAndPublication)
            );

            // 访问 Value 时会触发 Lazy 的工厂方法（如果还没创建的话）
            return lazyClient.Value ?? throw Oops.Bah("未找到此驾校或已关闭 {0}", tenantId);
        }

        /// <summary>
        /// 根据数据库连接字符串返回数据库连接
        /// </summary>
        /// <param name="connStr"></param>
        /// <returns></returns>
        public static SqlSugarScope GetNewClient(string connStr)
        {
            var connConfig = new ConnectionConfig()
            {
                ConnectionString = connStr,
                DbType = DbType.MySql,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute,
                MoreSettings = new ConnMoreSettings()
                {
                    IsAutoRemoveDataCache = true//自动清理缓存
                },
                ConfigureExternalServices = new ConfigureExternalServices()
                {
                    EntityNameService = (type, entity) =>
                    {
                        var attributes = type.GetCustomAttributes(true);
                        if (attributes.Any(it => it is TableAttribute))
                        {
                            entity.DbTableName = (attributes.First(it => it is TableAttribute) as TableAttribute).Name;
                        }
                    },
                    EntityService = (type, column) =>
                    {
                        var attributes = type.GetCustomAttributes(true);
                        if (attributes.Any(it => it is KeyAttribute))// by attribute set primarykey
                        {
                            column.IsPrimarykey = true; //有哪些特性可以看 1.2 特性明细
                        }
                        if (attributes.Any(it => it is ColumnAttribute))
                        {
                            column.DbColumnName = (attributes.First(it => it is ColumnAttribute) as ColumnAttribute).Name;
                        }
                    }
                }
            };

            var sqlSugarScope = new SqlSugarScope(connConfig,
            //全局上下文生效
            db =>
            {
                //执行超时时间
                db.Ado.CommandTimeOut = 30;

                db.Aop.OnLogExecuted = (sql, pars) =>
                {
                    var elapsedMs = db.Ado.SqlExecutionTime.TotalMilliseconds;

                    if (elapsedMs > slowSqlThreshold)
                    {
                        var logger = App.GetRequiredService<ILogger<SqlSugarClient>>();
                        logger.LogWarning("{0}ms慢SQL {1}", elapsedMs, sql);
                    }
                };

                db.Aop.DataExecuting = (oldValue, entityInfo) =>
                {
                    // 新增操作
                    if (entityInfo.OperationType == DataFilterType.InsertByObject)
                    {
                        // 主键(long)-赋值雪花Id
                        if (entityInfo.PropertyName == "Id" && entityInfo.EntityColumnInfo.PropertyInfo.PropertyType == typeof(long))
                        {
                            var id = ((dynamic)entityInfo.EntityValue).Id;
                            if (id == null || id == 0)
                                entityInfo.SetValue(Yitter.IdGenerator.YitIdHelper.NextId());
                        }

                        if (entityInfo.PropertyName == "CreatedTime")
                            entityInfo.SetValue(DateTime.Now);

                        var user = UserManager.GetLoginUser();

                        if (user != null)
                        {
                            switch (entityInfo.PropertyName)
                            {
                                case "TenantId":
                                    var tenantId = ((dynamic)entityInfo.EntityValue).TenantId;
                                    if (tenantId == null || tenantId == 0)
                                        entityInfo.SetValue(user.TenantId);
                                    break;
                                case "CreatedUserId":
                                    var createUserId = ((dynamic)entityInfo.EntityValue).CreatedUserId;
                                    if (createUserId == null || createUserId == 0)
                                        entityInfo.SetValue(user.UserId);
                                    break;
                                case "CreateOrgId":
                                    var createOrgId = ((dynamic)entityInfo.EntityValue).CreateOrgId;
                                    if (createOrgId == null || createOrgId == 0)
                                        entityInfo.SetValue(user.OrgId);
                                    break;
                                case "CreatedUserName":
                                    var name = ((dynamic)entityInfo.EntityValue).CreatedUserName;
                                    if (name == null)
                                        entityInfo.SetValue(user.Name);
                                    break;
                            }
                        }
                    }
                    // 更新操作
                    else if (entityInfo.OperationType == DataFilterType.UpdateByObject)
                    {
                        if (entityInfo.PropertyName == "UpdatedTime")
                            entityInfo.SetValue(DateTime.Now);

                        var user = UserManager.GetLoginUser();

                        if (user != null)
                        {
                            switch (entityInfo.PropertyName)
                            {
                                case "UpdatedUserId":
                                    var createUserId = ((dynamic)entityInfo.EntityValue).UpdatedUserId;
                                    if (createUserId == null || createUserId == 0)
                                        entityInfo.SetValue(user.UserId);
                                    break;
                                case "UpdatedUserName":
                                    var name = ((dynamic)entityInfo.EntityValue).UpdatedUserName;
                                    if (name == null)
                                        entityInfo.SetValue(user.Name);
                                    break;
                            }
                        }
                    }
                };

                #region 全局过滤

                //全局软删除过滤
                db.QueryFilter.AddTableFilter<IIsDeleted>(m => m.IsDeleted == false);

                #endregion
            });

            return sqlSugarScope;
        }
    }
}