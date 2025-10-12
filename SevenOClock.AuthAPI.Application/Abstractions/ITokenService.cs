using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.Abstractions
{
    public interface ITokenService
    {
        string CreateJwt(Guid userId, string phone);
    }
}
