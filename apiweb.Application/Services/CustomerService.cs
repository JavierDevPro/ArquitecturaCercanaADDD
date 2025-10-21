using apiweb.Domain.Models;

namespace apiweb.Application.Services;

public class CustomerService
{
    private readonly List<Customer> _customers = new();
    private int _nextId = 1;
    
    //Endpoints (Create, Delete, GetAll, Update)
    public IEnumerable<Customer> GetAll()
    {
        return _customers;
    }

    public Customer? Create(Customer customer)
    {
        //if (_customers.Any(p => p.Id == customer.Id)) return null;
        customer.Id = ++_nextId;
        _customers.Add(customer);
        return customer;
    }

    public bool? Delete(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) return false;
        _customers.Remove(customer);
        return true;
    }

    public Customer? Update(int id, Customer customerUpt)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) return null;
        customer.Name = customerUpt.Name;
        customer.Email = customerUpt.Email;
        customer.Phone = customerUpt.Phone;
        customer.Document = customerUpt.Document;
        
        return customer;
    }
}