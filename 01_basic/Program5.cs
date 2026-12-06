class Parent{
	int num1=10;
	public Parent(){
		Console.WriteLine("Inside Parent Constructor");
	}
	public void printParent(){
		Console.WriteLine(num1);
	}
}
class Child : Parent{
	int num2=20;
	public Child():base(){
		Console.WriteLine("Inside Child Constructor");
	}
	public void printChild(){
		Console.WriteLine(num2);
	}
}
class Client{
	static void Main(){
		Child obj=new Child();
		obj.printChild();
		obj.printParent();
	}
}
