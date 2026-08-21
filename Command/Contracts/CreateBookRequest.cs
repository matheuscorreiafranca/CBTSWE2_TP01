using System.ComponentModel.DataAnnotations;

namespace Command.Contracts;

public sealed record CreateBookRequest([property: Required, StringLength(160, MinimumLength = 2)] string Name, [property: Range(0, 1_000_000)] double Price, [property: Range(0, 1_000_000)] int Qty, [property: Required, MinLength(1)] List<CreateAuthorRequest> Authors);
public sealed record CreateAuthorRequest([property: Required, StringLength(120, MinimumLength = 2)] string Name, [property: Required, EmailAddress] string Email, [property: RegularExpression("^[FMONfmon]$")] string Gender);
