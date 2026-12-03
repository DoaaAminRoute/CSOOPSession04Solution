using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.AbstractClassVsInterface
{
	// Is an Employee
	internal class Intern : Employee
	{
		public int NumOfHours { get; set; }
		public Intern(int id, string name, int numOfHours) : base(id, name)
		{
			NumOfHours = numOfHours;
		}

		public override decimal CalcSalary()
		{
			return NumOfHours * 200m;
		}
	}
}
