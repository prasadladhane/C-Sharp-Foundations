using System;

interface IPayment{
	void Pay(double amount);
}
class GPay:IPayment{
	public void Pay(double amount){
		Console.WriteLine("Payment done");
	}
}
class Client{
	static void Main(){
		GPay obj=new GPay();
		obj.Pay(5000.78);
	}
}
