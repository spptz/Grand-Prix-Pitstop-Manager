using GrandPrixManager.Enums;

namespace GrandPrixManager.Models;

public class Carro
{
    public string Piloto { get; set; }
    public CompostoPneu PneuAtual { get; set; }
    public int VoltasNoPneu { get; set; }
    public double CombustivelRestante { get; set; }

    public Carro(string piloto, CompostoPneu pneuInicial)
    {
        Piloto = piloto;
        PneuAtual = pneuInicial;
        VoltasNoPneu = 0;
        CombustivelRestante = 100.0;
    }

    public double CalcularDesgaste() => VoltasNoPneu * (4 - (int)PneuAtual);
}