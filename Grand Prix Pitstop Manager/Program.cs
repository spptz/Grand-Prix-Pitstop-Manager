using System;
using GrandPrixManager.Models;
using GrandPrixManager.Services;
using GrandPrixManager.Enums;

// Configurações iniciais da corrida
Console.OutputEncoding = System.Text.Encoding.UTF8; // Exibe os emojis corretamente no console do Windows
Console.Title = "Grand Prix PitStop Manager - Simulação";
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("====================================================");
Console.WriteLine("🏎️ BEM-VINDO AO GRAND PRIX PITSTOP MANAGER 🏎️");
Console.WriteLine("====================================================\n");
Console.ResetColor();

// Instanciando o carro do piloto (utilizando seu nome como no resumo)
var meuCarro = new Carro("Lucas Erick", CompostoPneu.Macio);
var pitService = new PitStopManager();

int totalVoltas = 25;
bool corridaFinalizada = false;

for (int volta = 1; volta <= totalVoltas; volta++)
{
    // Simulação de telemetria da volta
    meuCarro.VoltasNoPneu++;
    meuCarro.CombustivelRestante -= 3.5; // Consumo por volta

    double desgasteAtual = meuCarro.CalcularDesgaste();
    
    Console.WriteLine($"🏁 Volta {volta}/{totalVoltas} | Pneu: {meuCarro.PneuAtual} | Desgaste: {desgasteAtual:F1}% | Combustível: {meuCarro.CombustivelRestante:F1}L");

    // Lógica do Engenheiro de Pista (Sugerir Parada)
    if (pitService.SugerirParada(meuCarro))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n⚠️ [ENGENHEIRO]: Lucas, o desgaste está alto! BOX, BOX, BOX!");
        
        // Simula a troca para pneus Duros para ir até o fim
        double tempoGasto = pitService.RealizarParada(meuCarro, CompostoPneu.Duro);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Pit Stop finalizado em {tempoGasto}s. Retornando com pneus DUROS.");
        Console.ResetColor();
        Console.WriteLine("----------------------------------------------------\n");
    }

    // Delay opcional para simular a corrida em "tempo real"
    System.Threading.Thread.Sleep(500);

    if (meuCarro.CombustivelRestante <= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n❌ FIM DE PROVA: Pane seca! Faltou cálculo na estratégia.");
        corridaFinalizada = true;
        break;
    }
}

if (!corridaFinalizada)
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\n🏆 BANDEIRA QUADRICULADA! Parabéns, Lucas Erick, excelente estratégia!");
    Console.ResetColor();
}

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();