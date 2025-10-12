using SevenOClock.AuthAPI.Application.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.Abstractions
{
    public interface IMessageBus
    {
        Task PublishAsync(UserCreatedIntegrationEvent evt, string routingKey = "users.created");
    }
}
