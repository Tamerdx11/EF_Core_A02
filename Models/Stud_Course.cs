namespace EF_Core_A02.Models;

internal class Stud_Course
{
    public int Stud_Id { get; set; }
    public int Course_Id { get; set; }
    public int Grade { get; set; }
    public Student Student { get; set; } = default!;
    public Course Course { get; set; } = default!;
}
