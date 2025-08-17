namespace EF_Core_A02.Models;

internal class Course_Instructors
{
    public int Course_Id { get; set; }
    public int Inst_Id { get; set; }
    public string Evaluation { get; set; } = default!;
    public Course Course { get; set; } = default!;
    public Instructor Instructor { get; set; } = default!;
}
