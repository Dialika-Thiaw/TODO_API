using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TodoApi.Models;
using TodoApi.Settings;

namespace TodoApi.Services;

public class TodoService
{
    private readonly IMongoCollection<Todo> _todosCollection;

    public TodoService(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var db = client.GetDatabase(settings.Value.DatabaseName);
        _todosCollection = db.GetCollection<Todo>(
            settings.Value.TodosCollectionName);
    }

    public async Task<List<Todo>> GetAsync() =>
        await _todosCollection.Find(_ => true).ToListAsync();

    public async Task<Todo?> GetAsync(string id) =>
        await _todosCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Todo todo) =>
        await _todosCollection.InsertOneAsync(todo);

    public async Task UpdateAsync(string id, Todo todo) =>
        await _todosCollection.ReplaceOneAsync(x => x.Id == id, todo);

    public async Task RemoveAsync(string id) =>
        await _todosCollection.DeleteOneAsync(x => x.Id == id);
}