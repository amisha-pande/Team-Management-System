// Name Amisha Pande 
// Student ID: 0772083
namespace TeamManagementSystem.Models
{
    public class TeamMember
    {
        public int ID;
        public string Name;
        public int SkillLevel;
        public TeamMember Next;

        public TeamMember(int id, string name, int skill)
        {
            ID = id;
            Name = name;
            SkillLevel = skill;
            Next = null;
        }
    }
}
