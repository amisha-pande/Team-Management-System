// Name Amisha Pande 
// Student ID: 0772083
namespace TeamManagementSystem.Models
{
    public class Task
    {
        public int ID;
        public string Name;
        public int Min_Skill_Level_Required;
        public int Task_Assigned_To_ID;
        public Task Next;

        public Task(int id, string name, int minSkill)
        {
            ID = id;
            Name = name;
            Min_Skill_Level_Required = minSkill;
            Task_Assigned_To_ID = -1;
            Next = null;
        }
    }
}
