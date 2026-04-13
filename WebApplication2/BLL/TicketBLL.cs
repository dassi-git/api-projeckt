
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.DAL;
using WebApplication2.Models.DTO;

namespace WebApplication2.BLL;
public class TicketServiceBLL : ITicketBLL
{
    private readonly ITicketDAL _ticketDal;

    public TicketServiceBLL(ITicketDAL ticketDal)
    {
        _ticketDal = ticketDal;
    }

    public Task<List<TicketDTO>> GetAllTickets() => _ticketDal.GetAllTickets();

    public Task<TicketDTO> AddTicket(TicketDTO ticket) => _ticketDal.Create(ticket);

    public Task<bool> UpdateTicket(TicketDTO ticket) => _ticketDal.Update(ticket);

    public Task<bool> DeleteTicket(int id) => _ticketDal.Delete(id);

    public Task<TicketDTO> GetTicketId(int id) => _ticketDal.GetById(id);
}

