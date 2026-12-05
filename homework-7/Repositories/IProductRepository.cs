using homework_7.Models;

namespace homework_7.Repositories;

public interface IProductRepository
{
    List<Product> FindAll();
    
    Product? FindById(int id);

    bool ExistsById(int id);

    Product Save(Product product);
}