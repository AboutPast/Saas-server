using Magic.Application.Service.BusManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.BusManagement
{
    public interface IBusAppointmentService
    {
        Task AddBusAppointment(AddBusAppointmentInput input);
        Task DeleteBusAppointment(DeleteBusAppointmentInput input);
        Task<dynamic> GetBusAppointment([FromQuery]GetBusAppointmentInput input);
        Task<dynamic> BusAppointmentDetail([FromQuery] BusAppointmentDetailInput input);
        Task UpdateBusAppointment(UpdateBusAppointmentInput input);
        Task UpdateBusAppointmentStatus(UpdateBusAppointmentStatusInput input);
        Task<BusSurpusOutput> GetBusSurpus([FromQuery] GetBusSurpusInput input);
        Task<object> QueryBusSchedulingList([FromQuery] QueryBusSchedulingListInput input);
    }
}
