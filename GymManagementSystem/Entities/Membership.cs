namespace GymManagementSystem.Entities
{
    public class Membership:BaseEntity
    {
        //هخلي ليه اي دي منفصل بدل ماخد البلان والعضو ككومبوزيت كي عشان ابقي اقدر اعمله ابديت علي العضو او البلان لوحده وممكن يكون المشترك عندة اكتر من خطة واحدة
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        #region Navigation Properties
        public int PlanId { get; set; } //foreign key property
        public Plan Plan { get; set; } = default!; //one plan can have many memberships

        //------------------
        public int MemberId { get; set; } //foreign key property
        public Member Member { get; set; } = default!; //one member can have many memberships
        #endregion
    }
}
