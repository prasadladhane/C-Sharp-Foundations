using System;

class Student{
	public static string GetStudentName(string name="John"){  //optional parameter
		return name;
	}

	public int GetStudentAge(int age=21){      //optional parameter
		return age;
	}
}
class Demo{
	static void Main(){
		Student st=new Student();

		/*
		string name=Student.GetStudentName(name:"Mark");    //named argument
		int age=st.GetStudentAge(age:19);                   //named argument
		*/
  
		string name=Student.GetStudentName();
		int age=st.GetStudentAge();

		Console.WriteLine(name + "  " + age);
	}
}
