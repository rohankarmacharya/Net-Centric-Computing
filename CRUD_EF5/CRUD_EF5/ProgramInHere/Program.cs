using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

// Student Model
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int RollNo { get; set; }
    public string Class { get; set; }
}

// Database Context
public class StudentContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Update connection string according to your SQL Server configuration
        optionsBuilder.UseSqlServer(@"Server=.;Database=StudentDB;Trusted_Connection=True;");
    }
}

// CRUD Operations
public static class StudentRepository
{
    // Create
    public static void AddStudent(Student student)
    {
        using (var context = new StudentContext())
        {
            context.Students.Add(student);
            context.SaveChanges();
        }
    }

    // Read All
    public static List<Student> GetAllStudents()
    {
        using (var context = new StudentContext())
        {
            return context.Students.ToList();
        }
    }

    // Update
    public static void UpdateStudent(Student student)
    {
        using (var context = new StudentContext())
        {
            context.Entry(student).State = EntityState.Modified;
            context.SaveChanges();
        }
    }

    // Delete
    public static void DeleteStudent(int studentId)
    {
        using (var context = new StudentContext())
        {
            var student = context.Students.Find(studentId);
            if (student != null)
            {
                context.Students.Remove(student);
                context.SaveChanges();
            }
        }
    }
}