using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.Contracts
{
    //To Library
    public record UserCreatedIntegrationEvent(
        Guid UserId,
        string PhoneNumber,
        DateTime CreatedUtc);
}
