int  votosSim =0, votosNao =0, abstencoes=0, voto = 0;

for (int i = 0; i <= 5; i++)
{
    Console.WriteLine("Digite o seu voto: ");
    voto = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite o seu voto novamente: ");
    votosNao = int.Parse(Console.ReadLine());


    if (voto == 1)
    {
        votosSim++;
    }
    if (voto== 2)
    {
        votosNao++;
    }
    else
    {
        abstencoes++;   
    }
}
Console.WriteLine($"Voto sim: {voto}" + voto);
Console.WriteLine($"voto nao: {votosNao}" + votosNao);
if (voto >= 8)
{
    Console.WriteLine("Aprovado");
}
else
{
    Console.WriteLine("Reprovado");
}