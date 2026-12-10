using System;

interface IMusicPlayer{
	void Start();
}
interface ICamera{
	void Start();
}
interface IGame{
	void Start();
}

class SmartPhone:IMusicPlayer,ICamera,IGame{
	void IMusicPlayer.Start(){
		Console.WriteLine("Started Music Player");
	}
	void ICamera.Start(){
		Console.WriteLine("Started Camera");
	}
	void IGame.Start(){
		Console.WriteLine("Started Game");
	}
}
class Client{
	static void Main(){
		SmartPhone obj=new SmartPhone();

		((ICamera)obj).Start();
		((IMusicPlayer)obj).Start();
		((IGame)obj).Start();
	}
}
