using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.AbstractClassVsInterface
{
	internal abstract class Employee
	{
		public Employee(int id, string name)
		{
			Id = id;
			Name = name;
		}

		// Shared Data Between Employees
		public int Id { get; set; }
		public string Name { get; set; }

		// Shared Methods Behaviors
		public void GetInfo()
		{
			Console.WriteLine($"Id: {Id} - Name: {Name} - {GetType().Name}");
		}
		public abstract decimal CalcSalary();

	}
}
