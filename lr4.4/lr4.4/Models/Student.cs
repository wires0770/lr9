using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace lr4._4.Models
{
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; }
        public string Faculty { get; set; }
        public int Year { get; set; }
    }
}
