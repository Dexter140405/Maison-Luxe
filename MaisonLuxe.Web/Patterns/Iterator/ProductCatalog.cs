using MaisonLuxe.Web.Models;

namespace MaisonLuxe.Web.Patterns.Iterator;

public interface IProductIterator
{
    bool HasNext();
    Product? Next();
}

public class ProductCatalog : IEnumerable<Product>
{
    private readonly List<Product> _items;

    public ProductCatalog(IEnumerable<Product> source)
    {
        _items = source.ToList();
    }

    public IProductIterator GetIterator() => new ProductCatalogIterator(_items);

    public IEnumerator<Product> GetEnumerator() => _items.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

internal sealed class ProductCatalogIterator : IProductIterator
{
    private readonly IList<Product> _items;
    private int _index;

    public ProductCatalogIterator(IList<Product> items)
    {
        _items = items;
    }

    public bool HasNext() => _index < _items.Count;

    public Product? Next() => !HasNext() ? null : _items[_index++];
}
