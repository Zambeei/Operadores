Console.Write("Digite a senha: ");
int senha = int.Parse(Console.ReadLine());
bool acessoLivre = (senha != 1234);
Console.WriteLine($"A Senha é {senha} é diferente? {acessoLivre}");