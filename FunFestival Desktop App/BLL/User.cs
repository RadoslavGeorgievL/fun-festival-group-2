using Classes;

public class User
{
    public Guid Userid { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public Address Address { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string password { get; set; }
    public string Role { get; set; }

    public string PasswordHash { get; set; }

    public string PasswordSalt { get; set; }

    public User()
    {
        Address = new Address();
    }

    public void SetUserId(Guid userId)
    {
        Userid = userId;
    }

    public void SetPassword(string password, (string hashedPassword, string salt) hashSalt)
    {
        PasswordHash = hashSalt.hashedPassword;
        PasswordSalt = hashSalt.salt;
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName} - {Role}";
    }
}