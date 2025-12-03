using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.Text.Json.Serialization;
namespace Web.Models
{
    [Table("people")]
    public class People: BaseModel
    {
        [PrimaryKey("id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        [Column("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("email")]
        [Column("email")]
        public string Email { get; set; } = null!;

        [JsonPropertyName("created_at")]
        [Column("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }
        public void SetCreatedAt()
        {
            CreatedAt = DateTime.UtcNow;
        }   

        public static People Create(string name, string email)
        {
            return new People
            {
                Name = name,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public class PeopleCreate
    {

        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("email")]
        public string Email { get; set; } = null!;

        [JsonPropertyName("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        public static People Create(string name, string email)
        {
            return new People
            {
                Name = name,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
