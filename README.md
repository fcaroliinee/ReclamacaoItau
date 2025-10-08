Classificador de Reclamações – Case Itau
Este projeto, desenvolvido em C#, implementa uma classificação automática de reclamações baseada em palavras-chave, desenvolvido como desafio de lógica de programação.

Funcionalidades:
Recebe um texto de reclamação e retorna uma lista de categorias correspondentes.
Suporta remoção de acentos, garantindo que palavras como “cobrança” sejam identificadas corretamente.

Possui duas abordagens de classificação:
LINQ – utiliza expressões funcionais para filtrar categorias.
Foreach – abordagem imperativa tradicional.
Deixei com as duas abordagens para mostrar diferentes formas de implementar a mesma lógica, mostrando clareza e flexibilidade na solução.
Retorna "Nenhuma palavra encontrada" caso não haja correspondência de palavras-chave

Arquitetura:
O projeto segue o padrão hexagonal, mas como se trata apenas de um desafio de lógica, não foram implementados controllers ou integração com banco de dados.
API/Request e Response – ReclamacaoRequest e ReclamacaoResponse.
Application/Services – ClassificadorService, responsável pela lógica de classificação.
Application/Helpers – StringHelper para normalização de texto (remoção de acentos).

Testes:
Foi utilizado o xUnit para testes unitários.
Cobrem cenários como: palavras-chave presentes, textoss sem correspondência e textos nulos ou vazios.
