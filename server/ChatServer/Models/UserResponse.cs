using System.Text.Json.Serialization;

namespace ChatServer.Models;

// What the server sends back to describe a user.
// It's a separate type from User so the password hash can never be included by accident.
public record UserResponse(
    [property: JsonPropertyName("id")] int ID,
    string Username,
    string DisplayName)
{
    public static UserResponse From(User user) => new(user.ID, user.Username, user.DisplayName);
}