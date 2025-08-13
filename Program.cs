using ConsoleApp_ITI_Entity.Data;
using ConsoleApp_ITI_Entity.Model;

namespace ConsoleApp_ITI_Entity
{
    internal class Program
    {
        static void Main(string[] args)
        {

			using (var context = new AppDbContext())
			{
 				var dep1 = new Department { Name = "IT", CreateDate = DateTime.Now };
				var dep2 = new Department { Name = "Business", CreateDate = DateTime.Now.AddDays(-10) };
				context.Departments.AddRange(dep1, dep2);

 				var c1 = new Course { Name = "Math" };
				var c2 = new Course { Name = "Programming" };
				var c3 = new Course { Name = "Economics" };
				var c4 = new Course { Name = "Networking" };
				context.Courses.AddRange(c1, c2, c3, c4);

 				var s1 = new Student { Fname = "Ali", Lname = "Ahmed", Email = "ali@example.com", SubjectName = "Math", Department = dep1 };
				var s2 = new Student { Fname = "Mona", Lname = "Hassan", Email = "mona@example.com", SubjectName = "Programming", Department = dep1 };
				var s3 = new Student { Fname = "Khaled", Lname = "Sami", Email = "khaled@example.com", SubjectName = "Economics", Department = dep2 };
				var s4 = new Student { Fname = "Sara", Lname = "Ibrahim", Email = "sara@example.com", SubjectName = "Networking", Department = dep1 };
				var s5 = new Student { Fname = "Omar", Lname = "Nabil", Email = "omar@example.com", SubjectName = "Math", Department = dep2 };
				context.Students.AddRange(s1, s2, s3, s4, s5);

 				context.StudentCourses.AddRange(
					new StudentCourse { Student = s1, Course = c1, Grade = 90 },
					new StudentCourse { Student = s1, Course = c2, Grade = 85 },
					new StudentCourse { Student = s2, Course = c2, Grade = 88 },
					new StudentCourse { Student = s2, Course = c4, Grade = 92 },
					new StudentCourse { Student = s3, Course = c3, Grade = 78 },
					new StudentCourse { Student = s3, Course = c1, Grade = 80 },
					new StudentCourse { Student = s4, Course = c4, Grade = 95 },
					new StudentCourse { Student = s4, Course = c2, Grade = 70 },
					new StudentCourse { Student = s5, Course = c1, Grade = 85 },
					new StudentCourse { Student = s5, Course = c3, Grade = 88 }
				);

 				context.SaveChanges();
			} 

			using (var context = new AppDbContext())
			{
				var topStudents = context.Students
					.Select(s => new
					{
						StudentName = s.Fname + " " + s.Lname,
						TotalGrade = s.StudentCourses.Sum(sc => sc.Grade)
					})
					.OrderByDescending(s => s.TotalGrade)
					.Take(5)
					.ToList();

				foreach (var student in topStudents)
				{
					Console.WriteLine($"{student.StudentName} - Total Grade: {student.TotalGrade}");
				}
			}


		}
    }
}
