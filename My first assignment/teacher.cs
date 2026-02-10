
using System;
using System.Collections.Generic;
using System.Text;

namespace My_first_assignment
{
    
    public  class Teacher : Employee
    {
        public string Subject { get; set; } = string.Empty;

        public int TeachingHours { get; set; }
    }
}