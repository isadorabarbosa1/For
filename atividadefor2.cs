/* 
Atividade 2 — Lista de números
Crie um array para 6 números inteiros (digitados pelo usuário) e exiba todos usando for . 

int[] numeros = new int[6];
for (int x = 0; x < 6; x++)
{
    Console.WriteLine($"digite o {x + 1}º numero: ");
    numeros[x] = int.Parse(Console.ReadLine()!);
}
for (int x = 0; x < 5; x++)
{
    Console.WriteLine($"O {x + 1}º numero é {numeros[x]}");
}
*/