namespace WebAPI.Services;

public interface IKafkaProducer
{
    Task ProduceAsync<T>(string topic, T payload);
}
