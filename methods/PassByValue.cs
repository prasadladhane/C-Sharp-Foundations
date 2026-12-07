using System;

class PassByValue{

	static void ChangeValue(int num){
		num=100;
	}
	static void Main(){
		int num =10;
		ChangeValue(num);
		Console.WriteLine(num);
	}
}
