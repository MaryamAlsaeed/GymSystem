using GymSys.Enums;

namespace GymSys.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }

        #region RelationShips
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
