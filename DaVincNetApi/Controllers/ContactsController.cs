using DaVincNetApi.Contacts.Commands;
using DaVincNetApi.Contacts.Entities;
using DaVincNetApi.Contacts.Queries;
using DaVincNetApi.Contacts.Repositories;
using DaVincNetApi.Mediator;
using DaVincNetApi.Mediator.Notifications;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DaVincNetApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController(
    ILogger<ContactsController> logger,
    INotificationHandler<DomainNotification> notifications, 
    IMediatorHandler mediator,
    IContactRepository contactRepository) : ApiController(logger, notifications)
{
    private readonly IMediatorHandler _mediator = mediator;
    private readonly IContactRepository _contactRepository = contactRepository;

    [HttpPost("Create")]
    public async Task<IActionResult> CreateContact([FromBody] CreateContactCommand command,
            CancellationToken cancellationToken)
    {
        var result = await _mediator.SendCommand(command, cancellationToken);
        return ResponseApi(result);
    }

    [HttpPut("Update/{contactID}")]
    public async Task<IActionResult> UpdateContact(Guid contactID, [FromBody] UpdateContactCommand command,
            CancellationToken cancellationToken)
    {
        command.Id = contactID;
        var result = await _mediator.SendCommand(command, cancellationToken);
        return ResponseApi(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetContactById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var contact = await _contactRepository.GetByIdAsync(id, cancellationToken);
            if (contact == null)
            {
                return NotFound(new { Message = "Contato não encontrado" });
            }

            var telefones = await _contactRepository.GetTelefonesByContactIdAsync(id, cancellationToken);
            
            var result = new ContactDto
            {
                Id = contact.Id,
                Nome = contact.Nome,
                Idade = contact.Idade,
                Telefones = telefones.Select(t => new TelefoneDto 
                { 
                    Numero = t.Numero 
                }).ToList()
            };

            return ResponseApi(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar contato por ID {Id}", id);
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }

    [HttpGet("GetPaginated")]
    public async Task<IActionResult> GetPaginated([FromQuery] PaginationsFilterModel paginationsFilterModel, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _mediator.Query(new GetAllPaginatedQuery(paginationsFilterModel), cancellationToken);

            var metadata = new
            {
                result.TotalCount,
                result.PageSize,
                result.CurrentPage,
                result.TotalPages,
                result.HasPrevious,
                result.HasNext
            };

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(metadata));
            Response.Headers.Add("Access-Control-Expose-Headers", "X-Pagination");

            return ResponseApi(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar contatos paginados");
            return StatusCode(500, new { Message = "Erro interno do servidor" });
        }
    }
}
