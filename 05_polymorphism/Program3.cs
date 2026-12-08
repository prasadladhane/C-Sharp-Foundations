using System;

class Parent{
	public virtual void Fun(){
		Console.WriteLine("In Parent Fun");
	}
}
class Child:Parent{
	public override void Fun(){
		Console.WriteLine("In Child Fun");
	}
}
class Client{
	static void Main(){
		Console.WriteLine("In Main");
		
		Child obj4=new Parent();//parent fun
		obj4.Fun();//error
	}
}
