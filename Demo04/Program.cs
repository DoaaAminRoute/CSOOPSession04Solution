using Demo04.AbstractClassVsInterface;
using Demo04.Abstraction;
using Demo04.Interface;

namespace Demo04
{
	
	internal class Program
	{
		static void PrintPhone(IPhone phone)// Implements IPhone
		{
			phone.Call("01236550");
			phone.SendSms("Hello");
		}

		static void Main(string[] args)
		{
			#region Abstraction 
			////Shape shape = new Shape(); // Can not Create Instance of Abstract Class
			////shape.Area();


			////Rectangle rectangle = new Rectangle("Red", 5, 10);
			////rectangle.Display();

			////Circle circle = new Circle("Green", 10);
			////// circle.Display();

			////Shape shape = circle; // Can Refere To Object Of Classess Implenets Shape Class
			////shape.Display();

			//Shape[] shapes =
			//{
			//	new Circle("Red", 5),
			//	new Rectangle("Blue", 10, 15),
			//	new Circle("Gree", 10)
			//};

			//double totalArea = 0;

			//foreach(Shape shape in shapes)
			//{
			//	Console.WriteLine($"({shape.GetType().Name}  --> Area: {shape.Area():F2})");
			//	totalArea += shape.Area();
			//}

			//Console.WriteLine($"Total Area = {totalArea}"); 
			#endregion

			#region Interface Example 01

			// IPhone phone = new IPhone(); // Invalid Can not Create An Object From Interface

			//BasicPhone basicPhone = new BasicPhone("Nokia 6600");
			//basicPhone.LogProccess();
			//basicPhone.Call("010123456789");
			//basicPhone.SendSms("Welcome 6600");
			//basicPhone.Proccess();
			//Console.WriteLine(basicPhone.Model);
			////basicPhone.Model = "ay7aga"; // Invalid
			//basicPhone.LogProccess();// Invalid

			//IPhone phone = new BasicPhone("Nokia 6600");
			//phone.Call("010123456789");
			//phone.SendSms("Welcome 6600");
			//phone.Proccess();
			//phone.LogProccess();
			//Console.WriteLine(phone.Model);
			//phone.Model = ""; // invalid


			//SmartPhone smartPhone = new SmartPhone("IPhone 18");
			//smartPhone.Call("010123456789");
			//smartPhone.SendSms("Welcome");
			//smartPhone.TakePhoto();
			//smartPhone.RecordVideo();
			//smartPhone.Proccess();
			//smartPhone.LogProccess();

			//IPhone smartPhone = new SmartPhone("IPhone 18");
			//smartPhone.Call("010123456789");
			//smartPhone.SendSms("Welcome");
			////smartPhone.TakePhoto();
			////smartPhone.RecordVideo();
			//smartPhone.Proccess();
			//smartPhone.LogProccess();

			//ICamera smartPhone = new SmartPhone("IPhone 18");
			////smartPhone.Call("010123456789");
			////smartPhone.SendSms("Welcome");
			//smartPhone.TakePhoto();
			//smartPhone.RecordVideo();
			////smartPhone.Proccess();
			////smartPhone.LogProccess();

			////SmartPhone sPhone = new SmartPhone("Test");
			//BasicPhone sPhone = new BasicPhone("Test");
			//NewPhone newPhone = new NewPhone("Test");


			#endregion

			#region Interface Example 02

			//SmartPhone smartPhone = new SmartPhone("IPhone 18");
			//smartPhone.Proccess();

			//IPhone smartPhoneFromIPhone = new SmartPhone("IPhone 18");
			//smartPhoneFromIPhone.Proccess();
			//ICamera smartPhoneFromICamera = new SmartPhone("IPhone 18");
			//smartPhoneFromICamera.Proccess();



			#endregion

			#region Abstract Class & Interface Need
			//Manager manager = new Manager(1, "Ahmed", 2000m);
			//manager.GetInfo();
			//Console.WriteLine(manager.CalcSalary()); 
			//Console.WriteLine(manager.CalcBonus());

			//Developer developer = new Developer(2, "Mohamed", 5000m, 5);
			//developer.GetInfo();
			//Console.WriteLine(developer.CalcSalary());
			//Console.WriteLine(developer.CalcBonus());

			//Intern intern = new Intern(3, "Maraim", 6);
			//intern.GetInfo();
			//Console.WriteLine(intern.CalcSalary()); 

			//Employee[] employees =
			//{
			//	new Manager(1, "Ahmed", 2000m),
			//	new Developer(2, "Mohamed", 5000m, 5),
			//	new Intern(3, "Maraim", 6)
			//};

			//foreach(Employee employee in employees)
			//{
			//	employee.GetInfo();
			//	Console.WriteLine($"Salary: {employee.CalcSalary()}");

			//	if(employee is IBonus bonusEmployee)
			//		Console.WriteLine($"Bonus: {bonusEmployee.CalcBonus()}");
			//	else
			//		Console.WriteLine("Does not has bonus");
			//} 
			#endregion

		}
	}
}
