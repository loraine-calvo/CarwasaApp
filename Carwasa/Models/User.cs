using SQLite;

namespace Carwasa.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Column("full_name"), NotNull]
        public string FullName { get; set; } = string.Empty;

        [Column("username"), NotNull, Unique]
        public string Username { get; set; } = string.Empty;

        [Column("email"), NotNull, Unique]
        public string Email { get; set; } = string.Empty;

        [Column("password"), NotNull]
        public string Password { get; set; } = string.Empty;

        [Column("created_at")]
        public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
    }
}