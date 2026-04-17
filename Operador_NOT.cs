// 1. Começamos com o som ligado
bool somLigado = true;

//2. Usamos o ! para dizer que o novo estado é o CONTRÁRIO do atual
bool mudo = !somLigado;

Console.WriteLine("O som está ligado?" + somLigado);// True
Console.WriteLine("O botão Mute está ativo? " + mudo);// False