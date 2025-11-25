using net.datacowboy.cb.Common.DataAccess;
using net.datacowboy.cb.Common.Models;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;


namespace net.datacowboy.cb.ConsoleApp;

public class Program
{
    static async Task Main(string[] args)
    {
        DataAccessLayer dal = new();
        
        // uncomment next line to seed bucket - uses bucket `contact`
        
        //await dal.SeedContacts();

        var contactDocs = await dal.GetContacts();

        Console.WriteLine("Editing last contact:");
        var contact = contactDocs.Last();
        contact.Document.Email = "edited@example.com";
        await dal.UpdateContact(contact);

        contactDocs = await dal.GetContacts();

        foreach (var item in contactDocs)
        {
            Console.WriteLine($"Id: {item.Id}");
            Console.WriteLine($"Cas: {item.Cas}");
            Console.WriteLine($"Expiry: {item.Expiry}");
            Console.WriteLine($"{item.Document.FirstName} {item.Document.LastName}");
            Console.WriteLine(item.Document.Email);
            Console.WriteLine(item.Document.PhoneNumber);
            Console.WriteLine();
            Console.WriteLine();
        }


        
        Console.WriteLine("Press any key to continue...");
        Console.ReadLine();
        return;
        
    }
}
