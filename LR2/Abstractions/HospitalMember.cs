using System;
using System.IO;
using System.Text;

namespace LR2.Abstractions
{
    /// <summary>
    /// Requirement 1: Base hierarchy. Requirement 3: Properties.
    /// </summary>
    public abstract class HospitalMember
    {
        // Requirement 12: Static pointer to linked list head
        public static HospitalMember Head { get; private set; }
        public HospitalMember Next { get; private set; }

        public string Id { get; set; }
        public string Name { get; set; }

        // Requirement 4: Parameterless constructor
        public HospitalMember()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Name = "Unknown";
            AddToList(this);
        }

        // Requirement 4: Parameterized constructor
        public HospitalMember(string name)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Name = name;
            AddToList(this);
        }

        // --- 5 Methods ---
        private static void AddToList(HospitalMember newMember)
        {
            if (Head == null) Head = newMember;
            else
            {
                var current = Head;
                while (current.Next != null) current = current.Next;
                current.Next = newMember;
            }
        }

        // Requirement 12: Static method to view list
        public static string ViewLinkedList()
        {
            var sb = new StringBuilder();
            var current = Head;
            while (current != null)
            {
                sb.AppendLine(current.GetStatus());
                current = current.Next;
            }
            return sb.ToString();
        }

        // Requirement 9: Virtual method
        public virtual string GetStatus()
        {
            return $"[{Id}] {Name}";
        }

        // Requirement 11: File I/O
        public virtual void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, GetStatus() + Environment.NewLine);
        }

        public virtual string ReadFromFile(string filePath)
        {
            return File.Exists(filePath) ? File.ReadAllText(filePath) : "File not found.";
        }
        
        // Abstract method for polymorphism
        public abstract void PerformPrimaryRole();
    }
}
