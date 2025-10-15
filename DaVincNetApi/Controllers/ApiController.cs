using MediatR;
using Microsoft.AspNetCore.Mvc;
using DaVincNetApi.Mediator.Notifications;
using DaVincNetApi.Response;

namespace DaVincNetApi.Api.Controllers
{
    public class ApiController : ControllerBase
    {
        protected ILogger _logger;
        protected readonly DomainNotificationHandler _notifications;
        protected ApiController(ILogger logger, INotificationHandler<DomainNotification> notifications)
        {
            _logger = logger;
            _notifications = (DomainNotificationHandler)notifications;
        }

        protected ActionResult ResponseApi(object? result = null)
        {
            if (!_notifications.HasNotifications())
            {
                return Ok(new Result
                {
                    Succeeded = true,
                    Data = result
                });
            }

            return BadRequest(new Result()
            {
                Succeeded = false,
                Errors = _notifications.GetNotifications().Select(n => new MessageError { Key = n.Key, Message = n.Value }).ToArray()
            });
        }
    }
}
