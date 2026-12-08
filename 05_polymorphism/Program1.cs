using System;

class Parent{
	public void Run(){
		Console.WriteLine("In Parent Run");
	}
}
class Child:Parent{
	public new void Run(){
		Console.WriteLine("In Child Run");
	}
}
class Client{
	static void Main(){
		Child obj=new Child();
		obj.Run();
	}
}
