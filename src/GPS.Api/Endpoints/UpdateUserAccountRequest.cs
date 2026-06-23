namespace GPS.Api.Endpoints;

public sealed record UpdateUserAccountRequest(
    string FullName,
    string? Email);
