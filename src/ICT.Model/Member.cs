using System.Text.Json.Serialization;

namespace ICT.Model;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsAdmin { get; set; }

    [JsonIgnore]
    public byte[] PasswordHash { get; set; } = new byte[0];

    [JsonIgnore]
    public byte[] PasswordSalt { get; set; } = new byte[0];
}
