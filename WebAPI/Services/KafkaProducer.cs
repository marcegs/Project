using System.Text.Json;
using Confluent.Kafka;

namespace WebAPI.Services;

public class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly string _bootstrapServers;

    public KafkaProducer()
    {
        _bootstrapServers = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP_SERVERS") ?? Environment.GetEnvironmentVariable("KAFKA__BOOTSTRAP_SERVERS") ?? "localhost:9092";
        var config = new ProducerConfig { BootstrapServers = _bootstrapServers };
        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public async Task ProduceAsync<T>(string topic, T payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var msg = new Message<Null, string> { Value = json };
        try
        {
            var dr = await _producer.ProduceAsync(topic, msg);
            // optionally log dr.Status/Offset
        }
        catch (ProduceException<Null, string> ex)
        {
            // For now, just write to console; in real app use ILogger
            Console.Error.WriteLine($"Failed to produce message to {topic}: {ex.Error.Reason}");
        }
    }

    public void Dispose()
    {
        try
        {
            _producer.Flush(TimeSpan.FromSeconds(5));
            _producer.Dispose();
        }
        catch
        {
        }
    }
}
