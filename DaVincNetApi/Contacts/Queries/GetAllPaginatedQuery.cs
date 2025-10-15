using DaVincNetApi.Contacts.Repositories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DaVincNetApi.Contacts.Queries
{
    public class PagedList<T> : List<T>
    {
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public int PageSize { get; private set; }
        public int TotalCount { get; private set; }

        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => TotalPages > CurrentPage;

        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalCount = count;
            PageSize = pageSize != 0 ? pageSize : count;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling((double)count / (pageSize != 0 ? pageSize : count));
            AddRange(items);
        }
    }

    public class PaginationsFilterModel
    {
        public string search { get; set; } = string.Empty;
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 25;
    }

    public class GetAllPaginatedQuery : IRequest<PagedList<ContactDto>>
    {
        public GetAllPaginatedQuery(PaginationsFilterModel paginationsFilterModel)
        {
            PaginationsFilterModel = paginationsFilterModel;
        }
        public PaginationsFilterModel PaginationsFilterModel { get; }
    }

    public class GetAllPaginatedQueryHandler : IRequestHandler<GetAllPaginatedQuery, PagedList<ContactDto>>
    {
        private readonly IContactRepository _contactRepository;

        public GetAllPaginatedQueryHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<PagedList<ContactDto>> Handle(GetAllPaginatedQuery request, CancellationToken cancellationToken)
        {
            var (contacts, totalCount) = await _contactRepository.GetPaginatedAsync(
                request.PaginationsFilterModel.page,
                request.PaginationsFilterModel.pageSize,
                request.PaginationsFilterModel.search,
                cancellationToken);

            var contactsDtos = new List<ContactDto>();

            foreach (var contact in contacts)
            {
                var telefones = await _contactRepository.GetTelefonesByContactIdAsync(contact.Id, cancellationToken);
                
                contactsDtos.Add(new ContactDto
                {
                    Id = contact.Id,
                    Nome = contact.Nome,
                    Idade = contact.Idade,
                    Telefones = telefones.Select(t => new TelefoneDto
                    {
                        Numero = t.Numero
                    }).ToList()
                });
            }

            return new PagedList<ContactDto>(contactsDtos, totalCount, request.PaginationsFilterModel.page, request.PaginationsFilterModel.pageSize);
        }
    }
}
