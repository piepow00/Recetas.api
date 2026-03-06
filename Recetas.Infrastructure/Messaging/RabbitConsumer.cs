using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Recetas.Domain.Entities;
using Recetas.Domain.Enums;
using Recetas.Domain.Events;
using Recetas.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recetas.Infrastructure.Messaging
{
    public class RabbitConsumer
    {
        private readonly string _hostName = "127.0.0.1";
        private readonly int _port = 5672;
        private readonly string _userName = "admin";
        private readonly string _password = "admin";
        private readonly string _queueName = "cita_finalizada";
        public void Escuchar()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _hostName,
                Port = _port,
                UserName = _userName,
                Password = _password,
                VirtualHost = "/",
                RequestedHeartbeat = TimeSpan.FromSeconds(30),
                AutomaticRecoveryEnabled = true
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: _queueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var evento = JsonConvert.DeserializeObject<CitaFinalizadaEvent>(message);

                using (var context = new RecetasDbContext())
                {
                    var receta = new Receta
                    {
                        CitaId = evento.CitaId,
                        PacienteId = evento.PacienteId,
                        MedicoId = evento.MedicoId,
                        FechaCreacion = DateTime.Now,
                        Indicaciones = "Pendiente de indicaciones",
                        Estado= EstadoReceta.Activa
                    };

                    context.Recetas.Add(receta);
                    context.SaveChanges();
                }
            };

            channel.BasicConsume(
                queue: _queueName,
                autoAck: true,
                consumer: consumer);
        }
    }
}
