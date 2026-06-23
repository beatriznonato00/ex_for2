int TotalVendas = 0, faturamentoTotal = 0, maiorVenda =0;
Console.WriteLine("Qual foi o total de vendas?: ");
faturamentoTotal = int.Parse(Console.ReadLine());
for (int i =1; i <=5; i++)
{
    if (faturamentoTotal > maiorVenda)
    { 
        faturamentoTotal++;
        TotalVendas += faturamentoTotal;
    }
}
Console.WriteLine($"Venda Atual: {faturamentoTotal}");