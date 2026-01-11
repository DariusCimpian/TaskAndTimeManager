using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Proiect2MIP.Models
{
   
    public class StudySession
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

    
        [Indexed]
        public int SubjectId { get; set; }

        [Ignore]
        public TimeSpan Duration => EndTime - StartTime;
    }
}
