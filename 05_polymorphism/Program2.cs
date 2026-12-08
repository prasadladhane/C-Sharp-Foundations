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
		
		Parent obj1=new Parent();//parent fun
		obj1.Fun();
		
		Parent obj2=new Child();//Child fun
		obj2.Fun();

		Child obj3=new Child();//child fun
		obj3.Fun();

	}
}
