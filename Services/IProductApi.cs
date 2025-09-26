using Tienda.Models;

namespace Tienda.Services
{
    public interface IProductApi
    {
        Task<IEnumerable<Product>> ListAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(int id,Product product);
        Task<bool> DeleteAsync(int id);
    }
}
