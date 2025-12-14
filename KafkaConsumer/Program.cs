using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.AddEnvironmentVariables();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
    })
    .ConfigureServices((context, services) =>
    {
        // no DI services required for this simple consumer
    })
    .Build();

var config = new ConfigurationBuilder()
    .AddEnvironmentVariables()
    .Build();

var loggerFactory = LoggerFactory.Create(lb => lb.AddConsole());
var logger = loggerFactory.CreateLogger("KafkaConsumer");

// Read configuration from environment variables, with defaults
var bootstrapServers = config["KAFKA__BOOTSTRAP_SERVERS"] ?? config["KAFKA_BOOTSTRAP_SERVERS"] ?? "localhost:9092";
var groupId = config["KAFKA__GROUP_ID"] ?? config["KAFKA_GROUP_ID"] ?? "product-consumer-group";

var topics = new[] { "product.created", "product.deleted", "product.updated" };

var consumerConfig = new ConsumerConfig
{
    BootstrapServers = bootstrapServers,
    GroupId = groupId,
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = true
};

// Ensure topics exist before subscribing
var adminConfig = new AdminClientConfig { BootstrapServers = bootstrapServers };
using (var adminClient = new AdminClientBuilder(adminConfig).Build())
{
    try
    {

        var topicSpecifications = topics.Select(t => new TopicSpecification { Name = t, NumPartitions = 1, ReplicationFactor = 1 }).ToList();
        adminClient.CreateTopicsAsync(topicSpecifications).GetAwaiter().GetResult();
        logger.LogInformation("Topics created (or already existed).");
    }
    catch (CreateTopicsException e)
    {
        foreach (var result in e.Results)
        {
            if (result.Error.Code != ErrorCode.TopicAlreadyExists)
            {
                logger.LogError("An error occurred creating topic {topic}: {error}", result.Topic, result.Error.Reason);
            }
            else
            {
                logger.LogInformation("Topic {topic} already exists.", result.Topic);
            }
        }
    }

}

using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

logger.LogInformation("Subscribing to topics: {topics}", string.Join(",", topics));
consumer.Subscribe(topics);

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    logger.LogInformation("Exiting - Ctrl+C pressed");
    consumer.Close();
};

logger.LogInformation("Consumer started (bootstrapServers={bs}, groupId={g})", bootstrapServers, groupId);

try
{
    while (true)
    {
        try
        {
            var cr = consumer.Consume();
            if (cr != null)
            {
                logger.LogInformation("Received message. Topic: {topic} Partition: {partition} Offset: {offset} Key: {key} Value: {value}",
                    cr.Topic, cr.Partition.Value, cr.Offset.Value, cr.Message.Key, cr.Message.Value);

                // Here you would deserialize the payload and handle the event
                // For now we just log
            }
        }
        catch (ConsumeException e)
        {
            logger.LogError(e, "Consume error");
        }
    }
}
catch (OperationCanceledException)
{
    // Ctrl+C pressed
}
finally
{
    consumer.Close();
    logger.LogInformation("Consumer closed");
}
