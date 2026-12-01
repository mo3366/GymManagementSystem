namespace GymManagementSystem.Entities
{
    public abstract class BaseEntity  //common property for all entities not independent entity
    {
        public int Id { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
