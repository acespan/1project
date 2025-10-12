using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SevenOClock.AuthAPI.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Infrastructure.Sms
{
    public class DevinoSmsSender : ISmsSender
    {
        private readonly HttpClient _client;
        private readonly ILogger<DevinoSmsSender> _logger;
        private readonly string _apiKey;

        public DevinoSmsSender(HttpClient client, IConfiguration config, ILogger<DevinoSmsSender> logger)
        {
            _client = client;
            _logger = logger;
            _apiKey = config["Sms:ApiKey"] ?? throw new InvalidOperationException("Sms:ApiKey not configured");
        }

        public async Task SendAsync(string phone, string message)
        {
            var payload = new { Phone = phone, Text = message, ApiKey = _apiKey };

            var response = await _client.PostAsJsonAsync("/api/send", payload);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("SMS sending failed: {StatusCode} {Reason}", response.StatusCode, response.ReasonPhrase);
                throw new Exception($"SMS sending failed: {response.StatusCode}");
            }

            _logger.LogInformation("SMS sent successfully to {Phone}", phone);
        }
    }
}
