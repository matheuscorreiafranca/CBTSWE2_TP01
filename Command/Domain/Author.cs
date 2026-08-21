using System.ComponentModel.DataAnnotations;

namespace Command.Domain;

public sealed class Author
{
    private Author() { }
    public Author(string name, string email, char gender)
    {
        Name = Require(name, nameof(name));
        Email = new EmailAddressAttribute().IsValid(email) ? email.Trim() : throw new ArgumentException("Informe um e-mail válido.", nameof(email));
        Gender = char.ToUpperInvariant(gender);
    }
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public char Gender { get; private set; }
    public override string ToString() => $"Author[name={Name},email={Email},gender={Gender}]";
    private static string Require(string value, string paramName) => string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("O valor é obrigatório.", paramName) : value.Trim();
}
