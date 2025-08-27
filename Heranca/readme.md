# 🧬 Herança em C# — Exercício Prático

Este projeto é parte da minha jornada de estudos em **Programação Orientada a Objetos (POO) com C#**, com foco no pilar da **Herança**.  
O objetivo foi entender e aplicar o conceito de **reutilização de código entre classes relacionadas**, usando herança de forma clara e prática.

---

## 🎯 Objetivo do Exercício

- Demonstrar como uma **classe base** pode fornecer atributos e comportamentos comuns.
- Criar **classes derivadas** que herdam e reutilizam o que foi definido na classe mãe.
- Evitar repetição de código, favorecendo a **manutenção e reutilização**.

---

## 🧠 O que é Herança?

> Herança é um dos pilares da POO que permite que uma classe (chamada de **classe derivada** ou **subclasse**) herde membros (atributos e métodos) de outra classe (chamada de **classe base** ou **superclasse**).

Isso promove:
- Reutilização de código
- Organização lógica entre tipos de objetos
- Especialização de comportamentos

---

## ✅ O que foi aprendido

| Conceito                | Aplicação prática                                                                 |
|-------------------------|-----------------------------------------------------------------------------------|
| **Classe base**         | `Animal` define comportamentos e atributos genéricos para todos os animais       |
| **Classes derivadas**   | `Gato` e `Cachorro` herdam de `Animal` e adicionam comportamentos específicos     |
| **Reutilização de código** | Métodos como `Comer()` são definidos em `Animal` e reutilizados em `Gato` e `Cachorro` |
| **Organização lógica**  | `Gato` e `Cachorro` **são tipos de** `Animal`, o que representa uma hierarquia natural |