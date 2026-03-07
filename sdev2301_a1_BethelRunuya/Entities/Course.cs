using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace sdev2301_a1_BethelRunuya.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set;  }
        public string Name { get; set; } = "";
        public int Credits { get; set; }
        public List<Student> Students { get; set; } = new();
    }
}
