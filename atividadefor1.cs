/* Atividade 1 — Lista de nomes Crie um array para 5 nomes de alunos (digitados pelo usuário) e exiba todos usando for 

string[] alunos = new string[5];
for (int x = 0; x < 5; x++)
{
    Console.WriteLine($"digite o {x + 1}º aluno: ");
    alunos[x] = Console.ReadLine()!;
}
for (int x = 0; x < 5; x++)
{
    Console.WriteLine($"O {x + 1}º aluno é {alunos[x]}");
}
*/