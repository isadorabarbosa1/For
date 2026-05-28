/* Atividade 5 — Maior número
Crie um array para 5 números (digitado pelo usuário) e mostre qual é o maior valor digitado 

int[] numeros = new int[5];
int maior = 0;
for (int x = 0; x < 5; x++)
{
    Console.Write($"digite o {x + 1}º numero ");
    numeros[x] = int.Parse(Console.ReadLine()!);
}
for (int x = 0; x < 5; x++)

{
    if (numeros[x] > maior)
    {
        maior = numeros[x];
    }

}
Console.WriteLine($"O maior numero é {maior}");
*/