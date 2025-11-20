namespace SVP_APIs.Entities;

using System.Text.Json.Serialization;

public class ApplicationUser
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Username { get; set; }

    [JsonIgnore]
    public string? Password { get; set; }
}