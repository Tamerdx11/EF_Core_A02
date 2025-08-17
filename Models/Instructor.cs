namespace EF_Core_A02.Models;

internal class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Address { get; set; } = default!;
    public decimal Bonus { get; set; }
    public decimal Salary { get; set; }
    public decimal Hour_Rate { get; set; }
    public int? Dep_Id { get; set; }
    public IEnumerable<Course_Instructors> Course_Instructors { get; set; } = default!;
    public Department? ManagedDepartment { get; set; }
    public Department? Department { get; set; } = default!;

}
