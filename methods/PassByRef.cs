using System;
class PassByRefDemo{
	static void ChangeValue(ref int num){
		num=100;
	}
	static void Main(){
		int num=10;
		ChangeValue(ref num);
		Console.WriteLine(num);
	}
}
