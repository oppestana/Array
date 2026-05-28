/*

Console.Clear();
int[] numeros = [1, 2, 3, 4, 5];
int vSup;
for (int i = 0; i <5; i++)
{
    Console.Write($"Digite o {i + 1}º numero: ");
    numeros[i] = int.Parse(Console.ReadLine()!);
}

for(int verificar = 0; verificar < 5; verificar++)
{
    for(int organizar = 0; organizar < 4; organizar++)
    {
        if(numeros[organizar] > numeros[organizar + 1])
        {
            vSup = numeros[organizar + 1];
            numeros[organizar + 1] = numeros[organizar];
            numeros[organizar] = vSup;
        }
    }
}
for (int listar = 0; listar < 5; listar++)
{ 
    Console.WriteLine(numeros[listar]);
} 

*/