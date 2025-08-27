# 👩‍💼 Abstração em C# - Funcionários e Bônus

Este repositório demonstra o conceito de **abstração** na Programação Orientada a Objetos (POO) com C#.  
O exercício simula um sistema de funcionários, onde diferentes cargos (como `Gerente` e `Programador`) têm cálculos de bônus distintos, mas compartilham estrutura comum.

---

## ✅ O que foi praticado

| Conceito POO       | Onde aparece                                                                 |
|--------------------|------------------------------------------------------------------------------|
| **Abstração**      | Classe `Funcionario` é abstrata, define o modelo comum para os cargos        |
| **Herança**        | `Gerente` e `Programador` herdam de `Funcionario`                            |
| **Polimorfismo**   | Cada cargo implementa `CalcularBonus()` do seu jeito                         |
| **Encapsulamento** | Uso de propriedades com `get` e `set`                                        |
| **Instanciação**   | Objetos criados com `new Gerente()` e `new Programador()`     

---

## 🔍 Explicando de forma simples

- A **classe abstrata** `Funcionario` é como um molde para outros tipos de funcionário.

- Cada tipo (`Gerente`, `Programador`) **herda** esse molde e implementa o seu próprio cálculo de bônus.

- O método `MostrarDados()` mostra as informações e usa **polimorfismo** para calcular o bônus corretamente, de acordo com o tipo real do objeto.