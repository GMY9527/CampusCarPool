using SQLite;

namespace CampusCarPool.Models
{
    [Table("Trips")]
    public class Trip
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Route { get; set; }               
        public DateTime DepartureTime { get; set; }    
        public decimal PricePerPerson { get; set; }    
        public int AvailableSeats { get; set; }        
        public string Status { get; set; }             
        public string PublishUserId { get; set; }      
    }
}