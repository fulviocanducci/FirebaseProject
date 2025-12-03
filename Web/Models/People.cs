using Refit;
using System.Text.Json.Serialization;

namespace Web.Models
{
    public class People
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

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
