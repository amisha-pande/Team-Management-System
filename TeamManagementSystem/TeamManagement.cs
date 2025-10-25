// Name Amisha Pande 
// Student ID: 0772083
using System;
using Task = TeamManagementSystem.Models.Task;
using System.Collections.Generic;
using TeamManagementSystem.Models;

namespace TeamManagementSystem
{
    public class TeamManagement
    {
        public TeamMember HeadMember; // Head pointer for the linked list of team members
        public Task HeadTask; // Head pointer for the linked list of tasks

        public TeamManagement()
        {
            // Initialize empty team member list and empty task list
            HeadMember = null;
            HeadTask = null;
        }

        // Inserts a new team member at the end of the linked list
        public void InsertTeamMember(int id, string name, int skill)
        {
            TeamMember newMember = new TeamMember(id, name, skill);
            if (HeadMember == null)
                HeadMember = newMember; // If the list is empty then make newMember the head
            else
            {
                TeamMember current = HeadMember;
                while (current.Next != null) current = current.Next;
                current.Next = newMember;
            }
        }

         // Inserts a new task at the end of the linked list
        public void InsertTask(int id, string name, int minSkill)
        {
            Task newTask = new Task(id, name, minSkill);
            if (HeadTask == null)
                HeadTask = newTask;
            else
            {
               Task current = HeadTask;
                while (current.Next != null) current = current.Next;
                current.Next = newTask;
            }
        }

        // Prints all team members in the list
        public void PrintTeamMembers()
        {
            TeamMember current = HeadMember;
            while (current != null)
            {
                Console.WriteLine($"ID: {current.ID}, Name: {current.Name}, Skill Level: {current.SkillLevel}");
                current = current.Next;
            }
        }

        // Prints all tasks and shows the name of the assigned team member if assigned
        public void PrintTasks()
        {
            Task currentTask = HeadTask;
            while (currentTask != null)
            {
                // Find the team member assigned to this task
                TeamMember assignedMember = HeadMember;
                string assignedName = "Unassigned";

                while (assignedMember != null)
                {
                    if (assignedMember.ID == currentTask.Task_Assigned_To_ID)
                    {
                        assignedName = $"{assignedMember.Name} (ID {assignedMember.ID})";
                        break;
                    }
                    assignedMember = assignedMember.Next;
                }

            // Print task with name of assigned member
             Console.WriteLine($"ID: {currentTask.ID}, Name: {currentTask.Name}, Min Skill: {currentTask.Min_Skill_Level_Required}, Assigned To: {assignedName}");
            currentTask = currentTask.Next;
            }
        }


        // Performs a linear search by name
        public TeamMember SearchByName(string name)
        {
            TeamMember current = HeadMember;
            while (current != null)
            {
                if (current.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return current;
                current = current.Next;
            }
            return null;
        }

        // Sorts team members by skill level using bubble sort
        public void BubbleSortBySkillLevel()
        {
            if (HeadMember == null || HeadMember.Next == null) return;
            bool swapped;
            do
            {
                swapped = false;
                TeamMember current = HeadMember;
                while (current.Next != null)
                {
                    if (current.SkillLevel > current.Next.SkillLevel)
                    {
                        // Swap member data instead of nodes
                        (current.ID, current.Next.ID) = (current.Next.ID, current.ID);
                        (current.Name, current.Next.Name) = (current.Next.Name, current.Name);
                        (current.SkillLevel, current.Next.SkillLevel) = (current.Next.SkillLevel, current.SkillLevel);
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

         // Sorts team members alphabetically by name using insertion sort
        public void InsertionSortByName()
        {
            TeamMember sorted = null;
            TeamMember current = HeadMember;

            while (current != null)
            {
                TeamMember next = current.Next;
                if (sorted == null || string.Compare(current.Name, sorted.Name) < 0)
                {
                    current.Next = sorted;
                    sorted = current;
                }
                else
                {
                    TeamMember temp = sorted;
                    while (temp.Next != null && string.Compare(temp.Next.Name, current.Name) < 0)
                        temp = temp.Next;
                    current.Next = temp.Next;
                    temp.Next = current;
                }
                current = next;
            }
            HeadMember = sorted;
        }

         // Performs binary search on team member list by ID 
        public TeamMember BinarySearchByID(int id)
        {
            List<TeamMember> members = new List<TeamMember>();
            TeamMember current = HeadMember;
            while (current != null)
            {
                members.Add(current);
                current = current.Next;
            }
            members.Sort((a, b) => a.ID.CompareTo(b.ID));

            int left = 0, right = members.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (members[mid].ID == id)
                    return members[mid];
                else if (members[mid].ID < id)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return null;
        }

        // Assigns tasks to the best-fit member (lowest skill that still meets requirement)
        public void AssignTasks()
        {
            Task task = HeadTask;
            while (task != null)
            {
                TeamMember current = HeadMember;
                TeamMember bestFit = null;
                while (current != null)
                {
                    // Only assign if skill level is enough, and pick the lowest that qualifies
                    if (current.SkillLevel >= task.Min_Skill_Level_Required &&
                        (bestFit == null || current.SkillLevel < bestFit.SkillLevel))
                    {
                        bestFit = current;
                    }
                    current = current.Next;
                }
                if (bestFit != null)
                    task.Task_Assigned_To_ID = bestFit.ID;

                task = task.Next;
            }
        }

        // Create 10 sample team members and 10 sample tasks
        public void CreateSampleData()
        {
            // List of team members
            InsertTeamMember(1, "Alice", 7);
            InsertTeamMember(2, "Bob", 3);
            InsertTeamMember(3, "Charlie", 9);
            InsertTeamMember(4, "David", 5);
            InsertTeamMember(5, "Eva", 8);
            InsertTeamMember(6, "Frank", 2);
            InsertTeamMember(7, "Grace", 6);
            InsertTeamMember(8, "Hank", 10);
            InsertTeamMember(9, "Ivy", 4);
            InsertTeamMember(10, "Jack", 1);

            // List of tasks
            InsertTask(1, "Code Review", 5);
            InsertTask(2, "Documentation", 2);
            InsertTask(3, "Testing", 4);
            InsertTask(4, "UI Design", 6);
            InsertTask(5, "Deployment", 7);
            InsertTask(6, "Database", 3);
            InsertTask(7, "Security Audit", 8);
            InsertTask(8, "Bug Fixing", 4);
            InsertTask(9, "Client Meeting", 6);
            InsertTask(10, "Report Writing", 3);
        }
    }
}
