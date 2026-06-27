using Microsoft.AspNetCore.Mvc;
using File2.Models;

namespace File2.Controllers;

[ApiController]
[Route("hello/[controller]")]
public class ProductController : ControllerBase
{
    private static List<Product> list = new()
    {
        new Product
        {
            Name = "Chair",
            Qt = 10
        },

        new Product
        {
            Name = "Table",
            Qt = 2
        }
    };

    // CREATE
    [HttpPost]
    public List<Product> AddData([FromBody] Product product)
    {
        list.Add(product);
        return list;
    }

    // READ ALL
    [HttpGet]
    public List<Product> GetProducts()
    {
        return list;
    }

    // READ BY NAME
    [HttpGet("{name}")]
    public Product? GetDataByName(string name)
    {
        return list.FirstOrDefault(p => p.Name == name);
    }

    // UPDATE
    [HttpPut("{name}")]
    public List<Product> UpdateProduct(
        string name,
        [FromBody] Product product)
    {
        Product? p =
            list.FirstOrDefault(x => x.Name == name);

        if (p == null)
        {
            return list;
        }

        p.Name = product.Name;
        p.Qt = product.Qt;

        return list;
    }

    // DELETE
    [HttpDelete("{name}")]
    public List<Product> DeleteProduct(string name)
    {
        Product? p =
            list.FirstOrDefault(x => x.Name == name);

        if (p == null)
        {
            return list;
        }

        list.Remove(p);

        return list;
    }
}