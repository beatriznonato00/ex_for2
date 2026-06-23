double somaKwh = 0;
double consumo, mediaConsumo;
for (int mes = 1; mes <= 6; mes++)
{
    Console.Write("Digite o consumo do mês " + mes + "kWh: ");
    consumo = double.Parse(Console.ReadLine());

    somaKwh += consumo;
}

mediaConsumo = somaKwh / 6;

if (mediaConsumo > 300)
{
    Console.WriteLine("Média de consumo: " + mediaConsumo + " kWh");
    Console.WriteLine("Alto Consumo!");
}
else
{
    Console.WriteLine("Média de consumo: " + mediaConsumo + " kWh");
    Console.WriteLine("Consumo Normal.");
}
