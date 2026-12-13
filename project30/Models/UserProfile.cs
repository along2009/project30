using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace project30.Models
{
    public class UserProfile
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [ForeignKey(typeof(User))]
        public int UserId { get; set; }

        [OneToOne]
        public User? User { get; set; }

        // מדדי ריצה וספרינטים (בשניות)
        public int Run1000Seconds { get; set; }
        public int Run2000Seconds { get; set; }
        public double DuneSprint10mSeconds { get; set; }
        public double DuneSprint30mSeconds { get; set; }
        public double WorstOf11SprintsSeconds { get; set; } // הספרינט הכי גרוע מתוך 11 (עם 45 שנ' מנוחה)

        // מדדי זחילה וצוקון
        public double Crawl30mSeconds { get; set; }         // זמן זחילה 30 מטר
        public int Crawl30mRoundsIn15Min { get; set; }      // סבבי זחילה 30 מטר ב-15 דקות
        public int Tzukon30m15KgRounds { get; set; }        // סבבי צוקון 30 מטר עם שק 15 ק"ג

        public string TargetUnit { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
