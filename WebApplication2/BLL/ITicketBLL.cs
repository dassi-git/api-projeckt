using WebApplication2.Models.DTO;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication2.BLL
{
    public interface ITicketBLL
    {
        Task<List<TicketDTO>> GetAllTickets();
        Task<TicketDTO> GetTicketId(int id);
        Task<TicketDTO> AddTicket(TicketDTO ticket);
        Task<bool> UpdateTicket(TicketDTO ticket);
        Task<bool> DeleteTicket(int id);
    }
}
