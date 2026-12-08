using System;
sealed class Parent{
	public void Fun(){
		Console.WriteLine("In Fun");
	}
}
class Child:Parent{
	public void Run(){
		Console.WriteLine("In Run");
	}
}
class Client{
	static void Main(){
		Child obj1=new Child();
		obj1.Run();
		obj1.Fun();
	}
}
