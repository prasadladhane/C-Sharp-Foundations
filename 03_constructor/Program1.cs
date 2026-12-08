using System;

class Demo{
	public Demo():this(10,"Prasad"){
		
		Console.WriteLine("In Constructor Demo");

	}
	public Demo(int x):this(){

		Console.WriteLine("In Para-Constructor");

	}
	public Demo(int x, string name){

		Console.WriteLine("In 2 Para-Constructor");

	}
}
class Client{
	static void Main(){
		Demo obj=new Demo(10);
	}
}

