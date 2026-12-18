using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class GetProcessedInput
    {
        /// <summary>
        /// 用户id
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        [Required]
        public int UserType { get; set; }
    }

    public class ProcessedOutput
    {
        public List<PracticeCar> PracticeCars { get; set; }
        public List<PickUp> ShiftPickUp { get; set; }
        public List<PickUp> BusPickUp { get; set; }
        public List<BusRecords> BusRecords { get; set; }
        public List<ShiftRecords> ShiftRecords { get; set; }
    }

    public class PracticeCar
    {
        public long Id { get; set; }
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string PracticeLocation { get; set; }
    }

    public class PickUp
    {
        public long Id { get; set; }
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string PickupLocation { get; set; }
    }

    public class BusRecords
    {
        public string AppointmentDate { get; set; }
        public string RouteName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int BusType { get; set; }
        public string CarNumber { get; set; }
        public int PeopleNumber { get; set; }
    }

    public class ShiftRecords
    {
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int ShiftType { get; set; }
        public string CarNumber { get; set; }
        public int PeopleNumber { get; set; }
    }

    public class ShiftScheduling
    {
        public long Id { get; set; }
        public string CarNumber { get; set;}
    }

    public class ShiftApps
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int TransferType { get; set; }
    }

    public class GetStudentInfoInput : PageInputBase
    {
        /// <summary>
        /// 教练id
        /// </summary>
        [Required]
        public long CoachId { get; set; }

        /// <summary>
        /// 学生姓名
        /// </summary>
        public string StudentName { get; set; }
    }

    public class GetStudentInfoOutput
    {
        public DateTime ExamDate { get; set; }
        public Subject Subject { get; set; }
        public List<StudentInfo> StudentInfo { get; set; } = new List<StudentInfo>();
    }

    public class StudentInfo
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string State { get; set; }
    }

    public class GetStudentDetailInput
    {
        /// <summary>
        /// 学生id
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 考试日期
        /// </summary>
        public DateTime ExamDate { get; set; }
    }

    public class StudentDetail
    {
        public string Name { get; set; }
        public string Sex { get; set; }
        public string Phone { get; set; }
        public string ExamType { get; set; }
        public string ExamDate { get; set; }
        public Subject Subject { get; set; }
        public int ExamCount { get; set; }
        public string CreatedTime { get; set; }
        public string Location { get; set; }    
    }

    public class GetPickDropStudentInput : PageInputBase
    {
        /// <summary>
        /// 教练id
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// 状态 0代表待接送，1代表已完成
        /// </summary>
        [Required]
        public int Status { get; set; }
    }

    public class PikeSendDetail
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int Status { get; set; }
    }

    public class PickSend : PikeSendDetail
    {
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Type { get; set; }
    }

    public class GetPickDropStudentOutput
    {
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int Type { get; set; }
        public List<PikeSendDetail> PikeSends { get; set; } = new List<PikeSendDetail>();
    }

    public class WechatCheckStatusInput
    {
        /// <summary>
        /// 学生id
        /// </summary>
        public long? StudentId { get; set; }
    }

    public class QueryIsTransferInput
    {
        /// <summary>
        /// 学生id
        /// </summary>
        public long Id { get; set; }
    }
    
    public class QueryStudentStateInput : QueryIsTransferInput { }

    public class QueryIsSysOauthUserInput
    {
        public string OpenId { get; set; }
    }
}
