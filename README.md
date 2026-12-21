<p align="center">
  <img src="assets/banner.svg" alt="Grand Prix PitStop Manager: race strategy simulation in C# and .NET" width="100%">
</p>

# 🏎️ Grand Prix PitStop Manager

![C#](https://img.shields.io/badge/C%23-12-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Console App](https://img.shields.io/badge/Console_App-1b1b22?style=for-the-badge&logo=windowsterminal&logoColor=white)

## 📌 About the Project

A console simulation of pit stop strategy in a Formula 1 race. Every lap, the system shows the car's telemetry (tire compound, tire wear and fuel), and a "race engineer" decides the right moment to call the driver into the pits.

The goal of the project is to apply **Object-Oriented Programming in C#**: entities, business rules and types live in separate layers, each with a single responsibility.

## 🚀 Features

- **Lap-by-lap telemetry:** tire compound, accumulated wear and remaining fuel on every lap.
- **Automatic pit stop call:** the engineer calls the driver in when tire wear or fuel crosses a limit.
- **Pit stop simulation:** tire change, refueling and a stop time with random variation.
- **Three tire compounds:** soft, medium and hard, each with its own wear rate.
- **Colored console output:** warnings, pit stops and the checkered flag each get their own color.

## 🧮 How the Strategy Works

**Tire wear.** Each compound wears at a different rate:

```
wear = laps on the tire × (4 − compound value)
```

| Compound | Enum value | Wear per lap |
|---|:---:|:---:|
| Soft (`Macio`)   | 1 | 3% |
| Medium (`Medio`) | 2 | 2% |
| Hard (`Duro`)    | 3 | 1% |

**Fuel.** The car starts with 100 L and burns 3.5 L per lap.

**When to pit.** The engineer calls the stop when **tire wear goes above 70%** or **fuel drops below 10 L**.

**Pit stop time.** A fixed 2 s plus a random delay of up to 1.5 s, representing the human factor of the pit crew:

$$T_{stop} = 2 + r, \quad r \in [0,\ 1.5)$$

In the default race (25 laps, starting on soft tires), wear reaches 72% on lap 24. The driver pits, comes back out on hard tires and finishes the race.

## 🖥️ Sample Output

The console output is in Portuguese:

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

The pit stop time changes on every run.

## 📂 Project Structure

```
Grand Prix Pitstop Manager/
├── Enums/
│   └── CompostoPneu.cs        # Tire compounds: Macio (soft), Medio (medium), Duro (hard)
├── Models/
│   └── Carro.cs               # Car state and tire wear calculation
├── Services/
│   └── PitStopManager.cs      # Pit call rule and pit stop simulation
├── Program.cs                 # Race loop and console output
└── GrandPrixPitstopManager.csproj
```

## ▶️ How to Run

**Prerequisite:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/spptz/Grand-Prix-Pitstop-Manager.git
cd "Grand-Prix-Pitstop-Manager/Grand Prix Pitstop Manager"
dotnet run
```

## 🛠️ Technologies

- **C# 12** and **.NET 8**
- **Object-Oriented Programming** (Models, Services and Enums)
- **Console application** with colored output

## 👨‍💻 Author

**Lucas Erick**

- 🎓 Software Engineering student at PUC Minas
- 💻 Developer focused on C#, Java and .NET
- 🏁 Formula 1 and tech innovation enthusiast

[Portfolio](https://spptz.github.io/lucaserick.github.io/) · [GitHub](https://github.com/spptz)
