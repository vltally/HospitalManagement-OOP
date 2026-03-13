using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace LR3.Abstractions
{
    // Requirement 2: Delegate definition
    public delegate void MedicalActionHandler(string actionDescription);

    /// <summary>
    /// Requirement 1: Implementing IHospitalEntity.
    /// </summary>
    public abstract class HospitalMember : IHospitalEntity
    {
        // Requirement 12: Static pointer to linked list head
        public static HospitalMember? Head { get; private set; }
        public HospitalMember? Next { get; private set; }

        public string Id { get; set; }
        public string Name { get; set; }

        // Requirement 2: Event using delegate
        public event MedicalActionHandler? OnAction;

        public HospitalMember()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Name = "Unknown";
            AddToList(this);
        }

        public HospitalMember(string name)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5);
            Name = name;
            AddToList(this);
        }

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

        protected void RaiseAction(string desc) => OnAction?.Invoke(desc);

        // --- Requirement 4: Custom Indexers ---
        
        // Indexer 1: Access by linked list position
        public HospitalMember? this[int index]
        {
            get
            {
                var current = Head;
                for (int i = 0; i < index && current != null; i++) current = current.Next;
                return current;
            }
        }

        // Indexer 2: Access by ID
        public HospitalMember? this[string targetId]
        {
            get
            {
                var current = Head;
                while (current != null)
                {
                    if (current.Id == targetId) return current;
                    current = current.Next;
                }
                return null;
            }
        }

        // Requirement 1: Interface indexer implementation
        string IHospitalEntity.this[string key]
        {
            get
            {
                if (key == "TypeName") return this.GetType().Name;
                return "Unknown Meta";
            }
        }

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

        public virtual string GetStatus() => $"[{Id}] {Name}";

        public virtual void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, GetStatus() + Environment.NewLine);
        }

        public virtual string ReadFromFile(string filePath)
        {
            return File.Exists(filePath) ? File.ReadAllText(filePath) : "File not found.";
        }
        
        public abstract void PerformPrimaryRole();
    }
}
