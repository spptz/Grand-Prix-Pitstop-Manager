<p align="center">
  <img src="assets/banner.svg" alt="Grand Prix PitStop Manager: simulação de estratégia de corrida em C# e .NET" width="100%">
</p>

# 🏎️ Grand Prix PitStop Manager

![C#](https://img.shields.io/badge/C%23-12-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Console App](https://img.shields.io/badge/Console_App-1b1b22?style=for-the-badge&logo=windowsterminal&logoColor=white)

## 📌 Sobre o projeto

Simulação, no console, da estratégia de pit stop de uma corrida de Fórmula 1. A cada volta o sistema mostra a telemetria do carro (pneu, desgaste e combustível) e um "engenheiro de pista" decide o momento certo de chamar o piloto para o box.

O foco do projeto é aplicar **Programação Orientada a Objetos em C#**: entidades, regras de negócio e tipos ficam separados em camadas, cada uma com uma única responsabilidade.

## 🚀 Funcionalidades

- **Telemetria volta a volta:** composto do pneu, desgaste acumulado e combustível restante a cada volta.
- **Sugestão automática de pit stop:** o engenheiro chama o box quando o pneu ou o combustível passam do limite.
- **Simulação da parada:** troca de pneus, reabastecimento e tempo de parada com variação aleatória.
- **Três compostos de pneu:** macio, médio e duro, cada um com uma taxa de desgaste diferente.
- **Saída colorida no console:** alertas, paradas e bandeirada em cores diferentes.

## 🧮 Como a estratégia funciona

**Desgaste do pneu.** Cada composto desgasta em um ritmo diferente:

```
desgaste = voltas no pneu × (4 − valor do composto)
```

| Composto | Valor no enum | Desgaste por volta |
|---|:---:|:---:|
| Macio | 1 | 3% |
| Médio | 2 | 2% |
| Duro  | 3 | 1% |

**Combustível.** O carro larga com 100 L e consome 3,5 L por volta.

**Quando ir para o box.** O engenheiro chama a parada quando **o desgaste passa de 70%** ou **o combustível fica abaixo de 10 L**.

**Tempo de parada.** Um tempo fixo de 2 s mais uma variação aleatória de até 1,5 s, que representa o fator humano da equipe:

$$T_{parada} = 2 + r, \quad r \in [0;\ 1{,}5)$$

Na simulação padrão (25 voltas, largando com pneus macios), o desgaste chega a 72% na volta 24. O piloto vai para o box, volta com pneus duros e termina a prova.

## 🖥️ Exemplo de saída

```text
====================================================
🏎️ BEM-VINDO AO GRAND PRIX PITSTOP MANAGER 🏎️
====================================================

🏁 Volta 1/25 | Pneu: Macio | Desgaste: 3,0% | Combustível: 96,5L
🏁 Volta 2/25 | Pneu: Macio | Desgaste: 6,0% | Combustível: 93,0L
...
🏁 Volta 23/25 | Pneu: Macio | Desgaste: 69,0% | Combustível: 19,5L
🏁 Volta 24/25 | Pneu: Macio | Desgaste: 72,0% | Combustível: 16,0L

⚠️ [ENGENHEIRO]: Lucas, o desgaste está alto! BOX, BOX, BOX!
✅ Pit Stop finalizado em 2,347s. Retornando com pneus DUROS.
----------------------------------------------------

🏁 Volta 25/25 | Pneu: Duro | Desgaste: 1,0% | Combustível: 96,5L

🏆 BANDEIRA QUADRICULADA! Parabéns, Lucas Erick, excelente estratégia!
```

O tempo do pit stop muda a cada execução.

## 📂 Estrutura do projeto

```
Grand Prix Pitstop Manager/
├── Enums/
│   └── CompostoPneu.cs        # Compostos de pneu: Macio, Medio e Duro
├── Models/
│   └── Carro.cs               # Estado do carro e cálculo de desgaste
├── Services/
│   └── PitStopManager.cs      # Regra de parada e simulação do pit stop
├── Program.cs                 # Loop da corrida e saída no console
└── GrandPrixPitstopManager.csproj
```

## ▶️ Como executar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/spptz/Grand-Prix-Pitstop-Manager.git
cd "Grand-Prix-Pitstop-Manager/Grand Prix Pitstop Manager"
dotnet run
```

## 🛠️ Tecnologias

- **C# 12** e **.NET 8**
- **Programação Orientada a Objetos** (Models, Services e Enums)
- **Aplicação de console** com saída colorida

## 👨‍💻 Autor

**Lucas Erick**

- 🎓 Estudante de Engenharia de Software na PUC Minas
- 💻 Desenvolvedor focado em C#, Java e .NET
- 🏁 Entusiasta de Fórmula 1 e inovação tecnológica

[Portfólio](https://spptz.github.io/lucaserick.github.io/) · [GitHub](https://github.com/spptz)
