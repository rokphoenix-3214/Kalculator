Console.Write("Введите первое число: ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите операцию (+, -, *, /): ");
string op = Console.ReadLine();

Console.Write("Введите второе число: ");
double num2 = Convert.ToDouble(Console.ReadLine());

if (op == "+")
{
    Console.WriteLine($"Сумма: {num1 + num2}");
}
else if (op == "-")
{
    Console.WriteLine($"Разность: {num1 - num2}");
}
else if (op == "*")
{
    Console.WriteLine($"Произведение: {num1 * num2}");
}
else if (op == "/")
{
    if (num2 == 0)
    {
        Console.WriteLine("Ошибка: Деление на ноль невозможно!");
    }
    else
    {
        Console.WriteLine($"Частное: {num1 / num2}");
    }
}
else
{
    Console.WriteLine("Ошибка: Неверная операция!");
}