using System;
using System.Collections.Generic;
using System.Text;

namespace My_first_assignment
{
    public class Student : CommunityMember
    {
        public string Career { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public double GPA { get; set; }
        public int Semester { get; set; }
    }

}
