# Cpp2IL Android

Aplicação Android em português para analisar jogos Unity que utilizam IL2CPP, baseada no motor open-source [Cpp2IL](https://github.com/SamboyCoding/Cpp2IL).

> **Estado atual:** início da adaptação. Este repositório ainda não contém o motor Cpp2IL integrado nem uma versão APK funcional. A interface e a integração serão desenvolvidas por etapas, com testes reais em Android.

## Objetivo

Criar uma aplicação Android que permita selecionar um APK ou os ficheiros necessários de um jogo e executar a análise IL2CPP, apresentando e exportando os resultados.

## Funcionalidades pretendidas

- Seleção de APK e de ficheiros separados (global-metadata.dat e biblioteca nativa).
- Identificação da arquitetura e preparação dos ficheiros de entrada.
- Leitura e análise dos metadados IL2CPP.
- Análise da biblioteca nativa correspondente.
- Recuperação de assemblies e informação de tipos/métodos, conforme suportado pelo motor.
- Escolha dos formatos/processadores de saída que forem compatíveis.
- Visualização dos registos, erros e progresso.
- Exportação dos resultados para uma pasta escolhida pelo utilizador.
- Interface e mensagens em português.

A disponibilidade de cada saída dependerá da versão do Cpp2IL e das limitações do Android.

## Plano de desenvolvimento

1. **Base Android:** criar o projeto, interface em português e seleção segura de ficheiros.
2. **Motor:** estudar a versão upstream e integrar as bibliotecas necessárias, resolvendo dependências incompatíveis com Android.
3. **Análise:** executar o pipeline real de análise IL2CPP e apresentar os resultados.
4. **Exportação:** permitir guardar os resultados e relatórios.
5. **Testes:** validar em dispositivos Android e com amostras de teste autorizadas.

## Requisitos e limitações

- O projeto não promete compatibilidade com todos os jogos Unity.
- O suporte depende da versão do Unity/IL2CPP, dos metadados, da arquitetura e das capacidades do motor.
- O Cpp2IL original foi desenvolvido como ferramenta .NET para ambientes desktop. A execução em Android exige adaptação e testes; não basta copiar o executável desktop.
- Esta ferramenta destina-se à análise de ficheiros que o utilizador tem autorização para examinar. Não remove proteções nem contorna sistemas de acesso.

## Projeto de referência e créditos

O motor de referência é [Cpp2IL, de SamboyCoding](https://github.com/SamboyCoding/Cpp2IL). A implementação original e as suas dependências mantêm os respetivos autores, avisos e licenças. Antes de redistribuir qualquer biblioteca, serão verificadas as licenças de cada componente.

Este repositório é um projeto de adaptação para Android e não é uma versão oficial do Cpp2IL.