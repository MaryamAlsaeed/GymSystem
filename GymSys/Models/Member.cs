namespace GymSys.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public ICollection<MemberShip> MmberSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}
