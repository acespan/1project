using Microsoft.AspNetCore.Identity;
using SevenOClock.AuthAPI.Application.Abstractions;
using SevenOClock.AuthAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Application.UseCases
{
    public class VerifyOtpAndIssueToken
    {
        private readonly IOtpService _otp;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IMessageBus _bus;

        public VerifyOtpAndIssueToken(
            IOtpService otp,
            UserManager<AppUser> userManager,
            ITokenService tokenService,
            IMessageBus bus)
        {
            _otp = otp; _userManager = userManager; _tokenService = tokenService; _bus = bus;
        }

        public async Task<(string jwt, Guid userId)> HandleAsync(string phone, string code)
        {
            if (!await _otp.ValidateAsync(phone, code))
                throw new UnauthorizedAccessException("OTP is invalid or expired.");

            // найти или создать пользователя по номеру телефона
            var user = await _userManager.FindByNameAsync(phone);
            if (user is null)
            {
                user = new AppUser { UserName = phone, PhoneNumber = phone };
                var res = await _userManager.CreateAsync(user);
                if (!res.Succeeded) throw new Exception(string.Join(";", res.Errors.Select(e => e.Description)));

                // событие в шину для UserAPI
                //UserCreatedIntegrationEvent надо подвязать к UserCreatedIntegrationEventUserCreatedIntegrationEvent
                await _bus.PublishAsync(new Contracts.UserCreatedIntegrationEvent(
                    Guid.Parse(user.Id), phone, DateTime.UtcNow));
            }

            var jwt = _tokenService.CreateJwt(Guid.Parse(user.Id), user.PhoneNumber ?? phone);
            return (jwt, Guid.Parse(user.Id));
        }
    }
}
