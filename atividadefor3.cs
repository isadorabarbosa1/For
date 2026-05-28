/* Atividade 3 — Soma dos números
Crie um array para 5 números inteiros (digitados pelo usuário) e calcule a soma de todos os valores 

int[] numeros = new int[5];
int soma = 0;
for (int x = 0; x < 5; x++)
{
    Console.WriteLine($"digite o {x + 1}º numero: ");
    numeros[x] = int.Parse(Console.ReadLine()!);

    Console.WriteLine($"O {x + 1}º numero é {numeros[x]}");

    soma += numeros[x];

    Console.WriteLine($"Soma: {soma}");

}
*/
