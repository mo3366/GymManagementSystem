namespace GymManagementSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;

        public decimal Price { get; set; }

        public string Description { get; set; } = default!;

        public int DurationDays { get; set; }

        public bool IsActive { get; set; } //spft delete

        #region Navigation Properties
         
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion

    }
}
