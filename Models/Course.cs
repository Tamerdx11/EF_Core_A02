namespace EF_Core_A02.Models;

internal class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int Duration { get; set; }
    public string Description { get; set; } = default!;
    public int? Top_Id { get; set; }
    public Topic? Topic { get; set; }
    public IEnumerable<Course_Instructors> Course_Instructors { get; set; } = default!;
    public IEnumerable<Stud_Course> Stud_Courses { get; set; } = default!;
}
