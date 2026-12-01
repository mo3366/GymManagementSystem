namespace GymManagementSystem.Entities
{
    public class Member: GymUser
    {
        public string? Photo { get; set; }

        #region Navigation Properties
        public ICollection<Membership> MemberSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
