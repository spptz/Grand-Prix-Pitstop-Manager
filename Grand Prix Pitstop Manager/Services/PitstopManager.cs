using GrandPrixManager.Models;
using GrandPrixManager.Enums;

namespace GrandPrixManager.Services;

public class PitStopManager
{
    private Random _random = new Random();

    public bool SugerirParada(Carro carro) => carro.CalcularDesgaste() > 70 || carro.CombustivelRestante < 10;

    public double RealizarParada(Carro carro, CompostoPneu novoPneu)
    {
        double tempoGasto = 2.0 + (_random.NextDouble() * 1.5);
        carro.PneuAtual = novoPneu;
        carro.VoltasNoPneu = 0;
        carro.CombustivelRestante = 100.0;
        return Math.Round(tempoGasto, 3);
    }
}