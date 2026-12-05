# Arquitetura inicial

Este documento define uma arquitetura de implementação. Não representa funcionalidades já concluídas.

## Componentes

### 1. Interface Android
- Ecrã inicial com seleção de APK ou ficheiros individuais.
- Ecrã de configuração da análise, com validação dos ficheiros.
- Ecrã de execução com progresso, mensagens e possibilidade de cancelar quando o motor permitir.
- Ecrã de resultados com navegação por ficheiros e exportação.
- Textos, erros e estados apresentados em português.

### 2. Entrada e preparação
- Usar o seletor de documentos do Android (Storage Access Framework), sem pedir acesso geral ao armazenamento.
- Aceitar APK como entrada quando a versão do motor integrada o suportar.
- Permitir selecionar separadamente o ficheiro global-metadata.dat e a biblioteca nativa.
- Validar nomes, tamanhos, arquitetura e presença dos ficheiros antes de iniciar.
- Trabalhar numa pasta privada temporária e limpar ficheiros temporários quando for seguro.

### 3. Camada de integração do motor
- Isolar a interface Android do motor Cpp2IL através de um serviço/adaptador .NET.
- Fixar uma versão ou commit upstream específico para tornar as compilações reproduzíveis.
- Identificar APIs públicas, processadores de saída e dependências da versão escolhida.
- Substituir ou adaptar componentes que dependam de APIs exclusivas de desktop.
- Não simular resultados: se uma função não estiver integrada, a interface deve indicá-lo.

### 4. Execução e resultados
- Executar o trabalho fora da thread da interface.
- Registar início, etapas, avisos, erros e conclusão.
- Manter os resultados organizados por sessão de análise.
- Exportar apenas ficheiros realmente produzidos pelo motor.

## Decisões técnicas pendentes

1. Confirmar a versão upstream do Cpp2IL e o respetivo alvo .NET.
2. Verificar se as bibliotecas centrais compilam para Android e quais APIs precisam de adaptação.
3. Confirmar o suporte real a APK como entrada na versão escolhida.
4. Inventariar os processadores de saída que funcionam no Android.
5. Escolher a estratégia de interface Android depois de validar o ambiente de compilação.

## Critérios de aceitação

- A aplicação abre num dispositivo Android suportado.
- O utilizador consegue escolher os ficheiros sem conceder permissões desnecessárias.
- Uma análise de teste válida chama o motor real e produz resultados verificáveis.
- Entradas inválidas geram mensagens claras em português.
- Os resultados podem ser exportados para uma localização escolhida.

## Segurança e utilização responsável

A aplicação deve analisar apenas ficheiros que o utilizador tenha autorização para examinar. Não deve incluir funções para contornar autenticação, licenciamento, anti-cheat ou outras proteções de acesso.