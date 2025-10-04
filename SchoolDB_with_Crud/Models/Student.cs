using System;
using System.Collections.Generic;

namespace SchoolDB_with_Crud.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? Age { get; set; }
}
