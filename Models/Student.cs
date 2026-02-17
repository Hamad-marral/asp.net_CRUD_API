using System;
using System.Collections.Generic;

namespace StudentAPI.Models;

public partial class Student
{
    public int Id { get; set; }

    public string? StudentName { get; set; }
    

    public int? Age { get; set; }
   
    public string? RollNumber { get; set; }
}
