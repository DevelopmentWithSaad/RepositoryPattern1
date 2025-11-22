using Microsoft.EntityFrameworkCore;
using RepositoryPattern1.Models;
using RepositoryPattern1.Repositories;
using System.Linq.Expressions;

namespace RepositoryPattern1.Services
{
    public class CategoryService
    {
        private readonly IRepository<Category> _repo;
        public CategoryService(IRepository<Category> repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Category>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Category> AddAsync(Category obj) => _repo.AddAsync(obj);

        public Task<Category> UpdateAsync(Category obj) => _repo.UpdateAsync(obj);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
        public Task<Category>? GetAsync(int id) => _repo.GetAsync(id);
        public async Task<IEnumerable<Category>> FindAsync(Expression<Func<Category,bool>> predicate)
        {
            return await _repo.FindAsync(predicate);
        }

        public async Task<bool> CategoryNameExistAsync(string name)
        {
            return await _repo.GetAll().AnyAsync(u =>
                                u.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> CategoryNameExistForEditAsync(string name, int id)
        {
            return await _repo.GetAll().AnyAsync(u =>
                            u.Name.ToLower() == name.ToLower() && u.Id != id);
        }


    }
}
