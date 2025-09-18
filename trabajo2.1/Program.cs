using System;
using Intro;

Calculadora calc = new Calculadora();

Console.WriteLine("elige la operacion:");
Console.WriteLine("1. suma");
Console.WriteLine("2. resta");
Console.WriteLine("3. multiplicación");
Console.WriteLine("4. división");
Console.Write("ingresa una opcion: ");
int opcion = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("ingrese el numero 1:");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ingrese el numero 2:");
int num2 = Convert.ToInt32(Console.ReadLine());

double totalsuma = 0;

switch (opcion)
{
    case 1:
        totalsuma = calc.Suma(num1, num2);
        Console.WriteLine($"el total de la suma es: {totalsuma}");
        break;
    case 2:
        totalsuma = calc.Resta(num1, num2);
        Console.WriteLine($"el total de la resta es: {totalsuma}");
        break;
    case 3:
        totalsuma = calc.Multiplicar(num1, num2);
        Console.WriteLine($"el total de la multiplicacion es: {totalsuma}");
        break;
    case 4:
        totalsuma = calc.Dividir(num1, num2);
        Console.WriteLine($"el total de la division es: {totalsuma}");
        break;
}
