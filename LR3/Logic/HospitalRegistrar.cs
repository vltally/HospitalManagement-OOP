using System;
using System.Collections.Generic;
using System.Linq;
using LR3.Abstractions;
using LR3.Entities;

namespace LR3.Logic
{
    /// <summary>
    /// Requirement 2: Solution using delegates and Requirement 5: Lambdas/Anon methods.
    /// </summary>
    public class HospitalRegistrar
    {
        private List<string> _actionLogs = new List<string>();

        // Requirement 2: Implementing a central handler
        public void AttachService(HospitalMember member)
        {
            // Requirement 5: Lambda Expression (demonstration)
            member.OnAction += (desc) => {
                string entry = $"[REGISTRAR] {DateTime.Now:HH:mm:ss}: {desc}";
                _actionLogs.Add(entry);
                Console.WriteLine(entry);
            };
        }

        // Requirement 5: More Lambdas
        public HospitalMember? FindFirst(Func<HospitalMember, bool> predicate)
        {
            var current = HospitalMember.Head;
            while (current != null)
            {
                if (predicate(current)) return current;
                current = current.Next;
            }
            return null;
        }

        public List<HospitalMember> FindAll(Predicate<HospitalMember> filter)
        {
            var list = new List<HospitalMember>();
            var current = HospitalMember.Head;
            while (current != null)
            {
                if (filter(current)) list.Add(current);
                current = current.Next;
            }
            return list;
        }

        public void PrintRegistry()
        {
            Console.WriteLine("--- CURRENT REGISTRY STATE ---");
            Console.WriteLine(HospitalMember.ViewLinkedList());
        }

        public void DisplayLogs()
        {
            Console.WriteLine("--- ACTION LOGS ---");
            // Requirement 5: Lambda for iteration
            _actionLogs.ForEach(log => Console.WriteLine(log));
        }
    }
}
