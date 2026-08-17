namespace FinancialManager.Application.Models;

public sealed record GoogleIdentity(string Subject, string Email, string? Name, string? PictureUrl);
