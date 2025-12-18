using System;

namespace HelloWorld
{
	public class Cylinder
	{
		private double radius;
		private double length;
		
		public Cylinder(double radius, double length){
		  this.radius = radius;
		  this.length = length;
		}
		public Cylinder() : this(1.0, 1.0){}
		
		public double Radius{
		  get {return radius;}
		  set {radius = value;}
		}
		
		public double Length{
		  get {return length;}
		  set {length = value;}
		}
		
		public double Area(){
		  return 2 * Math.PI * Radius * (Radius + Length);

		}
		
		public double Volume(){
		  return Math.PI * Radius * Radius *Length;
		}
		
		public void CyInfo(){
		  Console.WriteLine($"Radius: {radius:N2}, Length: {length:N2}, Area: {Area():N2}, Volume: {Volume():N2} ");
		}
	}
}