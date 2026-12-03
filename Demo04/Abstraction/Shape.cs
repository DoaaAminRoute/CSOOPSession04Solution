using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Abstraction
{
	// Concrete Class: [Fully Implemented All Members must be implemented]
	// Abstract Keyword: [Class, Method, property]
	// abstract members can only be defined in abstract classes not concrete classes
	// Abstract Class: Container For Common Code[Fully Implmeneted memebers, Abstracted Members]
	//               : is A Partial Implementation of a another Class
	//               : Can not Create Instance of Abstract Class Beacause it is not fully implemented
	internal abstract class Shape
	{
		// Fully Implemented Property 
		// Automaic Property
		// Compiler Will Generate Backing Field For You
		public string Color { get; protected set; } = default!;

		// Abstract Method: [No Implementation, No Body] Like Virtual Method Without Body
		// Method Signature
		public abstract double Area();
		public abstract double Perimeter();

		// Just For Initialization of Common Property of Abstract Class ---> Ctor Chaining For Child
		protected Shape(string color)
		{
			Color = color;
		}

		public virtual void Describe()
		{
			Console.WriteLine($"I am Parent [Shape] With Color: {Color}");
		}
		public void Display()
		{
			Console.WriteLine($"[{GetType().Name}], Color: {Color}");
			Console.WriteLine($"Area: {Area():F2}");
			Console.WriteLine($"Perimeter: {Perimeter():F2}");
		}

	}
}
