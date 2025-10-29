using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mas.Common.Database.Model
{
    public abstract class Entity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
    }

    public abstract class AggregateRoot : Entity
    {
    }
}
