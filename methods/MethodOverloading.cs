using System;

class MethodOverloadingDemo : Object{
	public void run(){
		Console.WriteLine("Mark Runs");
	}
	public void run(int speed){
		Console.WriteLine("Mark run with speed of:"+speed);
	}
}
class Demo{
	static void Main(){
		MethodOverloadingDemo obj=new MethodOverloadingDemo();
		obj.run();
		obj.run(30);
	}
}
