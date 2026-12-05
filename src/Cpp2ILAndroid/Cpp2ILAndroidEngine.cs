using AssetRipper.Primitives;
using Cpp2IL.Core;
using Cpp2IL.Core.Api;
using Cpp2IL.Core.OutputFormats;

namespace Cpp2ILAndroid;

public static class Cpp2ILAndroidEngine
{
    private static readonly object Sync = new();
    private static bool _formatRegistered;

    public static void Generate(byte[] nativeBinary, byte[] globalMetadata, string unityVersionText, string outputDirectory)
    {
        if (nativeBinary.Length == 0)
            throw new ArgumentException("A biblioteca libil2cpp.so está vazia.", nameof(nativeBinary));
        if (globalMetadata.Length == 0)
            throw new ArgumentException("O ficheiro global-metadata.dat está vazio.", nameof(globalMetadata));
        if (!UnityVersion.TryParse(unityVersionText, out var unityVersion, out _))
            throw new ArgumentException("Versão Unity inválida.", nameof(unityVersionText));

        lock (Sync)
        {
            Directory.CreateDirectory(outputDirectory);
            Cpp2IlApi.InitializeLibCpp2Il(nativeBinary, globalMetadata, unityVersion);
            if (!_formatRegistered)
            {
                OutputFormatRegistry.Register<AsmResolverDllOutputFormatDefault>();
                _formatRegistered = true;
            }
            var format = OutputFormatRegistry.GetFormat("dll_default");
            format.DoOutput(Cpp2IlApi.CurrentAppContext!, outputDirectory);
        }
    }
}
