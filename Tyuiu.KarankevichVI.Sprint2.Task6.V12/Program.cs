using Tyuiu.KarankevichVI.Sprint2.Task6.V12.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #2 | Выполнил: Каранкевич В. И. | ИСПб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #2                                                               *");
Console.WriteLine("* Тема: Получение результата из switch                                    *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #12                                                             *");
Console.WriteLine("* Выполнил: Каранкевич В. И. | ИСПб-26-1                                  *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дата некоторого дня характеризуется тремя натуральными числами: g (год),*");
Console.WriteLine("* m (порядковый номер месяца) и n (число). По заданным g, n и m определить*");
Console.WriteLine("* дату предыдущего дня. Заданный год является високосным.                 *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Введите год (g): ");
int g = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Введите номер месяца (m): ");
int m = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Введите число (n): ");
int n = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

if (m < 1 || m > 12 || n < 1 || n > 31)
{
    Console.WriteLine("Введены неверные данные!");
}
else
{
    Console.WriteLine("Дата предыдущего дня: " + ds.FindDateOfPreviousDay(g, m, n));
}

Console.ReadKey();