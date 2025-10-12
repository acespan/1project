using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.Abstractions
{
    public interface IOtpService
    {
        Task<string> GenerateAndStoreAsync(string phone, TimeSpan ttl);
        Task<bool> ValidateAsync(string phone, string code);
    }
}
