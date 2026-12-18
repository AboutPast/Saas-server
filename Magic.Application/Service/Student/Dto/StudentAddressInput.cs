namespace Magic.Application.Service.Student.Dto
{
    public class StudentAddressInput
    {
        /// <summary>
        /// 学生Id
        /// </summary>           
        public long StudentId { get; set; }

        /// <summary>
        /// 上车街镇
        /// </summary>           
        public string StreetTown { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long? StreetTownId { get; set; }

        /// <summary>
        /// 上车站点
        /// </summary>           
        public string Site { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long? SiteId { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        public string PickupLocation { get; set; } = "";
    }

    public class AddStudentAddressInput : StudentAddressInput
    {

    }

    public class UpdateStudentAddressInput : StudentAddressInput
    {

    }

    public class GetStudentAddressInput
    {
        public long StudentId { get; set; }
    }
}
