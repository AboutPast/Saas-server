using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess.Dto
{
    public class ZHTAccessInput
    {

    }
    public class AddOrganizationInput
    {
        public List<AddOrg> List { get; set; }
    }
    public class AddOrg
    {
        /// <summary>
        /// 组织架构唯一编码(限制最多32字符)
        /// </summary>
        public string Org_code { get; set; }
        /// <summary>
        /// 上级组织架构唯一编码(限制最多32字符)，值为空，则为顶级组织架构
        /// </summary>
        public string Parent_code { get; set; }
        /// <summary>
        /// 组织名称(限制最多32字符)
        /// </summary>
        public string Name { get; set; }

    }
    public class ResultOrg : AddOrg
    {
        public string Message { get; set; }
    }
    public class AddOrgResult
    {
        public List<ResultOrg> Success_list { get; set; }
        public List<ResultOrg> Failure_list { get; set; }
    }
    public class Person
    {
        public string person_code { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string org_code { get; set; }
        public string job_num { get; set; }
        public int certificate_type { get; set; }
        public string id_card_num { get; set; }
        public string remark { get; set; }
    }
    public class AddPerson
    {
        public string Operator { get; set; }
        public List<Person> list { get; set; }
    }
    public class AddPersonResult
    {
        public List<AddPersonSuccess> success_list { get; set; }
        public List<AddPersonFailure> failure_list { get; set; }
    }
    public class AddPersonSuccess
    {
        public string person_code { get; set; }
        public string name { get; set; }
    }
    public class AddPersonFailure : AddPersonSuccess
    {
        public string message { get; set; }
    }
    public class AddFace
    {
        public string Operator { get; set; }
        public List<Face> list { get; set; }
    }
    public class Face
    {
        public string person_code { get; set; }
        public string face_base64 { get; set; }
    }
    public class AddFaceResult
    {
        public List<Faceresult> success_list { get; set; }
        public List<Faceresult> failure_list { get; set; }
    }
    public class Faceresult
    {
        public string person_code { get; set; }
    }

    public class BatchAddPersonnelInput
    {
        public string Operator { get; set; }
        /// <summary>
        /// 学员Id
        /// </summary>
        public List<long> Id { get; set;}
    }

    public class DeleteOrganizationInput
    {
        public string Org_code { get; set; }
    }

    public class DeletePersonnelInput
    {
        public string Operator { get; set; }
        public List<long> list { get; set; }
    }

    public class QueryOwnerInfoInput
    {
        public int Page_number { get; set; }
        public int Page_size { get; set; }
    }

    public class QueryAcmsPrivilegeInput
    {
        public string person_code { get; set; }
    }

    public class QueryAcmsPrivilegeOutput : ZHTAccessResult
    {
        public new List <long> Data { get; set; }
    }

    public class QueryOwnerInfoOutput
    {
        public int Page_num {  get; set; }
		public int Page_size { get; set; }
        public int Total { get; set; }
        public List<OwnerInfo> List { get; set;}
    }

    public class OwnerInfo
    {
        public int Id { get; set; }
        public string Person_code { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Org_code { get; set; }
        public int Certificate_type { get; set; }
        public string Id_card_num { get; set; }
        public string Remark { get; set; }
        public string Door_id {  get; set; }
    }

    public class ExternalDeviceListInput
    {
        public long? Door_id { get; set;}
        public string Ip { get; set; }
    }

    public class ExternalDeviceListResult : ZHTAccessResult
    {
        public new List<ExternalDeviceDetail> Data { get; set; }
    }

    public class ExternalDeviceDetail
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Brand { get; set; }
        public int Online_status { get; set; }
        public List<long> Door_Id_List { get; set; }
        public string Ip { get; set; }  
        public int Port {  get; set; }
        public string Area_Name {  get; set; }
    }

    public class EditAcms
    {
        public string Operator { get; set; }
        public List<Acrms> list { get; set; }
    }
    public class Acrms
    {
        public string person_code { get; set; }
        public List<long> door_id_list { get; set; }
    }
    public class EditAcmsResult
    { 
        public List<Faceresult> success_list { get; set; }
        public List<EditAcrmsFailure> failure_list { get; set; }
    }
    public class EditAcrmsFailure
    { 
        public string person_code { get; set; }
        public string message { get; set; }
    }
    public class EditAcmsTime
    {
        public string Operator { get; set; }
        public List<AcmsTime> list { get;set;}
    }
    public class EditAcmsTimeResult
    { 
        public List<Faceresult> success_list { get; set; }
        public List<EditAcrmsFailure> failure_list { get; set; }
    }
    public class AcmsTime
    {
        public string person_code { get; set; }
        public List<long> door_id_list { get; set; }
        //通行权限开始时间YYYY-DD-MM HH:MM:SS
        public DateTime start_time { get; set; }
        //通行权限结束时间YYYY-DD-MM HH:MM:SS
        public DateTime end_time { get; set; }
        //人员通行权限状态：1启用，0禁用（值为空，则默认启用）
        public int? is_valid { get; set; }
    }

    public class BatchAddFaceAccessInput : BatchAddPersonnelInput
    {

    }

    public class DoorInfo
    {
        public long Door_id { get; set; }
        public string Door_name { get; set; }
    }

    public class DeleteFaceAccessInput : DeletePersonnelInput
    {
    }

    public class QueryDoorInfoResult : ZHTAccessResult
    {
        public new List<DoorInfo> Data { get; set; }
    }

    public class ZHTAccessResult
    {
        public int? ResuleCode { get; set; }
        public string Message { get; set; }
        public virtual string Data { get; set; }
        public bool Success { get; set; }
    }

    public class ZHTAccessResult<T>
    {
        public int? ResuleCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public bool Success { get; set; }
    }
}