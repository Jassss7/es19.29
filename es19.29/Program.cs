// See https://aka.ms/new-console-template for more information
using System;
using System.Collections;

ArrayList voti = new ArrayList();
string v = "O";
float n;
while (v != "")
{
    Console.WriteLine("INSERISCI");
    v = Console.ReadLine();


    if (float.TryParse(v, out n))
    {
        voti.Add(n);
    }
    else
    {
        Console.WriteLine("error");
    }

}
foreach (float voto in voti)
{
    Console.WriteLine($"{voto}");
}
float somma = 0;
foreach (float vot in voti)
{
    somma += vot;
}
float media = somma / (float)voti.Count;
Console.WriteLine($"{media}");
float vo = (float)voti[0];
int check = 0;
for (int i = 0; i < voti.Count; i++)
{

    if (vo < (float)voti[i])
    {
        vo = (float)voti[i];
        check = i;

    }
}

Console.WriteLine($"{vo},{check + 1}");
