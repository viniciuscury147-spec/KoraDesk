using KoraDesk.Domain.Enums;

namespace KoraDesk.API.Contracts.Tickets;


public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid RequesterId {  get; set; }
    public Guid CategoryId { get; set; }
    public TicketPriority Priority { get; set; }
}

