/* Atividade 4 — Média de notas
Crie um array para 4 notas (digitado pelo usuário) e calcule a média final 

int[] notas = new int[5];

int media = 0;
int soma = 0;

for (int x = 0; x < 5; x++)
{
    Console.WriteLine($"digite o {x + 1}º nota: ");
    notas[x] = int.Parse(Console.ReadLine()!);

    Console.WriteLine($"O {x + 1}º nota é {notas[x]}");

    soma = soma + notas[x];
    media = soma / 4;

    Console.WriteLine($"Soma: {soma}");

}
*/
