
Console.Write("Введите четырёхзначное число: ");
double a = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите цифру b: ");
//double b = Convert.ToDouble(Console.ReadLine());

double i;
i = a / 1000;
double r;
r = a / 100;
double o;
o = r % 10;
double y;
y = a / 10;
double j;
j = y % 10;
double p;
p = a % 10;

if (i == p & o == j)
{
    Console.WriteLine($"Число симметричное.");
}
else
{
    Console.WriteLine($"Ничто.");
}