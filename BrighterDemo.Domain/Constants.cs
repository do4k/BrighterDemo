namespace BrighterDemo.Domain;

public static class Constants
{
    public static class Kafka
    {
        public const string BootstrapServers = "localhost:9092";
        public const string OrderCreatedV1EventTopicName = "danoak.brighterdemo.ordercreated.v1";

        public static class Consumer
        {
            public const string GroupId = "OrderCreatedV1EventGroup";
        }
    }
}