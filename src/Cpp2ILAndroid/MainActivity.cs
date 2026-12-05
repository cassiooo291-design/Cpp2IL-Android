using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace Cpp2ILAndroid;

[Activity(
    Label = "Cpp2IL Android",
    MainLauncher = true,
    Exported = true,
    Theme = "@android:style/Theme.Material.Light.NoActionBar",
    ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation |
                           Android.Content.PM.ConfigChanges.ScreenSize)]
public sealed class MainActivity : Activity
{
    const int PickApkRequest = 101;
    const int PickMetadataRequest = 102;
    const int PickNativeRequest = 103;

    TextView _apkValue = null!;
    TextView _metadataValue = null!;
    TextView _nativeValue = null!;
    TextView _status = null!;
    EditText _unityVersion = null!;

    string? _apkUri;
    string? _metadataUri;
    string? _nativeUri;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        root.SetPadding(36, 48, 36, 32);
        root.SetBackgroundColor(Android.Graphics.Color.Rgb(13, 18, 31));

        var scroll = new ScrollView(this);
        var content = new LinearLayout(this) { Orientation = Orientation.Vertical };
        scroll.AddView(content);

        var title = new TextView(this) {
            Text = "Cpp2IL Android",
            TextSize = 28,
            Typeface = Android.Graphics.Typeface.DefaultBold
        };
        title.SetTextColor(Android.Graphics.Color.White);
        content.AddView(title);

        var subtitle = new TextView(this) {
            Text = "Análise de jogos Unity com IL2CPP",
            TextSize = 15
        };
        subtitle.SetTextColor(Android.Graphics.Color.Rgb(170, 185, 210));
        subtitle.SetPadding(0, 8, 0, 28);
        content.AddView(subtitle);

        AddSection(content, "1. Selecionar ficheiros");
        _apkValue = AddFileRow(content, "APK", "Nenhum APK selecionado");
        AddButton(content, "Escolher APK", () => OpenPicker(PickApkRequest,
            "application/vnd.android.package-archive"));

        _metadataValue = AddFileRow(content, "Metadados IL2CPP", "global-metadata.dat não selecionado");
        AddButton(content, "Escolher global-metadata.dat", () => OpenPicker(PickMetadataRequest, "*/*"));

        _nativeValue = AddFileRow(content, "Biblioteca nativa", "Biblioteca .so não selecionada");
        AddButton(content, "Escolher biblioteca .so", () => OpenPicker(PickNativeRequest, "*/*"));

        AddSection(content, "2. Análise");
        var note = new TextView(this) {
            Text = "Esta versão inicial já permite selecionar os ficheiros. O motor Cpp2IL ainda não está integrado; a análise real será ativada depois de validar a compilação das bibliotecas no Android."
        };
        note.SetTextColor(Android.Graphics.Color.Rgb(205, 214, 230));
        note.TextSize = 14;
        note.SetPadding(0, 0, 0, 16);
        content.AddView(note);

        var versionLabel = new TextView(this) { Text = "Versão Unity (ex.: 2021.3.18f1)", TextSize = 14 };
        versionLabel.SetTextColor(Android.Graphics.Color.White);
        versionLabel.SetPadding(0, 12, 0, 4);
        content.AddView(versionLabel);
        _unityVersion = new EditText(this) { Hint = "2021.3.18f1" };
        _unityVersion.SetSingleLine(true);
        _unityVersion.SetTextColor(Android.Graphics.Color.White);
        _unityVersion.SetHintTextColor(Android.Graphics.Color.Gray);
        content.AddView(_unityVersion);

        AddButton(content, "Gerar DLLs", async () => await ValidateInputs());
        _status = new TextView(this) { Text = "À espera de ficheiros.", TextSize = 14 };
        _status.SetTextColor(Android.Graphics.Color.Rgb(120, 210, 170));
        _status.SetPadding(0, 18, 0, 12);
        content.AddView(_status);

        var footer = new TextView(this) {
            Text = "Projeto comunitário não oficial. Usa apenas ficheiros que tens autorização para analisar.",
            TextSize = 12
        };
        footer.SetTextColor(Android.Graphics.Color.Rgb(135, 148, 170));
        footer.SetPadding(0, 28, 0, 0);
        content.AddView(footer);

