namespace EF_Core_A02.Models;

internal class Student
{
    public int Id { get; set; }
    public string FName { get; set; } = default!;
    public string LName { get; set; } = default!;
    public int Age { get; set; }
    public string Address { get; set; } = default!;
    public int? Dep_Id { get; set; }
    public Department? Department { get; set; } = default!;
    public IEnumerable<Stud_Course> Stud_Courses { get; set; } = default!;
}
