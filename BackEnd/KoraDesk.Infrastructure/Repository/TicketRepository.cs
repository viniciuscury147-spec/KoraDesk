using KoraDesk.Application.Interfaces;
using KoraDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using KoraDesk.Domain.Entities;

namespace KoraDesk.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly KoraDeskDbContext _context;

    public TicketRepository(KoraDeskDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        return ticket;
    }
    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
    }
    public void Remove(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
