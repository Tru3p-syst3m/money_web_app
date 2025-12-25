using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Transactions;

namespace MoneyApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Username { get; set; }

        public string Role { get; set; } = "User";

        [Column(TypeName = "decimal(18,2)")]
        public decimal AccountBalance { get; set; } = 0;

        [JsonIgnore]
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
