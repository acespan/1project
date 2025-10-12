using Microsoft.EntityFrameworkCore.Storage;
using SevenOClock.AuthAPI.Application.Abstractions;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Infrastructure.Redis
{
    public class RedisOtpService : IOtpService
    {
        private readonly StackExchange.Redis.IDatabase _db;
        private readonly string _prefix = "otp:";

        public RedisOtpService(IConnectionMultiplexer mux) => _db = mux.GetDatabase();

        public async Task<string> GenerateAndStoreAsync(string phone, TimeSpan ttl)
        {
            var code = Random.Shared.Next(100000, 999999).ToString();
            await _db.StringSetAsync(_prefix + phone, code, ttl);
            return code;
        }

        public async Task<bool> ValidateAsync(string phone, string code)
        {
            var key = _prefix + phone;
            var saved = await _db.StringGetAsync(key);
            if (saved.IsNullOrEmpty) return false;
            var ok = saved.ToString() == code;
            if (ok) await _db.KeyDeleteAsync(key);
            return ok;
        }
    }
}
