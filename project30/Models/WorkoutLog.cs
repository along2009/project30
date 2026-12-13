using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace project30.Models
{
    public class WorkoutLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [ForeignKey(typeof(User))]
        public int UserId { get; set; }

        [ManyToOne]
        public User? User { get; set; }

        [ForeignKey(typeof(Workout))]
        public int WorkoutId { get; set; }

        [ManyToOne]
        public Workout? Workout { get; set; }

        public DateTime CompletedDate { get; set; } = DateTime.Now;
        public bool IsDone { get; set; }
    }
}
