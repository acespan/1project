using Microsoft.Extensions.Logging;
using SevenOClock.AuthAPI.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Infrastructure.Sms
{
    public class StubSmsSender : ISmsSender
    {
        private readonly ILogger<StubSmsSender> _logger;

        public StubSmsSender(ILogger<StubSmsSender> logger) => _logger = logger;

        public Task SendAsync(string phone, string message)
        {
            _logger.LogInformation("[STUB] SMS to {Phone}: {Message}", phone, message);
            return Task.CompletedTask;
        }
    }
}
