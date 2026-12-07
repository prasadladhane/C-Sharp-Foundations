class Calculator{
	public int Add(int a, int b){
		
		return a+b;
	}
}
class Demo{
	static void Main(){
		Calculator clc=new Calculator();

		int result = clc.Add(10,10);
		Console.WriteLine("Addition of given numbers is:" + result);
	}
}
