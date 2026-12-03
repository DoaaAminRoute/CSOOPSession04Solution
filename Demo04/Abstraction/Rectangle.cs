using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Abstraction
{
	// Concrete Class : Concrete Calss   ---> Inherits
	// Concrete Class : Abstract Calss   ---> Inherits & Implments All Abstract Members
	// class : interface      --> Imlments All Interface Members
	// Struct : interface      --> Imlments All Interface Members
	// interface : interface  --> Interface Inherit From Another Interface
	internal class Rectangle : Shape // Inherit & Implments
	{
		public double Width { get; set; }
		public double Height { get; set; }
		public Rectangle(string color, double width, double height):base(color)
		{
			Width = width; 
			Height = height;
		}
		public override double Area()
		{
			return Width * Height;
		}

		public override double Perimeter()
		{
			return 2 * (Width + Height);
		}

	}
}
