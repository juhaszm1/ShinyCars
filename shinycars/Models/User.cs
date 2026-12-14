using System;
using System.Text.Json.Serialization;

namespace shinycars.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    // A jelszó hash és a só soha nem kerül bele a JSON válaszba.
    [JsonIgnore]
    public string Password { get; set; } = null!;

    [JsonIgnore]
    public string Salt { get; set; } = null!;

    public string Role { get; set; } = "user";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? LastLogin { get; set; }
}
