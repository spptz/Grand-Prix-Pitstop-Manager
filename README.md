## 🏎️ Grand Prix PitStop Manager

O Grand Prix PitStop Manager é um sistema de simulação de telemetria e gerenciamento de boxes para Fórmula 1. O projeto foca na aplicação de princípios de Programação Orientada a Objetos (POO) em C# para resolver desafios de logística e tomada de decisão em tempo real.

## 🎯 Objetivo do Projeto

Demonstrar o uso de algoritmos para predição de desgaste de componentes e otimização de estratégia de corrida. Assim como no projeto LabPath desenvolvido para a Sotreq, este sistema busca a eficiência máxima através do processamento inteligente de dados.

## 🚀 Funcionalidades

- Gestão de Telemetria: Monitoramento constante do consumo de combustível e desgaste de pneus (Macio, Médio e Duro).
- Algoritmo de Estratégia: Sugestão automática de parada (Box) baseada em cálculos de performance.
- Simulação de Pit Stop: Cálculo de tempo de parada utilizando a fórmula:

$$T_{stop} = T_{fixo} + T_{erro\_humano}$$

- Histórico de Corrida: Feedback detalhado volta a volta no console.

## 🛠️ Tecnologias Utilizadas

- Linguagem: C# 12
- Framework: .NET 8 SDK
- Paradigma: Programação Orientada a Objetos (POO)

## 📂 Arquitetura do Sistema

O projeto segue o princípio de responsabilidade única, com arquivos separados para melhor manutenção:

- Models: Representação das entidades (Carro.cs).
- Services: Lógica de negócio e cálculos de telemetria (PitStopManager.cs).
- Enums: Definições de tipos e constantes (CompostoPneu.cs).

## 👨‍💻 Sobre o Autor

Lucas Erick

- 🎓 Estudante de Engenharia de Software na PUC Minas.
- 💻 Desenvolvedor focado em C#, Java e .NET.
- 🏁 Entusiasta de Fórmula 1 e inovação tecnológica.

## 🏁 Como executar
- Certifique-se de ter o .NET 8 SDK instalado.
- Clone o repositório.
- Navegue até a pasta raiz e execute:dotnet run
