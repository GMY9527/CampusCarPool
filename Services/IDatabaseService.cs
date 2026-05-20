using CampusCarPool.Models;

namespace CampusCarPool.Services
{
    public interface IDatabaseService
    {
        Task<int> SaveTripAsync(Trip trip);
        Task<List<Trip>> GetAllTripsAsync();
        Task<List<Trip>> GetMyTripsAsync();   
    }
}