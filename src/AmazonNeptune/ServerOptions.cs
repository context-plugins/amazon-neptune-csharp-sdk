using AmazonNeptune.Servers;

namespace AmazonNeptune;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public DefaultAmazonNeptuneOpenCypherApiOptions DefaultAmazonNeptuneOpenCypherApi { get; set; } = new();
}
