# Estudo de integração do Cpp2IL

Documento baseado na branch development do repositório upstream consultada em 05/12/2026. A branch pode mudar; a implementação deverá fixar um commit concreto antes de integrar o motor.

## O que foi confirmado

- O Cpp2IL está dividido em vários projetos .NET. A solução inclui Cpp2IL.Core, LibCpp2IL, StableNameDotNet, projetos de plugins e a aplicação de linha de comandos.
- O projeto Cpp2IL.Core declara alvos net10.0, net9.0, net8.0 e netstandard2.0.
- O executável de linha de comandos declara net10.0 e net472. Por isso, não é correto assumir que o executável desktop pode ser simplesmente copiado para Android.
- A documentação de Cpp2IL.Core descreve uma API de inicialização chamada Cpp2IlApi.InitializeLibCpp2Il, com sobrecargas que recebem caminhos de ficheiros ou arrays de bytes para o binário e os metadados.
- Depois da inicialização, a documentação descreve Cpp2IlApi.MakeDummyDLLs para gerar assemblies com o modelo de tipos, campos, propriedades, eventos e métodos.
- A documentação do Core está marcada como trabalho em progresso. A API deve ser confirmada diretamente no código da versão fixada antes de escrever o adaptador.

## Estratégia recomendada

1. Integrar Cpp2IL.Core e as dependências necessárias, em vez de iniciar pelo executável CLI.
2. Criar um adaptador próprio para a aplicação Android, isolando chamadas ao motor.
3. Usar o seletor de documentos Android e preparar os ficheiros em armazenamento privado da aplicação, ou usar a sobrecarga por bytes quando for adequada.
4. Fazer primeiro uma compilação de prova para Android. Verificar dependências nativas, reflexão, trimming/AOT e bibliotecas de desassemblagem.
5. Só depois construir a interface de análise completa e expor as opções que tenham sido testadas.

## Dependências que exigem validação

O Cpp2IL.Core referencia, entre outras, AsmResolver.DotNet, AssetRipper.CIL, Disarm, Iced e AssetRipper.Gee.External.Capstone. A presença destas referências no projeto desktop não garante que todas funcionem em Android. Cada dependência e cada saída pretendida devem ser testadas separadamente.

## Fontes upstream

- Repositório: https://github.com/SamboyCoding/Cpp2IL
- Documentação da API Core: https://github.com/SamboyCoding/Cpp2IL/blob/development/Cpp2IL.Core/README_CORE.md
- Projeto Cpp2IL.Core: https://github.com/SamboyCoding/Cpp2IL/blob/development/Cpp2IL.Core/Cpp2IL.Core.csproj
- Projeto CLI: https://github.com/SamboyCoding/Cpp2IL/blob/development/Cpp2IL/Cpp2IL.csproj

## Próximo marco técnico

Criar uma aplicação Android mínima que compile e consiga carregar o Cpp2IL.Core. O marco só será considerado concluído depois de uma compilação real e de um teste com ficheiros IL2CPP de amostra autorizados. Até lá, não anunciar análise funcional nem APK pronto.