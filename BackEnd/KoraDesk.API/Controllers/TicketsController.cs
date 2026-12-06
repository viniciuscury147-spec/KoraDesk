using Microsoft.AspNetCore.Mvc;
using KoraDesk.Infrastructure.Persistence;
using KoraDesk.Domain.Entities;
using KoraDesk.API.Contracts.Tickets;
using Microsoft.EntityFrameworkCore;
using KoraDesk.Domain.Enums;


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

    //Filtro para procurar por titulo.
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? title)
    {
        List<Ticket> tickets;
            
            if (string.IsNullOrWhiteSpace(title))
            {
            tickets = await _context.Tickets.ToListAsync();
            }
            else
            {
            tickets = await _context.Tickets
               .Where(ticket => ticket.Title.Contains(title))
               .ToListAsync();

            }

            return Ok(tickets);
        
    }


    // Filtro para procurar por ID

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        Console.WriteLine($"ID recebido: {id}");
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);
        Console.WriteLine($"Chamado encontrado: {ticket != null}");

        if (ticket == null)
        {
            return NotFound(new { mensagem = "Id não encontrado" });
        }

        return Ok(ticket);
    }

    //Troca o status de um ticket   
    [HttpPut("{id}/status")]

    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] TicketStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            return BadRequest(new { mensagem = "Status inválido." });
        }
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t =>t.Id == id);

        if (ticket == null)
        {
            return NotFound(new { mensagem = "Ticket não encontrado" });
        }

        try
        {
            ticket.ChangeStatus(newStatus);
        }
        catch(InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = $"{ex.Message}" });
        }
        await _context.SaveChangesAsync();
        return Ok(ticket);  


    }

    // Alterar a prioridade do Ticket
    [HttpPut("{id}/priority")]
    public async Task<IActionResult> UpdatePriority(
        Guid id,
        [FromBody] TicketPriority newPriority)
    {
        if (!Enum.IsDefined(newPriority))
        {
            return BadRequest(new { mensagem = "Prioridade invalida" });
        }
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound(new { mensagem = "Ticket não encontrado" });
        }
        ticket.ChangePriority(newPriority);   
        await _context.SaveChangesAsync();
        return Ok(ticket);
    }
} 