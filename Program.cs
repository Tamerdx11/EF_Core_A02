using EF_Core_A02.Data;
using EF_Core_A02.Models;
using EF_Core_A02.Repository;

namespace EF_Core_A02;

internal class Program
{
    static void Main()
    {
        // -----------------------  Context  -----------------------
        using var context = new ITIContext(); 

        var students = new Repository<Student>(context);
        var instructors = new Repository<Instructor>(context);
        var courses = new Repository<Course>(context);
        // and so on for other entities...

        // -----------------------  Create  -----------------------
        var newcourse = new Course()
        {
            Name = "C#",
            Description = "Programming Language",
            Duration = 120,
            Top_Id = null
        };
        courses.Add(newcourse);

        // -----------------------  Read  -----------------------
        var Course = courses.GetAll().First();
        Console.WriteLine($"ID: {Course.Id} : Course " +
                          $"Name: {Course.Name}\n" +
                          $"Duration:{Course.Duration} Hours, " +
                          $"Description: {Course.Description} \n\n");

        // -----------------------  Updating  -----------------------
        Course.Duration = 50;
        courses.Update(Course);

        var courseAfterUpdate = courses.GetAll().First();
        Console.WriteLine("-------------------- After Update --------------------\n");
        Console.WriteLine($"ID: {courseAfterUpdate.Id} : Course " +
                          $"Name: {courseAfterUpdate.Name}\n" +
                          $"Duration:{courseAfterUpdate.Duration} Hours, " +
                          $"Description: {courseAfterUpdate.Description}\n\n ");

        // -----------------------  Delete  -----------------------
        courses.Delete(Course.Id);
        var count = courses.GetAll().Count();
        Console.WriteLine("\n-------------------- After Delete --------------------\n");
        Console.WriteLine($"Count Courses: {count}");


        Console.ReadKey();
    }
}
