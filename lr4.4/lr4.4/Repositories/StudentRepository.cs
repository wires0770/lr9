using lr4._4.Data;
using lr4._4.Models;
using MongoDB.Driver;

namespace lr4._4.Repositories
{
    public class StudentRepository : IRepository<Student>
    {
        private readonly IMongoCollection<Student> _collection;

        public StudentRepository(IConfiguration config)
        {
            var client = new MongoClient(config["Mongo:ConnectionString"]);
            var db = client.GetDatabase(config["Mongo:Database"]);
            _collection = db.GetCollection<Student>(config["Mongo:Collection"]);
        }

        public async Task<List<Student>> GetAllAsync() =>
            await _collection.Find(_ => true).ToListAsync();

        public async Task<Student> GetByIdAsync(string id) =>
            await _collection.Find(s => s.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Student entity) =>
            await _collection.InsertOneAsync(entity);

        public async Task UpdateAsync(string id, Student entity) =>
            await _collection.ReplaceOneAsync(s => s.Id == id, entity);

        public async Task DeleteAsync(string id) =>
            await _collection.DeleteOneAsync(s => s.Id == id);
    }
}