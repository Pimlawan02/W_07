using System;

namespace HelloWorld
{
	public class Rectangle
	{
	  private double width;
	  private double height;
	  
	  public Rectangle(double width, double height){
	    this.width = width;
	    this.height = height;
	  }
	  
	  public Rectangle(): this(1.0, 1.0){}
	  
	  public double Width{
	    get {return width;}
	    set {width = value;}
	  }
	  
	  public double Height{
	    get {return height;}
	    set {height = height;}
	  }
	  
	  public double Area(){
	    return Width * Height;
	  }
	  
	  public void RecInfo(){
	    Console.WriteLine($"Width: {width:N2}, Height: {height:N2}, Area: {Area():N2} ");
	  }
		
		}
	}
