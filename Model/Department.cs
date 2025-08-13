using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ITI_Entity.Model
{
	public class Department
	{
		public int ID { get; set; }

		[Required, MaxLength(50)]
		public string Name { get; set; }

		public DateTime CreateDate { get; set; }

		public ICollection<Student> Students { get; set; }
	}
}
