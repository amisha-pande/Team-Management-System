// Name Amisha Pande 
// Student ID: 0772083
using System;
using TeamManagementSystem.Models;

namespace TeamManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a new instance of the team management system
            TeamManagement system = new TeamManagement();

            // Create and insert sample data (10 team members and 10 tasks)
            system.CreateSampleData();

            // Assign tasks to team members based on minimum skill requirements
            system.AssignTasks();

            // Print all team members
            Console.WriteLine("Team Members: ");
            system.PrintTeamMembers();

            // Print all tasks along with the assigned member ID
            Console.WriteLine("\nTasks: ");
            system.PrintTasks();

            // Sort team members by skill level using bubble sort and display the result
            Console.WriteLine("\nSorting Team Members by Skill Level (Bubble Sort): ");
            system.BubbleSortBySkillLevel();
            system.PrintTeamMembers();

            // Sort team members alphabetically by name using insertion sort and display the result
            Console.WriteLine("\nSorting Team Members by Name (Insertion Sort): ");
            system.InsertionSortByName();
            system.PrintTeamMembers();


            // Perform a linear search for a team member by name
            Console.Write("\nEnter a team member name to search: ");
            string nameToSearch = Console.ReadLine();

            TeamMember foundByName = system.SearchByName(nameToSearch);

            if (foundByName != null)
            {
                Console.WriteLine($"Found: ID: {foundByName.ID}, Name: {foundByName.Name}, Skill: {foundByName.SkillLevel}");
            }
            else
            {
                Console.WriteLine("Team member not found.");
            }

            // Perform binary search for a team member by ID
           Console.Write("\nEnter a team member ID to search: ");
            if (int.TryParse(Console.ReadLine(), out int idToSearch))
            {
                TeamMember foundByID = system.BinarySearchByID(idToSearch);
                if (foundByID != null)
                {
                    Console.WriteLine($"Found: ID: {foundByID.ID}, Name: {foundByID.Name}, Skill: {foundByID.SkillLevel}");
                }
                else
                {
                    Console.WriteLine("Team member not found.");
                }
            }
            else
            {
                 Console.WriteLine("Invalid input. Please enter a numeric ID.");
            }

        }
    }
}
