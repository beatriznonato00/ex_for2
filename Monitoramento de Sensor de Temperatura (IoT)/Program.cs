double temperatura, maiorTemperatura=0, menorTemperatura=0;
Console.WriteLine("Digite a temperatura:");
temperatura = double.Parse(Console.ReadLine());
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Digite a temperatura: ");
    temperatura= double.Parse(Console.ReadLine());

    if (temperatura > maiorTemperatura)
    {
        maiorTemperatura = temperatura;

    }    if (temperatura < menorTemperatura)
    
        menorTemperatura = temperatura;
    }
Console.WriteLine($"A menor temperatura foi :{menorTemperatura} ");
Console.WriteLine($"A maior temperatura atingida foi de: {maiorTemperatura}");