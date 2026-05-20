using SQLite;
using CampusCarPool.Models;

namespace CampusCarPool.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "campus_carpool.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Trip>().Wait();
        }

        public Task<int> SaveTripAsync(Trip trip) => _database.InsertAsync(trip);
        public Task<List<Trip>> GetAllTripsAsync() => _database.Table<Trip>().ToListAsync();
        public Task<List<Trip>> GetMyTripsAsync() => _database.Table<Trip>().ToListAsync(); 
    }
}