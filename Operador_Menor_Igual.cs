Console.Write("Peso total do elevador: ");
double peso = double.Parse(Console.ReadLine());
bool pesoPermitido = (peso <= 500);
Console.WriteLine("O peso está dentro do limite? " + pesoPermitido);
