# Aplicação Android

Projeto Android nativo em .NET 10, com interface em português.

## Compilar

É necessário ter o SDK .NET 10 e o workload Android instalados:

```bash
dotnet workload install android
dotnet build src/Cpp2ILAndroid/Cpp2ILAndroid.csproj -c Release
```

A compilação também é executada pelo GitHub Actions em cada push para a branch main.

## Estado

A versão inicial contém:
- Ecrã Android inicial em português.
- Seleção de APK através do seletor de documentos Android.
- Seleção de `global-metadata.dat`.
- Seleção da biblioteca nativa `.so`.
- Verificação básica de seleção dos ficheiros.

**Ainda não contém o motor Cpp2IL integrado.** A seleção de ficheiros não deve ser confundida com uma análise IL2CPP concluída. A integração será feita depois de validar as dependências do Cpp2IL.Core para Android.
