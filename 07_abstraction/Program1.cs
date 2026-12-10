using System;

abstract class Vehicle{
	public abstract void Start();
	public void Stop(){
		Console.WriteLine("Vehicle Stopped");
	}
}
class Car:Vehicle{
	public override void Start(){
		Console.WriteLine("Car Started");
	}
}
class Client{
	static void Main(){
		Car obj=new Car();
		obj.Start();
		obj.Stop();
	}
}

