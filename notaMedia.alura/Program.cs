// See https://aka.ms/new-console-template for more information
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Write("Desafio ");
Console.WriteLine("𝔸𝕝𝕦𝕣𝕒\n");
Console.WriteLine("Criar uma variável chamada notaMedia e atribua um valor inteiro a ela. Caso seu valor seja");
Console.WriteLine("maior ou igual a 5, escreva na tela:Nota suficiente para aprovação.\n");

Console.WriteLine("Resposta do Desafio Alura:");

int notaMedia = 5;
if (notaMedia <= 5) 
{
    Console.WriteLine("Nota suficiente para Aprovação");
}
else
{
    Console.WriteLine("Reprovação");
}
