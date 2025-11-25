namespace net.datacowboy.cb.Common.DataAccess;

public class CouchbaseDocument<T> 
{
    public string Id { get; set; }

    public ulong Cas {  get; set; } = 0;

    public TimeSpan? Expiry { get; set; } = null;

    public T Document { get; set; }

    

    public CouchbaseDocument(T document, string? id = null)
    {
        if (!String.IsNullOrWhiteSpace(id))
            this.Id = id;
        else
            this.Id = this.CreateId();

        this.Document = document;        
    }

    public CouchbaseDocument(T document, string id, ulong cas, TimeSpan? expirty)
    {
        this.Id = id;
        this.Document = document;
        this.Cas = cas;
        this.Expiry = expirty;
    }


    protected virtual string CreateId() => Guid.NewGuid().ToString("N").ToUpper();
}
