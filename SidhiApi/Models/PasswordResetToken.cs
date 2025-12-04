using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SidhiApi.Models
{
    public class PasswordResetToken
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        // Id of the user this token belongs to
        public string UserId { get; set; } = string.Empty;

        // Hashed token (base64)
        public string TokenHash { get; set; } = string.Empty;

        // Salt used to hash the token
        public string Salt { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public bool Used { get; set; } = false;

        // Number of verify attempts
        public int Attempts { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
