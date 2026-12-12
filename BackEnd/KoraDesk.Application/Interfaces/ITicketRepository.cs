using KoraDesk.Domain.Entities;


namespace KoraDesk.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id);
  
    Task AddAsync(Ticket ticket);

    void Remove(Ticket ticket);

    Task SaveChangesAsync();
}