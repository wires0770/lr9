using lr4._4.Models;
using lr4._4.Repositories;

namespace lr4._4.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _repo;

        public StudentService(IRepository<Student> repo)
        {
            _repo = repo;
        }

        public Task<List<Student>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Student> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public Task CreateAsync(Student student) => _repo.CreateAsync(student);

        public async Task UpdateAsync(string id, Student student)
        {
            var exists = await _repo.GetByIdAsync(id);
            if (exists == null) return;

            student.Id = id;
            await _repo.UpdateAsync(id, student);
        }

        public async Task DeleteAsync(string id)
        {
            var exists = await _repo.GetByIdAsync(id);
            if (exists != null)
                await _repo.DeleteAsync(id);
        }
    }
}