namespace Lab1_homework_SHuvalova_ISP231
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1
            Console.WriteLine("enter number 1: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter number 2: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine(num1 + num2);
            Console.WriteLine(num1 - num2);
            Console.WriteLine(num1 * num2);
            Console.WriteLine(num1 / num2);

            //2
            Console.WriteLine("enter your name: ");
            string name = Console.ReadLine();
            Console.WriteLine("enter your age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("enter your fovorite programming language: ");
            string prog_lang = Console.ReadLine();

            Console.WriteLine($"Hi, {name}!");
            Console.WriteLine($"You're {age} years old.");
            Console.WriteLine($"You're favorite programming language - {prog_lang}");


            //3

            Console.WriteLine("enter number 1: ");
            Double a = int.Parse(Console.ReadLine());
            Console.WriteLine("enter number 2: ");
            Double b = int.Parse(Console.ReadLine());
            Console.WriteLine("enter number 3: ");
            Double c = int.Parse(Console.ReadLine());
            Double x = 5;
            Double deistveie1 = Math.Pow(x, 2);
            Double deistvie2 = b * x;
            Console.WriteLine(a * deistveie1 + deistvie2 + c);

            //4

            Console.WriteLine("enter your name: ");
            string name4 = Console.ReadLine();
            Console.WriteLine("enter your age: ");
            int age4 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter your city: ");
            string city = Console.ReadLine();
            Console.WriteLine("enter your favorite number: ");
            Double number = Double.Parse(Console.ReadLine());
            Double num_cube = Math.Pow(number, 2);
            Console.WriteLine("enter your temperature in C: ");
            int temp = int.Parse(Console.ReadLine());

            Double F = (temp * 1.8) + 32;

            Console.WriteLine($"Привет, {name4}!");
            Console.WriteLine($"Тебе {age4} лет. ");
            Console.WriteLine($"В следующем году тебе будет {age4 + 1} лет");
            Console.WriteLine($"Ты живешь в городе: {city}");
            Console.WriteLine($"Твоё любимое число - {number}, (в квадрате: {num_cube})");
            Console.WriteLine($"Температура за окном в Цельсиях: {temp}; В фаренгейтах: {F}");

























        }
    }
}