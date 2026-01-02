using System;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using ShippingService.Model;
using ShippingService.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ShippingService.kafka
{
    public class KafkaConsumer : IHostedService
    {
        private readonly string _bootstrapServers;
        private readonly string _topic;
        private readonly string _groupId;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private CancellationTokenSource _cts;
        private Task _consumerTask;

        public KafkaConsumer(IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
        {
            _bootstrapServers = configuration["Kafka:BootstrapServers"];
            _topic = configuration["Kafka:Topic"];
            _groupId = configuration["Kafka:GroupId"];
            _serviceScopeFactory = serviceScopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _consumerTask = Task.Run(() => StartConsuming(_cts.Token), _cts.Token);
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _cts.Cancel();
            await _consumerTask;
        }

        private void StartConsuming(CancellationToken cancellationToken)
        {
            var config = new ConsumerConfig
            {
                GroupId = _groupId,
                BootstrapServers = _bootstrapServers,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using (var consumer = new ConsumerBuilder<Ignore, string>(config).Build())
            {
                consumer.Subscribe(_topic);

                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        try
                        {
                            var cr = consumer.Consume(cancellationToken);
                            Order order = JsonConvert.DeserializeObject<Order>(cr.Value);
                            Console.WriteLine($"Order Details: {order.Status}, Order Date: {order.OrderDate}");
                            Console.WriteLine($"Consumed message '{cr.Value}' at: '{cr.TopicPartitionOffset}'.");

                            var scope = _serviceScopeFactory.CreateScope();
                            var ShippingService = scope.ServiceProvider.GetRequiredService< ShippingServiceCore>();

                            try
                            {
                                 ShippingService.ShipOrder(order);
                            }
                            finally
                            {
                                // Dispose of scope as needed
                                //scope.Dispose();
                            }

                            // Create a scoped service instance of ShippingService
                            //using (var scope = _serviceScopeFactory.CreateScope())
                            //{
                            //    var ShippingService = scope.ServiceProvider.GetRequiredService<ShippingService>();
                            //    ShippingService.NotifyOrder(order);
                            //}
                        }
                        catch (ConsumeException e)
                        {
                            Console.WriteLine($"Error occurred: {e.Error.Reason}");
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    consumer.Close();
                }
            }
        }
    }
}
