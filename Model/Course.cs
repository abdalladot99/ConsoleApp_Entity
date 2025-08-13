using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ITI_Entity.Model
{
	public class Course
	{
		public int ID { get; set; }

		[Required, MaxLength(50)]
		public string Name { get; set; }

		public ICollection<StudentCourse> StudentCourses { get; set; }
	}
}
