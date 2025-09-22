using Pet2.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Company
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        private Company() { }
        private Company(string title)
        {
            Title = title;
        }
        public static Result<Company> Create(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return Result<Company>.Failure("Title is null or empty!");
            return Result<Company>.Success(new Company(title));
        }

    }
}
