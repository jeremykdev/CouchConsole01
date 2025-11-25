namespace net.datacowboy.cb.Common.Models;

public class Contact
{
    public string DocType => "Contact";

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public DateTime Created { get; set; } = DateTime.UtcNow;
}
