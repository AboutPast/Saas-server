using System.ComponentModel;

namespace Models
{
    ///<summary>
    ///学生住址
    ///</summary>
    [SugarTable("studentaddress")]
    [Description("学生住址")]
    public class StudentAddress : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学生Id
        /// </summary>           
        public long StudentId { get; set; }

        /// <summary>
        /// 上车街镇
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string StreetTown { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public long? StreetTownId { get; set; }

        /// <summary>
        /// 上车站点
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Site { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public long? SiteId { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string PickupLocation { get; set; }
    }
}