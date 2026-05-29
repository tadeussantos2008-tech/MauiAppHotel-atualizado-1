# MauiAppHotel-atualizado-1
# MauiAppHotel — Agenda 14

Continuação do App Hotel com aplicação de **Programação Orientada a Objetos (POO)** e design personalizado.

Curso Técnico em Desenvolvimento de Sistemas  
Centro Paula Souza — ETEC — GEEaD 2026  
Desenvolvedor: **Tadeu Souza Santos**

---

## Novidades da Agenda 14

### Classes criadas com POO

| Classe | Responsabilidade |
|---|---|
| `Suite.cs` | Modelo de acomodação com encapsulamento, get/set e método `CalcularTotal()` |
| `Hospede.cs` | Modelo do hóspede com validações nos setters |
| `Reserva.cs` | Composição de `Hospede` + `Suite` + datas; propriedades calculadas |

### Conceitos de POO aplicados

- **Encapsulamento** — atributos `private` com acesso via propriedades `public`
- **get / set personalizados** — com validações (preço > 0, idade >= 0 etc.)
- **Construtores** — inicialização controlada dos objetos
- **Composição** — `Reserva` é composta por `Hospede` e `Suite`
- **List\<Suite\>** — array de objetos dinâmico carregado no Picker
- **Método de objeto** — `Suite.CalcularTotal(diarias)` encapsula a regra de negócio

### Melhorias de design

- Paleta de cores azul marinha (`#1B3A6B`) e azul claro (`#F0F4FF`)
- Cards com bordas arredondadas e sombra suave
- Cabeçalho estilizado em todas as telas
- Total da estadia exibido em tempo real na tela principal
- Validação de capacidade da suite por número de hóspedes

---

## Estrutura do projeto

```
MauiAppHotel/
├── Suite.cs                # Classe POO — acomodação
├── Hospede.cs              # Classe POO — hóspede
├── Reserva.cs              # Classe POO — composição
├── MainPage.xaml           # Tela principal
├── MainPage.xaml.cs        # Lógica com List<Suite>
├── ConfirmacaoPage.xaml    # Tela de confirmação
├── ConfirmacaoPage.xaml.cs # Usa BindingContext + objetos POO
├── SobrePage.xaml          # Tela Sobre
├── SobrePage.xaml.cs
├── AppShell.xaml
├── AppShell.xaml.cs
└── README.md
```
