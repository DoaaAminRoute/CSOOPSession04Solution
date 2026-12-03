using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.AbstractClassVsInterface
{
	// Manager is an Employee and Can Earn Bonus
	internal class Manager : Employee, IBonus
	{
		public decimal BaseSalary { get; set; }
		public Manager(int id, string name, decimal baseSalary):base(id , name)
		{
			BaseSalary = baseSalary;
		}

		public BonusType BonusType => BonusType.Managerial;

		public override decimal CalcSalary()
		{
			return BaseSalary;
		}
		public decimal CalcBonus()
		{
			return BaseSalary * 0.20m;
		}

		
	}
}
