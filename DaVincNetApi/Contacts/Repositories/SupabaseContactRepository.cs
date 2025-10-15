using DaVincNetApi.Contacts.Entities;
using Supabase;

namespace DaVincNetApi.Contacts.Repositories
{
    public class SupabaseContactRepository : IContactRepository
    {
        private readonly Client _supabaseClient;
        private readonly ILogger<SupabaseContactRepository> _logger;

        public SupabaseContactRepository(Client supabaseClient, ILogger<SupabaseContactRepository> logger)
        {
            _supabaseClient = supabaseClient;
            _logger = logger;
        }

        public async Task<Guid> CreateAsync(Contact contact, CancellationToken cancellationToken)
        {
            try
            {
                if (contact.Id == Guid.Empty)
                {
                    contact.Id = Guid.NewGuid();
                }

                var result = await _supabaseClient
                    .From<Contact>()
                    .Insert(contact);

                if (result?.Models?.FirstOrDefault() is Contact insertedContact)
                {
                    return insertedContact.Id;
                }

                throw new InvalidOperationException("Falha ao criar contato - nenhum dado retornado");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar contato: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Contact contact, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _supabaseClient
                    .From<Contact>()
                    .Where(x => x.Id == contact.Id)
                    .Update(contact);

                if (result?.Models?.Any() == true)
                {
                    return true;
                }

                _logger.LogWarning("Nenhum contato encontrado para atualizar com ID: {ContactId}", contact.Id);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar contato: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _supabaseClient
                    .From<Contact>()
                    .Where(x => x.Id == id)
                    .Single();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar contato por ID {Id}: {Message}", id, ex.Message);
                return null;
            }
        }

        public async Task<Guid> CreateTelefoneAsync(Telefone telefone, CancellationToken cancellationToken)
        {
            try
            {
                if (telefone.Id == Guid.Empty)
                {
                    telefone.Id = Guid.NewGuid();
                }

                var result = await _supabaseClient
                    .From<Telefone>()
                    .Insert(telefone);

                if (result?.Models?.FirstOrDefault() is Telefone insertedTelefone)
                {
                    return insertedTelefone.Id;
                }

                throw new InvalidOperationException("Falha ao criar telefone - nenhum dado retornado");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar telefone: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> DeleteTelefonesByContactIdAsync(Guid contactId, CancellationToken cancellationToken)
        {
            try
            {
                await _supabaseClient
                    .From<Telefone>()
                    .Where(x => x.IdContato == contactId)
                    .Delete();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar telefones do contato {ContactId}: {Message}", contactId, ex.Message);
                return false;
            }
        }

        public async Task<(List<Contact> contacts, int totalCount)> GetPaginatedAsync(int page, int pageSize, string search, CancellationToken cancellationToken)
        {
            try
            {
                var offset = (page - 1) * pageSize;

                if (string.IsNullOrEmpty(search))
                {
                    var allContactsResult = await _supabaseClient.From<Contact>().Get();
                    var totalCount = allContactsResult?.Models?.Count ?? 0;

                    var paginatedResult = await _supabaseClient
                        .From<Contact>()
                        .Range(offset, offset + pageSize - 1)
                        .Order("NOME", Supabase.Postgrest.Constants.Ordering.Ascending)
                        .Get();

                    var contacts = paginatedResult?.Models ?? new List<Contact>();
                    
                    return (contacts, totalCount);
                }

                var filteredPaginatedResult = await _supabaseClient
                    .From<Contact>()
                    .Filter("NOME", Supabase.Postgrest.Constants.Operator.ILike, $"%{search}%")
                    .Range(offset, offset + pageSize - 1)
                    .Order("NOME", Supabase.Postgrest.Constants.Ordering.Ascending)
                    .Get();

                var filteredContacts = filteredPaginatedResult?.Models ?? new List<Contact>();

                return (filteredContacts, filteredPaginatedResult?.Models?.Count ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar contatos paginados: {Message}", ex.Message);
                return (new List<Contact>(), 0);
            }
        }

        public async Task<List<Telefone>> GetTelefonesByContactIdAsync(Guid contactId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _supabaseClient
                    .From<Telefone>()
                    .Where(x => x.IdContato == contactId)
                    .Get();

                return result?.Models ?? new List<Telefone>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar telefones do contato {ContactId}: {Message}", contactId, ex.Message);
                return new List<Telefone>();
            }
        }
    }
}