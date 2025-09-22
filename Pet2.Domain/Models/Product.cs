using Pet2.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Size { get; private set; }
        public int Price { get; private set; }
        public int CompanyId { get; private set; }
        private Product() { }
        private Product(string name, int size, int price, int companyId)
        {
            Name = name;
            Size = size;
            Price = price;
            CompanyId = companyId;
        }
        public static Result<Product> Create(string name, int size, int price, Company company)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<Product>.Failure("Name is null or empty!");
            if (size > 16 || size < 4 || size % 2 != 0)
                return Result<Product>.Failure("Size should be between 4 and 16 inches. And also even size!");
            if (price < 50)
                return Result<Product>.Failure("Price is less than 50!");
            if (company == null)
                return Result<Product>.Failure("Company is null!");
            return Result<Product>.Success(new Product(name, size, price, company.Id));
        }
        public Result Update(string? name, int? size, int? price)
        {
            if (name is null && size is null && price is null)
                return Result.Failure("All parameters is null. Nothing to update!");
            if(name != null)
            {
                if (string.IsNullOrWhiteSpace(name))
                    return Result<Product>.Failure("Name is null or empty!");
                Name = name;
            }
            if(size != null)
            {
                if (size > 16 || size < 4 || size % 2 != 0)
                    return Result<Product>.Failure("Size should be between 4 and 16 inches. And also even size!");
                Size = (int)size;
            }
            if(price != null)
            {
                if (price < 50)
                    return Result<Product>.Failure("Price is less than 50!");
                Price = (int)price;
            }
            return Result.Success();
        }

    }
}
