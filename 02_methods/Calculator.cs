class Calculator{
	public int Add(int a, int b){
		
		return a+b;
	}

	public int Sub(int a, int b){
		if(a>b)return a-b;
		else return b-a;
	}

	public int Mult(int a, int b){
		return a*b;
	}

	public int Div(int a, int b){
		return a/b;
	}
}
class Demo{
	static void Main(){
		Calculator clc=new Calculator();

		int addition = clc.Add(a:10,b:10);
		Console.WriteLine("Addition:" + addition);
		
		Console.WriteLine("-----------------------------------------------");

		int subtraction = clc.Sub(a:20,b:10);
		Console.WriteLine("Subtraction:" + subtraction);
		
		Console.WriteLine("-----------------------------------------------");
		
		int multiplication = clc.Mult(a:20,b:10);
		Console.WriteLine("Multiplication:" + multiplication);
		
		Console.WriteLine("-----------------------------------------------");

		int division = clc.Div(a:20,b:10);
		Console.WriteLine("Division:" + division);
		
		Console.WriteLine("-----------------------------------------------");
	}
}
