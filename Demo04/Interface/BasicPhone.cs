using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Interface
{
	// Developer 02
	internal class BasicPhone : IPhone
	{
		public BasicPhone(string model)
		{
			Model = model;
		}

		// Automaic Property Fully Implemented Prop Compiler Will Generate Backing Behind Field Attibute
		public string Model { get;  }

		public void Call(string number)
		{
			Console.WriteLine($"Model: {Model} ---> Calling : {number}");
		}
		public void SendSms(string message)
		{
			Console.WriteLine($"Model: {Model} ---> Sending : {message} ");
		}
		public void Proccess()
		{
			Console.WriteLine($"Model: {Model} --> Proccess [Basic Phone]");
		}

		public void LogProccess()
		{
			Console.WriteLine($"[IPhone Basic Phone] ... Logging Proccess");
		}
	}
}
