namespace Finanzas.Infrastructure.Persistence;

public sealed class MongoSettings
{
    public const string Seccion = "Mongo";
    public string ConnectionString { get; init; } = "mongodb://localhost:27017";
    public string Database { get; init; } = "finanzas";
}
