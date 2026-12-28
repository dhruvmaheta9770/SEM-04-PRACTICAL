using System;
class Calculator
{
	static void Main()
	{
		double a,b;
		Console.Write("enter the first value : ");
		a = Convert.ToDouble(Console.ReadLine());
		Console.Write("enter the second for b : ");
		b = Convert.ToDouble(Console.ReadLine());
		Console.WriteLine("choose operator to perform operation among +  -  *  /");
		char op = Convert.ToChar(Console.ReadLine());
		
		switch(op)
		{
			case '+':
			{
				Console.WriteLine("Ans : "+(a+b));
				break;
			}
			case '-':
			{
				Console.WriteLine("Ans : "+(a-b));
				break;
			}
			case '*':
			{
				Console.WriteLine("Ans : "+(a*b));
				break;
			}
			case '/':
			{
				if(b!=0)
				{
					Console.WriteLine("Ans : "+(a/b));
				}
				else{
					Console.WriteLine("invalid value zero 0 for devision");
				}
				break;
			}
			default : 
			{
				Console.WriteLine("invalid operator");
				break;
			}
		}			
	}
}