namespace GymManagementSystem.Entities
{
    public class Session : BaseEntity 
    {
        public int Capacity { get; set; }

        public string Description { get; set; } = default!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        #region Navigation Properties
       // public ICollection<Member> Members { get; set; } = new HashSet<Member>();
       public int TrainerId { get; set; } //foreign key property
        public Trainer Trainer { get; set; } = default!;

        #endregion
    }
}
