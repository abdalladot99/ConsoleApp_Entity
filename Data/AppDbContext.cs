using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp_ITI_Entity.Model;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp_ITI_Entity.Data
{
	internal class AppDbContext : DbContext
	{
		public DbSet<Student> Students { get; set; }
		public DbSet<Department> Departments { get; set; }
		public DbSet<Course> Courses { get; set; }
		public DbSet<StudentCourse> StudentCourses { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(@"Server=.;Database=SchoolDB;Trusted_Connection=True;");
		}
 		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Composite key for StudentCourse
			modelBuilder.Entity<StudentCourse>()
				.HasKey(sc => new { sc.StudentID, sc.CourseID });

			// Many-to-Many relationship
			modelBuilder.Entity<StudentCourse>()
				.HasOne(sc => sc.Student)
				.WithMany(s => s.StudentCourses)
				.HasForeignKey(sc => sc.StudentID);

			modelBuilder.Entity<StudentCourse>()
				.HasOne(sc => sc.Course)
				.WithMany(c => c.StudentCourses)
				.HasForeignKey(sc => sc.CourseID);
		}
	
	
	}
}
