using KoraDesk.Application.Interfaces;
using KoraDesk.Domain.Entities;
using KoraDesk.Domain.Enums;

namespace KoraDesk.Application.Services;

public class TicketService
{
    // Atributo que armazena o repositório
    private readonly ITicketRepository _ticketRepository;

    // Construtor
    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    // Buscar chamado por ID
    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        return ticket;
    }

    // Criar chamado
    public async Task<Ticket> CreateAsync(
        string title,
        string description,
        Guid requesterId,
        Guid categoryId,
        TicketPriority priority)
    {
        // Criar a entidade
        var ticket = new Ticket(
            title,
            description,
            requesterId,
            categoryId,
            priority
        );

        // Adicionar ao repositório
        await _ticketRepository.AddAsync(ticket);

        // Salvar no banco
        await _ticketRepository.SaveChangesAsync();

        //Retornar o chamado
        return ticket;

    } // Fim do método CreateAsync

} // Fim da classe TicketService