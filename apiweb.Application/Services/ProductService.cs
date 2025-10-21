using apiweb.Domain.Models;

namespace apiweb.Application.Services;

public class ProductService
{
    //lo instancio
    private readonly List<Product> _products = new();
    private int _nextId = 1;
    
    //endpoints (Create, List)
    public IEnumerable<Product> GetAll()
    {
        return _products;
    }

    public Product? Add(Product product)
    {
        if (_products.Any(p => p.Id == product.Id)) return null;
        product.Id = _nextId++;
        _products.Add(product);
        return product;
    }

    public Product? Update(int Id, Product productUpt)
    {
        var producto = _products.FirstOrDefault(p => p.Id == Id);
        if (producto == null) return null;
        producto.Name = productUpt.Name;
        producto.Price = productUpt.Price;
        
        return producto;
    }

    public bool? Delete(int Id)
    {
        var product = _products.FirstOrDefault(p => p.Id == Id);
        if (product == null) return false;
        _products.Remove(product);
        return true;
    }
}