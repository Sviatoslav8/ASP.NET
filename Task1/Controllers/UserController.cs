using Microsoft.AspNetCore.Mvc;

namespace Task1.Controllers;


[ApiController]
[Route("api/v1/customers")]
public class UserController : ControllerBase
{
    private static readonly List<Customer> _customers = new()
    {
        new Customer()
        {
            Id = 1,
            Name = "John Doe",
            BirthYear = 1990
        },
        new Customer()
        {
            Id = 2,
            Name = "John",
            BirthYear = 1995
        },
        new Customer()
        {
            Id = 3,
            Name = "Doe",
            BirthYear = 1988
        },
        new Customer()
        {
            Id = 4,
            Name = "Sviatik",
            BirthYear = 2007
        },
        new Customer()
        {
            Id = 5,
            Name = "Oleg",
            BirthYear = 1999
        },
        new Customer()
        {
            Id = 6,
            Name = "Anna",
            BirthYear = 2001
        },
        new Customer()
        {
            Id = 7,
            Name = "Maksym",
            BirthYear = 1998
        },
        new Customer()
        {
            Id = 8,
            Name = "Iryna",
            BirthYear = 2003
        },
        new Customer()
        {
            Id = 9,
            Name = "Andrii",
            BirthYear = 1996
        }
    };

    [HttpGet("{id}")]
    public IActionResult GetCustomer([FromRoute] int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        return Ok(customer);
    }

    [HttpGet]
    public IActionResult GetCustomersQuery([FromQuery] string? search)
    {
        if (search == "names")
        {
            var sortNamesCustomers = _customers.OrderBy(c => c.Name);
            return Ok(sortNamesCustomers);
        }

        if (search == "birthYear")
        {
            var customer = _customers.Where(c => c.BirthYear > 2000);
            return Ok(customer);
        }
        return Ok(_customers);
        
    }

    [HttpPost]
    public IActionResult PostCustomer([FromBody] Customer customer)
    {
        _customers.Add(customer);
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    

    [HttpDelete("{id}")]
    public IActionResult DeleteCustomer([FromRoute] int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer != null)
        {
            _customers.Remove(customer);
            return Ok();
        }

        return null;
    }

    [HttpPut("{id}")]
    public IActionResult PutCustomer([FromRoute] int id, [FromBody] Customer customer)
    {
        var existingCustomer = _customers.FirstOrDefault(c => c.Id == id);
        if (existingCustomer == null)
            return null;
        existingCustomer.Name = customer.Name;
        existingCustomer.BirthYear = customer.BirthYear;
        return Ok(existingCustomer);
    }
    
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int BirthYear { get; set; }
}