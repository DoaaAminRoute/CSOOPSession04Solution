using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Interface
{
	// Delveloper 01
	internal interface IPhone
	{
		// What U Can Write inside interface?
		// 1. Signature For Property [No Backing Filed Will  be create]

		public string Model { get; }

		// 2. Signature For Methods
		void Call(string number);
		void SendSms(string message);
		void Proccess();

		// 3. Default Implmented Method C# 8.0 (.NET Core 3.1 (2019))
		void LogProccess()
		{
			Console.WriteLine($"[IPhone Default Methos] ... Logging Proccess");
		}
	
	}
}
