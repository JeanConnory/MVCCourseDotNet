using CoreBusiness;
using Microsoft.EntityFrameworkCore;
using UseCases.DataStorePluginInterfaces;

namespace Plugins.DataStore.SQL;

public class ProductSQLRepository : IProductRepository
{
    private readonly MarketContext _db;

    public ProductSQLRepository(MarketContext db)
    {
        _db = db;
    }

    public void AddProduct(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
    }

    public void DeleteProduct(int productId)
    {
        var product = _db.Products.Find(productId);
        if (product == null) return;

        _db.Products.Remove(product);
        _db.SaveChanges();
    }

    public Product? GetProductById(int productId, bool loadCategory = false)
    {
        if (loadCategory)
            return _db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == productId);
        else
            return _db.Products
                .FirstOrDefault(p => p.ProductId == productId);
    }

    public IEnumerable<Product> GetProducts(bool loadCategory = false)
    {
        if (loadCategory)
            return _db.Products
                .Include(p => p.Category)
                .OrderBy(p => p.CategoryId)
                .ToList();
        else
            return _db.Products
                .OrderBy(p => p.CategoryId)
                .ToList();
    }

    public IEnumerable<Product> GetProductsByCategoryId(int categoryId)
    {
        return _db.Products
            .Where(p => p.CategoryId == categoryId)
            .ToList();
    }

    public void UpdateProduct(int productId, Product product)
    {
        if (productId != product.ProductId) return;

        var prod = _db.Products.Find(productId);
        if (prod == null) return;

        prod.CategoryId = product.CategoryId;
        prod.Name = product.Name;
        prod.Price = product.Price;
        prod.Quantity = product.Quantity;

        _db.SaveChanges();
    }
}
