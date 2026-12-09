using System;

class Demo2{
	private int _bankBalance=25000;
	
	public int BankBalanceData{

		get => _bankBalance;

		set {
			if(value>=0){
				_bankBalance=value;
			}
		}
	}
}
class Client{
	static void Main(){
		Demo2 obj1=new Demo2();

		int oldAmount=obj1.BankBalanceData;
		Console.WriteLine("Old Amount:"+oldAmount);

		obj1.BankBalanceData=30000;
		Console.WriteLine("Updated Amount:"+obj1.BankBalanceData);
	}
}
