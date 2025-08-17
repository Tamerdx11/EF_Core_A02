namespace EF_Core_A02.Models;

internal class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public DateTime Hiring_Date { get; set; }
    public int? MG_Id { get; set; }
    public IEnumerable<Student> Students { get; set; } = default!;
    public Instructor Manager { get; set; } = default!;
    public IEnumerable<Instructor> Instructors { get; set; } = default!;
}
