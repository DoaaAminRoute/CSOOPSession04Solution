using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.Interface
{
	internal class SmartPhone : IPhone, ICamera
	{
		public SmartPhone(string model)
		{
			Model = model;
		}

		public string Model { get; set; }

		public void Call(string number)
		{
			Console.WriteLine($"Model: {Model} ---> Calling : {number}");
		}

		public void SendSms(string message)
		{
			Console.WriteLine($"Model: {Model} ---> Sending : {message} ");
		}

		
		public void TakePhoto()
		{
			Console.WriteLine($"Model: {Model} ---> Taking Photo");
		}
		public void RecordVideo()
		{
			Console.WriteLine($"Model: {Model} ---> Recording Video");
		}

		void IPhone.Proccess()
		{
			Console.WriteLine($"{Model} ---> Proccess From IPhone");
		}

		void ICamera.Proccess()
		{
			Console.WriteLine($"{Model} ---> Proccess From ICamera");
		}
	}
}
