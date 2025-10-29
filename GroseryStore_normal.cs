using System;

namespace GroceryStore
{
	class Program
	{



		static void Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			Console.InputEncoding = System.Text.Encoding.UTF8;
			Console.ForegroundColor = ConsoleColor.DarkGreen;
			Console.WriteLine("===Вітаємо у магазині продуктів===");
			Console.WriteLine("\n===Наші товари===");
			Console.WriteLine("\nЯблука-30 грн/кг");
			Console.WriteLine("Груші-45 грн/кг");
			Console.WriteLine("Вогурок-35 грн/кг");
			Console.WriteLine("Парадичка-50 грн/кг");
			Console.WriteLine("Замачав-115 грн/банка");
			Console.WriteLine("Суль-55 грн/кг");
			Console.ResetColor();

			double price1 = 30, price2 = 45, price3 = 35, price4 = 50, priсe5 = 115, price6 = 55;

			Console.ForegroundColor = ConsoleColor.Red;
			Console.Write("\nКількість яблук(кг)");
			int qty1 = Convert.ToInt32(Console.ReadLine());
			Console.Write("Кількість груш(кг)");
			int qty2 = Convert.ToInt32(Console.ReadLine());
			Console.Write("Кількість вогурків(кг)");
			int qty3 = Convert.ToInt32(Console.ReadLine());
			Console.Write("Кількість парадичок(кг)");
			int qty4 = Convert.ToInt32(Console.ReadLine());
			Console.Write("Кількість замачав(кг)");
			int qty5 = Convert.ToInt32(Console.ReadLine());
			Console.Write("Кількість сулі(кг)");
			int qty6 = Convert.ToInt32(Console.ReadLine());
			Console.ResetColor();

			double sum1 = price1 * qty1;
			double sum2 = price2 * qty2;
			double sum3 = price3 * qty3;
			double sum4 = price4 * qty4;
			double sum5 = priсe5 * qty5;
			double sum6 = price6 * qty6;
			double total = sum1 + sum2 + sum3 + sum4 + sum5 + sum6;

			Random rnd = new Random();
			double discount = Math.Round(rnd.NextDouble() * 10, 2);
			double discountAmount = total * discount / 100;
			double finalTotal = total - discountAmount;

			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("\n=== Рахунок покупця ===");
			Console.ResetColor();

			Console.WriteLine($"Яблука: {qty1} шт × {price1} грн = {sum1} грн");
			Console.WriteLine($"Груші: {qty2} шт × {price2} грн = {sum2} грн");
			Console.WriteLine($"Вогурок: {qty3} шт × {price3} грн = {sum3} грн");
			Console.WriteLine($"Парадичка: {qty4} шт × {price4} грн = {sum4} грн");
			Console.WriteLine($"Замачав: {qty5} шт × {priсe5} грн = {sum5} грн");
			Console.WriteLine($"Суль: {qty6} шт × {price6} грн = {sum6} грн");

			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine($"\nЗагальна сума: {Math.Round(total, 2)} грн");
			Console.WriteLine($"Знижка: {discount}% (-{Math.Round(discountAmount, 2)} грн)");
			Console.WriteLine($"До оплати: {Math.Round(finalTotal, 2)} грн");
			Console.ResetColor();

			Console.ForegroundColor = ConsoleColor.Cyan;
			Console.WriteLine("\nДякуємо за покупку!");
			Console.ResetColor();

		}
	}
}