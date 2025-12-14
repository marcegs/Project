KafkaConsumer
=============

This is a minimal .NET console app that consumes three Kafka topics:
- `product.created`
- `product.deleted`
- `product.updated`

Configuration (via environment variables):
- `KAFKA_BOOTSTRAP_SERVERS` or `KAFKA__BOOTSTRAP_SERVERS` (default: `localhost:9092`)
- `KAFKA_GROUP_ID` or `KAFKA__GROUP_ID` (default: `product-consumer-group`)

Run locally (after restoring packages):

```bash
cd KafkaConsumer
dotnet run --project KafkaConsumer.csproj
```

Or set env vars and run:

```bash
KAFKA_BOOTSTRAP_SERVERS=broker:9092 KAFKA_GROUP_ID=my-group dotnet run --project KafkaConsumer.csproj
```

Docker / Compose: if you want this service in `docker-compose.yml`, add a service that builds `KafkaConsumer/Dockerfile` and points `KAFKA_BOOTSTRAP_SERVERS` to your broker.
