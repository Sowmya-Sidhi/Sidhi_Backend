using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SidhiApi.Models
{
    public class Category : AuditableEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonIgnoreIfDefault]
        public string? Id { get; set; }


        //BsonElement attribute maps the property to the corresponding field in the MongoDB document.
        [BsonElement("Name")]
        public string Name { get; set; } = string.Empty;
    }
}
