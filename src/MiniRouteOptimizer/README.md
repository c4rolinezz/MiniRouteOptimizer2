# MiniRouteOptimizer

## Descrição

O **MiniRouteOptimizer** é um projeto desenvolvido em .NET que simula uma pequena cidade representada por um grafo direcionado. O objetivo é encontrar a rota de menor custo entre dois pontos utilizando o algoritmo
de Dijkstra, além de ordenar diferentes rotas considerando o custo total e critérios de desempate.

Este projeto foi desenvolvido como atividade prática da disciplina de **Códigos de Alta Performance (Estrutura de Dados)**.

## Funcionalidades

* Cadastro de conexões entre pontos da cidade.
* Consulta dos vizinhos de cada ponto do grafo.
* Cálculo do menor caminho entre origem e destino.
* Tratamento de rotas inexistentes.
* Ordenação de rotas pelo menor custo total.
* Critério de desempate utilizando a menor quantidade de paradas.

## Tecnologias utilizadas

* .NET 8
* C#
* xUnit (testes automatizados)

## Estrutura do projeto

```text
MiniRouteOptimizer
│
├── src
│   └── MiniRouteOptimizer
│
└── tests
    └── MiniRouteOptimizer.Tests
```

## Como executar o projeto

1. Clone o repositório:

```bash
git clone <URL_DO_REPOSITORIO>
```

2. Acesse a pasta do projeto:

```bash
cd MiniRouteOptimizer
```

3. Execute o projeto:

```bash
dotnet run --project src/MiniRouteOptimizer
```

## Executando os testes

Na pasta raiz do projeto execute:

```bash
dotnet test
```

Todos os testes automatizados devem ser executados com sucesso.

## Conceitos aplicados

Durante o desenvolvimento foram utilizados os seguintes conceitos estudados na disciplina:

* Grafos representados por listas de adjacência.
* Algoritmo de Dijkstra para cálculo do menor caminho.
* Fila de prioridade (PriorityQueue).
* Ordenação utilizando LINQ (`OrderBy` e `ThenBy`).
* Estruturas de dados como dicionários e listas.

## Autor

Ana Caroline Martins Pereira
