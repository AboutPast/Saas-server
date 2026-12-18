using Magic.Core;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Wechat.Dto
{
    public class VerificationInput
    {
        /// <summary>
        /// openId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 身份标识 1表示学生，2表示教练
        /// </summary>
        public int Identity { get; set; }

        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string CardId { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }
    }

    public class VerificationOutput
    {
        /// <summary>
        /// 身份Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户类型 0表示游客 1表示学生 2表示教练
        /// </summary>
        public int UserType { get; set; }
        public bool IsTransfer { get; set; }
    }

    public class QueryAppointmentInput : PageInputBase
    {
        /// <summary>
        /// id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 预约状态 0已取消 1已预约 2待处理
        /// </summary>
        public int Status { get; set; }
    }

    public class CancelAppointmentOutput
    {
        public long Id { get; set; }
        public int Status { get; set; }
        public string Cause { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string PickupLocation { get; set; }
    }

    public class QueryAppointmentOutput
    {
        public long Id { get; set; }
        public int Status { get; set; }
        public string CarNumber { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string PickupLocation { get; set; }
        public int Type { get; set; }
    }

    public class AppointmentDetailInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }
    }

    public class AppointmentDetailOutput
    {
        public ShiftAppointmentDetail AppointmentDetail { get; set; }
        public ShiftSchedulingDetail SchedulingDetail { get; set; }
    }

    public class ShiftAppointmentDetail
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string TransferType { get; set; }
        public string StreetTownName { get; set; }
        public string ShiftSiteName { get; set; }
        public string PickupLocation { get; set; }
        public string Destination { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public float CancelAppointmentTime { get; set; }
    }

    public class ShiftSchedulingDetail
    {
        public string CarNumber { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string UseType { get; set; }
    }

    public class CoachModifiesStatusInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }

    public class GetCoachInput
    {
        /// <summary>
        /// 学生id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 科目
        /// </summary>
        public Subject Subject { get; set; }
    }

    public class GetTrainingTimeInput
    {
        /// <summary>
        /// 学生id
        /// </summary>
        public long Id { get; set; }
    }

    public class PersonalInfo
    {
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }
    }
    public class GetPersonalInfoInput
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        [Required]
        public long UserId { get; set; }
    }

    public class UpdatePersonalInfoInput : PersonalInfo
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
    }

    public class GetAddressInput : GetPersonalInfoInput
    {
        public string UserType { get; set; }
    }

    public class GetVerificationInfoInput : GetPersonalInfoInput
    {
        /// <summary>
        /// 用户类型 0表示游客 1表示学生 2表示教练
        /// </summary>
        [Required]
        public int UserType { get; set; }
    }

    public class GetConcurrentStudentsInput : GetPersonalInfoInput
    {

    }

    public class GetConcurrentStudentsOutput
    {
        public Subject Subject { get; set; }
        public List<ConcurrentStudents> concurrentStudents { get; set; }
    }

    public class ConcurrentStudents
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }

    public class WechatQueryForeignStudetsInput
    {
        [Required]
        public string Query { get; set; }
    }

    public class WechatQueryForeignStudetsOutput
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 性别
        /// </summary>      
        public string Sex { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>           
        public string CardId { get; set; }

        /// <summary>
        /// 地址
        /// </summary>           
        public string Address { get; set; }

        /// <summary>
        /// 日期
        /// </summary>           
        public DateTime? Date { get; set; }

        /// <summary>
        /// 身份证照片
        /// </summary>           
        public string CardPhotoUrl { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>           
        public string Audit { get; set; }
    }

    public class WeChatSignOutInput
    {
        public long UserId { get; set; }
    }
}
