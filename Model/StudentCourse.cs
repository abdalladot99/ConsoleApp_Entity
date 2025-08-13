using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ITI_Entity.Model
{
	public class StudentCourse
	{

		public int StudentID { get; set; }
		public Student Student { get; set; }


		public int CourseID { get; set; }
		public Course Course { get; set; }


		public double Grade { get; set; }

	}
}
