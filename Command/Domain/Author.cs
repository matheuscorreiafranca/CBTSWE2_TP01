namespace Command.Domain;

public sealed class Author
{
    public Author(string name, string email, char gender)
    {
        Name = Require(name, nameof(name));
        Email = Require(email, nameof(email));
        Gender = gender;
    }

    public string Name { get; }
    public string Email { get; }
    public char Gender { get; }

    public override string ToString() => $"Author[name={Name},email={Email},gender={Gender}]";

    private static string Require(string value, string paramName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("O valor e obrigatorio.", paramName)
            : value.Trim();
}
