using Microsoft.AspNetCore.Mvc;
using KoraDesk.Infrastructure.Persistence;
using KoraDesk.Domain.Entities;
using KoraDesk.API.Contracts.Tickets;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;

namespace KoraDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly KoraDeskDbContext _context;

    public TicketsController(KoraDeskDbContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var ticket = new Ticket(
            request.Title,
            request.Description,
            request.RequesterId,
            request.CategoryId,
            request.Priority
        );

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return Created($"/api/tickets/{ticket.Id}", ticket);

    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _context.Tickets.ToListAsync();

        return Ok(tickets);
    }
}