using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ITI_Entity.Model
{
	public class Student
	{
		[Key]
		public int ID { get; set; }

		[Required, MaxLength(50)]
		public string Fname { get; set; }

		public string Lname { get; set; }

		[EmailAddress]
		public string Email { get; set; }

		public string SubjectName { get; set; }

		public string Address { get; set; } = "Cairo";

		// Foreign Key to Department
		//[ForeignKey("DepartmentID")]
		public int DepartmentID { get; set; }
		public Department Department { get; set; }

		public ICollection<StudentCourse> StudentCourses { get; set; }
	}
}

