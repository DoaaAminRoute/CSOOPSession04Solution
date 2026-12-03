using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Abstraction
{
	internal class Circle : Shape
	{
		public double Radius { get; set; }
		public Circle(string color, double radius) : base(color)
		{
			Radius = radius;
		}

		public override double Area()
		{
			return Radius * Radius * 3.14;
			//return Math.Pow(Radius, 2) * Math.PI;
		}

		public override double Perimeter()
		{
			return 2 * 3.14 * Radius;
		}
		public override void Describe()
		{
			Console.WriteLine($"I am Child [Circle] With Radius: {Radius}");
		}
	}
}
