using Pet2.Domain.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class User
    {
        public int Id { get; private set; }
        public string Email { get; private set; }
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        private User() { }
        private User(string email, string username, string passwordHash)
        {
            Email = email;
            Username = username;
            PasswordHash = passwordHash;
        }
        public static Result<User> Create(string email, string username, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result<User>.Failure("Email is null or empty!");
            if (!new EmailAddressAttribute().IsValid(email))
                return Result<User>.Failure("Email invalid format!");
            if (string.IsNullOrWhiteSpace(username))
                return Result<User>.Failure("Username is null or empty!");
            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result<User>.Failure("PasswordHash is null or empty!");
            return Result<User>.Success(new User(email, username, passwordHash));
        }
        public Result UpdateUsername(string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
                return Result.Failure("New username is null or empty!");
            Username = newUsername;
            return Result.Success();
        }
    }
}
