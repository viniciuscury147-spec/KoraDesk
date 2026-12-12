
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

    // Filtros para procurar tickets por título e status.
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? title,
        [FromQuery] TicketStatus? status,
        [FromQuery] TicketPriority? priority,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _context.Tickets.AsQueryable();

        // Filtro por título
        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(ticket => ticket.Title.Contains(title));
        }

        // Filtro por status
        if (status.HasValue)
        {
            query = query.Where(ticket => ticket.Status == status.Value);
        }

        //Filtro por prioridade
        if (priority.HasValue)
        {
            query = query.Where(ticket => ticket.Priority == priority.Value);
        }

        //Numero de paginas e quantos tickets por pagina
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest("A página deve ser maior que 0 e o tamanho da página deve estar entre 1 e 100.");
        }
        int skip = (page - 1) * pageSize;
        int totalItems = await query.CountAsync();
        query = query.Skip(skip).Take(pageSize);

        int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);


        var tickets = await query.ToListAsync();

        return Ok(new
        {
            items = tickets,
            totalItems = totalItems,
            page = page,
            pageSize = pageSize,
            totalPages = totalPages

        });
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
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new { mensagem = "Ticket não encontrado" });
            }

            try
            {
                ticket.ChangeStatus(newStatus);
            }
            catch (InvalidOperationException ex)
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

        // Atribui um técnico ao chamado
        [HttpPut("{id}/technician")]
        public async Task<IActionResult> Updatetechnician(
            Guid id,
            [FromBody] Guid technicianId)
        {
            if (technicianId == Guid.Empty)
            {
                return BadRequest(new { mensagem = "Técnico invalido." });
            }

            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new { mensagem = "Ticket não encontrado" });
            }

            ticket.AssignTechnician(technicianId);

            await _context.SaveChangesAsync();

            return Ok(ticket);
        }

        //Apagar um ticket do banco
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(Guid id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new { mensagem = "Ticket não encontrado" });
            }

            _context.Tickets.Remove(ticket);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }


