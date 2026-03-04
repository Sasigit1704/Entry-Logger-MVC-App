using MongoDB.Driver;
using EntryLoggerApp.Models;
using Microsoft.Extensions.Configuration;

namespace EntryLoggerApp.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<EntryLog> _collection;

        public MongoDbService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDbSettings:ConnectionString"];
            var databaseName = configuration["MongoDbSettings:DatabaseName"];
            var collectionName = configuration["MongoDbSettings:CollectionName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _collection = database.GetCollection<EntryLog>(collectionName);
        }

        public async Task AddEntryAsync(EntryLog entry)
        {
            await _collection.InsertOneAsync(entry);
        }

        public async Task<EntryLog?> GetLatestEntryAsync()
        {
            return await _collection
                .Find(_ => true)
                .SortByDescending(e => e.Id)
                .FirstOrDefaultAsync();
        }
    }
}