using System;


namespace HelloWorld
{
	public class Circle
	{
		private double radius;
		
		public double Radius {
		  get {return radius;}
		  set {radius = value;}
		}
		
		public Circle(double radius){
		  this.radius = radius;
		} 
		public Circle() : this(1.0){}
		
		public double Area(){
		  return Math.PI * Math.Pow(Radius, 2);
		}
		
		public void CirInfo(){
		  Console.WriteLine($"Radius: {radius:N2}, Area:{Area():N2}");
		  }
	}
}