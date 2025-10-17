using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using SevenOClock.AuthAPI.Application.Abstractions;
using SevenOClock.AuthAPI.Application.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SevenOClock.AuthAPI.Infrastructure.Messaging
{
    public class RabbitMqMessageBus : IMessageBus, IDisposable
    {
        private readonly IConnection _conn;
        private readonly RabbitMQ.Client.IModel _ch;
        private readonly string _exchange;

        public RabbitMqMessageBus(string host, string exchange)
        {
            var factory = new ConnectionFactory
            {
                HostName = host,
                DispatchConsumersAsync = true // работает в версии >= 5.1.0
            };

            _conn = factory.CreateConnection();
            _ch = _conn.CreateModel();

            _exchange = exchange;
            _ch.ExchangeDeclare(exchange: _exchange, type: ExchangeType.Direct, durable: true);
        }

        public Task PublishAsync(UserCreatedIntegrationEvent evt, string routingKey = "users.created")
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evt));
            _ch.BasicPublish(_exchange, routingKey, basicProperties: null, body);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _ch?.Dispose();
            _conn?.Dispose();
        }
    }
}
