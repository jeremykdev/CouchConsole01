using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using net.datacowboy.cb.Common.Models;


namespace net.datacowboy.cb.Common.DataAccess;

public class DataAccessLayer
{

    protected async Task<ICluster> GetClusterAsync()
    {
        // replace 3rd parameter with couchbase password
        return await Cluster.ConnectAsync(@"couchbase://127.0.0.1", "Administrator", "XXXXX");
    }

    protected async Task<IBucket> GetBucketAsync()
    {
        var cluster = await this.GetClusterAsync();
        var bucket = await cluster.BucketAsync("contact");
        return bucket;
    }

    protected async Task<ICouchbaseCollection> GetDefaultCollection()
    {
        var bucket = await this.GetBucketAsync();
        var collection = await bucket.DefaultCollectionAsync();
        return collection;
    }



    
    public async Task<List<CouchbaseDocument<Contact>>> GetContacts()
    {
        List<CouchbaseDocument<Contact>> contactResultList = []; 

        var collection = await this.GetDefaultCollection();

        QueryOptions queryOptions = new();
        queryOptions.Readonly(true);       


        var scope = (await this.GetBucketAsync()).DefaultScope();
        var idResults = await scope.QueryAsync<string>("SELECT RAW meta().id FROM `_default`;", queryOptions);
       

        GetOptions getOptions = new();
        getOptions.Expiry();
        getOptions.AsReadOnly();
                

        await foreach(var id in idResults)
        {
            var getResult = await collection.GetAsync(id, getOptions);

            Contact ct = getResult.ContentAs<Contact>()!;
            CouchbaseDocument<Contact> cb = new(ct, id, getResult.Cas, getResult.Expiry);
            contactResultList.Add(cb);
        }

        return contactResultList;
    }
   



    public async Task SeedContacts()
    {
        List<CouchbaseDocument<Contact>> cbList = [];

        Contact c1 = new()
        {
            FirstName = "Jon",
            LastName = "Smith",
            Email = "smithj@example.com",
            PhoneNumber = "5055551234"
        };

        CouchbaseDocument<Contact> cb1 = new(c1);
        cbList.Add(cb1);


        Contact c2 = new()
        {
            FirstName = "Rose",
            LastName = "Tyler",
            Email = "rtyler@example.com",
            PhoneNumber = "5055558974"
        };

        CouchbaseDocument<Contact> cb2 = new(c2);
        cbList.Add(cb2);


        Contact c3 = new()
        {
            FirstName = "Martha",
            LastName = "Jones",
            Email = "mjones@example.com",
            PhoneNumber = "5058675309"
        };

        CouchbaseDocument<Contact> cb3 = new(c3);
        cbList.Add(cb3);

        TimeSpan expiry = TimeSpan.FromDays(90);

        foreach (var item in cbList)
        {
            item.Expiry = expiry;
            await this.Insert(item);
        }
    }


    public async Task<IMutationResult> Insert<T>(CouchbaseDocument<T> cbDoc) 
    {
        var collection = await this.GetDefaultCollection();

        InsertOptions options = new();

        if (cbDoc.Expiry is not null)
            options.Expiry(cbDoc.Expiry.GetValueOrDefault());

        var result = await collection.InsertAsync(cbDoc.Id, cbDoc.Document, options);
              
        return result;
    }



    public async Task<IMutationResult> UpdateContact(CouchbaseDocument<Contact> cbDoc)
    {
        var collection = await this.GetDefaultCollection();

        ReplaceOptions options = new();
        options.Cas(cbDoc.Cas);

        if (cbDoc.Expiry is not null)
            options.Expiry(cbDoc.Expiry.GetValueOrDefault());

        // will throw exception if Cas not current 
        var result = await collection.ReplaceAsync(cbDoc.Id, cbDoc.Document, options);

        return result;
    }
}
