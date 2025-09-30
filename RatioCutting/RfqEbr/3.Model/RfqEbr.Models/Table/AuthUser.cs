using System.ComponentModel.DataAnnotations;
using System;

namespace RfqEbr.Models.Table
{
    public class AuthUser
    {
        [Key] // ✅ สำคัญ! บอก EF ว่านี่คือ Primary Key
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
