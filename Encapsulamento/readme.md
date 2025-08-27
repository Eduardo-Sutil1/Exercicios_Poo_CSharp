# 🔐 Encapsulamento Simples em C#

Este projeto é um exercício básico de Programação Orientada a Objetos (POO) usando C#, com foco no conceito de **encapsulamento**.  
A ideia é mostrar como proteger dados internos da classe e controlar seu acesso por meio de propriedades (`get` e `set`).

---

## 📘 O que foi aprendido

### ✅ Conceito de Encapsulamento

- Encapsulamento é o ato de **esconder os detalhes internos de uma classe**, permitindo o acesso aos seus dados apenas por meio de métodos ou propriedades controladas.
- Isso protege os dados e permite aplicar regras antes de modificá-los.


## 📌 Explicações importantes

| Palavra-chave | Função                                                                 |
|---------------|------------------------------------------------------------------------|
| `get`         | Usado para **ler** o valor do campo privado (`preco`) e retorná-lo.   |
| `set`         | Usado para **atribuir** um novo valor ao campo, com possibilidade de validação. |
| `value`       | Representa o valor que está sendo passado para a propriedade no momento da atribuição. |
| `return`      | Palavra usada no `get` para **devolver** o valor do campo privado.     |



## 🧠 O que esse exercício demonstra

| Conceito       | Descrição                                                                 |
|----------------|---------------------------------------------------------------------------|
| **Encapsulamento** | Proteção dos dados internos da classe (`preco` como `private`)            |
| **get**            | Retorna o valor armazenado no campo privado                               |
| **set**            | Permite atribuir um valor ao campo, com validação                         |
| **value**          | Representa o valor que está sendo passado para o `set`                    |
| **return**         | Retorna o valor do campo ao chamar o `get`                                |
