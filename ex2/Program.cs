double saldo= 0;
Console.WriteLine("Qual o valor do seu saldo? ");
saldo = double.Parse(Console.ReadLine());

for(int mes = 1; mes <=12; mes++)
{
    saldo = saldo * 1.006;
    Console.WriteLine(saldo);
    Console.WriteLine($"Mes atual:{mes}.");

}