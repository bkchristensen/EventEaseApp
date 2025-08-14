using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;

namespace EventEaseApp.Services
{
    public class UserSessionService
    {
        public string SessionId { get; } = Guid.NewGuid().ToString();
        public string? RegisteredUser { get; set; }
        public HashSet<string> AttendedEvents { get; } = new();

        // Store all registrations per event
        private static Dictionary<string, List<RegistrationInfo>> registrations = new();

        public void MarkAttendance(string eventName, string userName, string email)
        {
            if (!string.IsNullOrWhiteSpace(eventName) && !string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(email))
            {
                AttendedEvents.Add(eventName);
                if (!registrations.ContainsKey(eventName))
                    registrations[eventName] = new List<RegistrationInfo>();
                // Prevent duplicate registration for same user/email
                if (!registrations[eventName].Any(r => r.Name == userName && r.Email == email))
                    registrations[eventName].Add(new RegistrationInfo { Name = userName, Email = email });
            }
        }

        public bool HasAttended(string eventName)
        {
            return AttendedEvents.Contains(eventName);
        }

        public List<RegistrationInfo> GetAttendees(string eventName)
        {
            return registrations.ContainsKey(eventName) ? registrations[eventName] : new List<RegistrationInfo>();
        }

        public class RegistrationInfo
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }
    }
}
