using DaVincNetApi.Contacts.Entities;

namespace DaVincNetApi.Contacts.Repositories
{
    public interface IContactRepository
    {
        Task<Guid> CreateAsync(Contact contact, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Contact contact, CancellationToken cancellationToken);
        Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<Guid> CreateTelefoneAsync(Telefone telefone, CancellationToken cancellationToken);
        Task<bool> DeleteTelefonesByContactIdAsync(Guid contactId, CancellationToken cancellationToken);
        Task<(List<Contact> contacts, int totalCount)> GetPaginatedAsync(int page, int pageSize, string search, CancellationToken cancellationToken);
        Task<List<Telefone>> GetTelefonesByContactIdAsync(Guid contactId, CancellationToken cancellationToken);
    }
}
