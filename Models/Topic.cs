namespace EF_Core_A02.Models;

internal class Topic
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public IEnumerable<Course> Courses { get; set; } = default!;
}
