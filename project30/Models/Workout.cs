using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace project30.Models
{
    public class Workout
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // כוח / ריצה / סיבולת
        public string Difficulty { get; set; } = "בינוני";
        public string DayOfWeek { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<WorkoutLog> WorkoutLogs { get; set; } = new();
    }
}
