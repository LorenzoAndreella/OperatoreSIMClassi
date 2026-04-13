using OperatoreSIM;

SIM sim = new SIM(0,0);
sim.InserimentoProprietario();

for (int i = 0;i<3; i++)
{
    Console.WriteLine("Inserisci telefonata");
    sim.InserimentoTelefonata();
}

Console.WriteLine("Info SIM:");
Console.WriteLine(sim.Info());

Console.WriteLine("Ricerca numero chiamate specifiche verso un numero");
Console.WriteLine("Numero totale di telefonate: " + sim.NumeroTelefonateSpecifiche());