        root.AddView(scroll, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, 0, 1));
        SetContentView(root);
    }

    void AddSection(LinearLayout parent, string text)
    {
        var label = new TextView(this) { Text = text, TextSize = 18 };
        label.SetTextColor(Android.Graphics.Color.Rgb(110, 170, 255));
        label.SetPadding(0, 16, 0, 12);
        parent.AddView(label);
    }

    TextView AddFileRow(LinearLayout parent, string heading, string initial)
    {
        var title = new TextView(this) { Text = heading, TextSize = 14 };
        title.SetTextColor(Android.Graphics.Color.White);
        parent.AddView(title);
        var value = new TextView(this) { Text = initial, TextSize = 12 };
        value.SetTextColor(Android.Graphics.Color.Rgb(170, 185, 210));
        value.SetPadding(0, 4, 0, 8);
        parent.AddView(value);
        return value;
    }

    void AddButton(LinearLayout parent, string text, Action action)
    {
        var button = new Button(this) { Text = text };
        button.SetAllCaps(false);
        button.Click += (_, _) => action();
        parent.AddView(button);
    }

    void OpenPicker(int requestCode, string mimeType)
    {
        var intent = new Intent(Intent.ActionOpenDocument);
        intent.AddCategory(Intent.CategoryOpenable);
        intent.SetType(mimeType);
        StartActivityForResult(intent, requestCode);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        if (resultCode != Result.Ok || data?.Data is null) return;

        var uri = data.Data;
        try
        {
            ContentResolver?.TakePersistableUriPermission(uri,
                ActivityFlags.GrantReadUriPermission);
        }
        catch { /* Alguns fornecedores não permitem permissões persistentes. */ }

        var displayName = uri.LastPathSegment ?? "Ficheiro selecionado";
        switch (requestCode)
        {
            case PickApkRequest:
                _apkUri = uri.ToString();
                _apkValue.Text = displayName;
                break;
            case PickMetadataRequest:
                _metadataUri = uri.ToString();
                _metadataValue.Text = displayName;
                break;
            case PickNativeRequest:
                _nativeUri = uri.ToString();
                _nativeValue.Text = displayName;
                break;
        }
        _status.Text = "Ficheiro selecionado. Ainda falta executar a análise com o motor.";
    }

    async Task ValidateInputs()
    {
        if (string.IsNullOrWhiteSpace(_unityVersion.Text) ||
            !AssetRipper.Primitives.UnityVersion.TryParse(_unityVersion.Text.Trim(), out _, out _))
        {
            _status.Text = "Indica uma versão Unity válida, por exemplo 2021.3.18f1.";
            return;
        }

        _status.Text = "A preparar os ficheiros...";
        try
        {
            byte[] metadata;
            byte[] native;
            if (!string.IsNullOrWhiteSpace(_apkUri))
            {
                using var apkStream = ContentResolver!.OpenInputStream(Android.Net.Uri.Parse(_apkUri))!;
                using var apkMemory = new MemoryStream();
                await apkStream.CopyToAsync(apkMemory);
                using var archive = new ZipArchive(new MemoryStream(apkMemory.ToArray()), ZipArchiveMode.Read);
                var metadataEntry = archive.Entries.FirstOrDefault(e =>
                    e.FullName.EndsWith("global-metadata.dat", StringComparison.OrdinalIgnoreCase));
                var nativeEntry = archive.Entries.FirstOrDefault(e =>
                    e.FullName.EndsWith("/libil2cpp.so", StringComparison.OrdinalIgnoreCase));
                if (metadataEntry is null || nativeEntry is null)
                    throw new InvalidOperationException("Não encontrei global-metadata.dat e libil2cpp.so dentro deste APK.");
                using var ms = metadataEntry.Open();
                using var ns = nativeEntry.Open();
                using var metadataBuffer = new MemoryStream();
                using var nativeBuffer = new MemoryStream();
                await ms.CopyToAsync(metadataBuffer);
                await ns.CopyToAsync(nativeBuffer);
                metadata = metadataBuffer.ToArray();
                native = nativeBuffer.ToArray();
            }
            else if (!string.IsNullOrWhiteSpace(_metadataUri) && !string.IsNullOrWhiteSpace(_nativeUri))
            {
                using var ms = ContentResolver!.OpenInputStream(Android.Net.Uri.Parse(_metadataUri))!;
                using var ns = ContentResolver!.OpenInputStream(Android.Net.Uri.Parse(_nativeUri))!;
                using var mb = new MemoryStream();
                using var nb = new MemoryStream();
                await ms.CopyToAsync(mb);
                await ns.CopyToAsync(nb);
                metadata = mb.ToArray();
                native = nb.ToArray();
            }
            else
            {
                _status.Text = "Seleciona um APK ou os dois ficheiros: metadados e biblioteca nativa.";
                return;
            }

            var output = Path.Combine(GetExternalFilesDir(Android.OS.Environment.DirectoryDocuments)!.AbsolutePath, "Cpp2IL", "DLLs");
            Directory.CreateDirectory(output);
            var versionText = _unityVersion.Text!.Trim();
            await Task.Run(() => Cpp2ILAndroidEngine.Generate(native, metadata, versionText, output));
            _status.Text = $"DLLs geradas com sucesso. Pasta: {output}";
        }
        catch (Exception ex)
        {
            _status.Text = "Falha na geração: " + ex.GetBaseException().Message;
        }
    }
}
