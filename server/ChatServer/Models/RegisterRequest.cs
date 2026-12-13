namespace ChatServer.Models;

// The JSON body the client sends to POST /api/register.
// ASP.NET Core matches JSON fields to these names ignoring case,
// so {"username": ...} fills Username, {"displayName": ...} fills DisplayName, etc.
public record RegisterRequestUser(string Username, string DisplayName, string Password);