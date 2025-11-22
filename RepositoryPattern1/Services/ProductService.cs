using Microsoft.EntityFrameworkCore;
using RepositoryPattern1.Models;
using RepositoryPattern1.Repositories;
using System.Linq.Expressions;

namespace RepositoryPattern1.Services
{
    public class ProductService
    {
        private readonly IRepository<Product> _repo;
        public ProductService(IRepository<Product> repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Product>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Product> AddAsync(Product obj) => _repo.AddAsync(obj);

        public Task<Product> UpdateAsync(Product obj) => _repo.UpdateAsync(obj);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
        public Task<Product>? GetAsync(int id) => _repo?.GetAsync(id);
        public async Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, bool>> predicate)
        {
            return await _repo.FindAsync(predicate);
        }

        public async Task<bool> ProductNameExistAsync(string name)
        {
            return await _repo.GetAll().AnyAsync(u =>
                                u.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> ProductNameExistForEditAsync(string name, int id)
        {
            return await _repo.GetAll().AnyAsync(u =>
                            u.Name.ToLower() == name.ToLower() && u.Id != id);
        }


    }
}
