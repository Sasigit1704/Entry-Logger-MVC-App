using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EntryLoggerApp.Models
{
    public class EntryLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string? Date { get; set; }

        public string? Time { get; set; }

        public string? IpAddress { get; set; }
    }
}