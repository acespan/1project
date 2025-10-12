using SevenOClock.AuthAPI.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.UseCases
{
    public class RequestOtp
    {
        private readonly IOtpService _otp;
        private readonly ISmsSender _sms;

        public RequestOtp(IOtpService otp, ISmsSender sms)
        {
            _otp = otp; _sms = sms;
        }

        public async Task HandleAsync(string phone)
        {
            var code = await _otp.GenerateAndStoreAsync(phone, TimeSpan.FromMinutes(5));
            await _sms.SendAsync(phone, $"Ваш код: {code}");
        }
    }
}
