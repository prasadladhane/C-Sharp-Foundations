using System;

class EncapsDemo{
	private int bankBalance=25000;

	//java styled getter method
	
	public int GetAmount(){
		return bankBalance;
	}

	//java styled setter method
	
	public int SetValue(int bankBalance){
		this.bankBalance=bankBalance;
		return bankBalance;
	}
}
class Client{
	static void Main(){
		EncapsDemo obj=new EncapsDemo();
		int amount=obj.GetAmount();
		Console.WriteLine("Bank Balance before changing: "+amount);
		int newAmount=obj.SetValue(28000);
		Console.WriteLine("Bank Balance after changing: "+newAmount);
	}
}
