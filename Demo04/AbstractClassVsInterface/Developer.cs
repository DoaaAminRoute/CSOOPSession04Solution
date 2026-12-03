using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.AbstractClassVsInterface
{
	internal class Developer : Employee, IBonus
	{
		public Developer(int id, string name,decimal baseSalary, int closedTasks) : base(id, name)
		{
			BaseSalary = baseSalary;
			ClosedTasks = closedTasks;
		}

		public decimal BaseSalary { get; set; }
		public int ClosedTasks { get; set; }
		public BonusType BonusType => BonusType.Performance;
		public override decimal CalcSalary()
		{
			return BaseSalary;
		}
		public decimal CalcBonus()
		{
			return ClosedTasks * 100m;
		}

		
	}
}
