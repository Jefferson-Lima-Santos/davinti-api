using MediatR;
using DaVincNetApi.Mediator.Messages;

namespace DaVincNetApi.Mediator
{
    public interface IMediatorHandler
    {
        Task PublishEvent<T>(T e, CancellationToken cancellationToken = default) where T : Event;
        Task<TResponse?> SendCommand<TResponse>(IRequest<TResponse> c, CancellationToken cancellationToken = default);
        Task<TResponse?> Query<TResponse>(IRequest<TResponse> query, CancellationToken cancellationToken = default);
    }

    public class MediatorHandler : IMediatorHandler
    {
        private readonly IMediator _mediator;

        public MediatorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<TResponse?> SendCommand<TResponse>(IRequest<TResponse> c, CancellationToken cancellationToken = default)
            => await _mediator.Send(c, cancellationToken);

        public async Task PublishEvent<T>(T e, CancellationToken cancellationToken = default) where T : Event
            => await _mediator.Publish(e, cancellationToken);

        public async Task<TResponse?> Query<TResponse>(IRequest<TResponse> query, CancellationToken cancellationToken = default)
        => await _mediator.Send(query, cancellationToken);
    }
}
