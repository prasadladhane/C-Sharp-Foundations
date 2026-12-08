using System;
class Parent:Object{
	public void Career(){
		Console.WriteLine("Job");
	}
}
class Child:Parent{
	public void Marry(){
		Console.WriteLine("Katrina");
	}
}
class Client{
	static void Main(){
		Child obj=new Child();
		obj.Career();
		obj.Marry();
	}
}
