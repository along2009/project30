using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace project30.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        [Unique]
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // "User" או "Admin"
        public bool IsBlocked { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [OneToOne(CascadeOperations = CascadeOperation.All)]
        public UserProfile? Profile { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<WorkoutLog> WorkoutLogs { get; set; } = new();
    }
}
