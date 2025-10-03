
using common.enums;

namespace MyApp
{
    
    class Program
    {
        static void Main(string[] args)
        {
            //string [] days= Enum.GetNames(typeof(weekdays));
            //for(int i=0;i<days.Length;i++)
            //{
            //    Console.WriteLine(days[i]);
            //}

            //PersonStruct[] persons = new PersonStruct[3];
            //for(int i=0;i<3;i++)
            //{
            //    int age;
            //    int.TryParse(Console.ReadLine(), out age);
            //    string n=Console.ReadLine();
            //    persons[i].age = age;
            //    n = persons[i].name;
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"name of p{i + 1} is {persons[i].name} and age is {persons[i].age}");
            //}

            //seasons se;
            //string s;
            //do
            //{
            //    Console.WriteLine("Enter season");
            //    s=Console.ReadLine();
            //}while(!Enum.TryParse(s,out se));
            //if (se == seasons.winter)
            //{
            //    Console.WriteLine("dec to feb");
            //}
            //else if (se == seasons.spring)
            //{
            //    Console.WriteLine("mar to may");
            //}
            //else if (se == seasons.summer)
            //{
            //    Console.WriteLine("jun t aug");
            //}
            //else
            //    Console.WriteLine("sep to nov");

            //permissions p2 = 0;
            //string op;
            //while (true)
            //{
            //    Console.WriteLine("Enter operation type (add - remove ");
            //    op=Console.ReadLine();
            //    Console.WriteLine("permission ? ");
            //    string s = Console.ReadLine();
            //    if(s=="done")
            //    {
            //        break;
            //    }
            //    if (op == "add")
            //    {
            //        if (Enum.TryParse(s, out permissions per))
            //        {

            //            p2 = p2 | per;
            //            Console.WriteLine(p2);
            //        }
            //    }
            //    if(op=="remove")
            //    {
            //        if (Enum.TryParse(s, out permissions per)) ;
            //        p2 = p2 ^ per;
            //        Console.WriteLine(p2);
            //    }

            //}

            //colors color;
            //do
            //{
            //    Console.WriteLine("enter a primary color");
            //}
            //while (!Enum.TryParse(Console.ReadLine(), out color));

            //if(color!=colors.blue && color!=colors.red && color!=colors.green)
            //{
            //    Console.WriteLine("Not Primay");
            //}
            //else
            //{
            //    Console.WriteLine("Primary");
            //}


            //Point p1 = new Point();
            //Point p2 = new Point();


            //Console.WriteLine("Enter X for point 1:");
            //p1.X = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Y for point 1:");

            //p1.Y = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter X for point 2:");
            //p2.X = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Y for point 2:");
            //p2.Y = double.Parse(Console.ReadLine());

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"Distance is {distance}");
        }
    }
}
