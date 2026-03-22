# 🎲 Jogo de Corrida dos Dados

![Demonstração do jogo](https://i.imgur.com/gTTgZTo.gif)

Um jogo de corrida em console desenvolvido em C#, onde jogadores (humanos e CPUs) competem avançando em uma pista ao rolar dados. O primeiro a alcançar ou ultrapassar a linha de chegada vence.

---

## 🚀 Funcionalidades

- Suporte a múltiplos jogadores (humanos e CPUs)
- Sistema de turnos com rolagem de dado (1 a 6)
- Turnos extras ao obter o valor 6
- Eventos especiais distribuídos aleatoriamente na pista
- Sistema de pontuação com multiplicador baseado na liderança
- Interface em console com elementos visuais

---

## ⚡ Eventos

- **Avanço Extra**: +3 casas  
- **Recuo**: -2 casas  
- **Casa da Sorte**:
  - Opção segura: +1 casa  
  - Opção de risco: valor aleatório entre -6 e +6  

---

## 🎮 Modos de Corrida

- Curta (10)
- Padrão (30)
- Longa (60)
- Maratona (100)

---

## 🧠 Pontuação

A pontuação é baseada no progresso realizado a cada turno.  
Jogadores que terminam o turno na liderança recebem aumento no multiplicador, o que amplifica os pontos obtidos.

---

## 🛠 Tecnologias

- C#
- .NET 10.0
---

## ▶️ Como compilar e executar

### Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/) instalado (versão 10 ou superior recomendada)

### Executar o projeto

No diretório do projeto, execute:

```bash
dotnet run