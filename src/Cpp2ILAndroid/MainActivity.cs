using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;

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

        AddButton(content, "Verificar ficheiros", ValidateInputs);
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
        var button = new Button(this) { Text = text, AllCaps = false };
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

    void ValidateInputs()
    {
        var hasApk = !string.IsNullOrWhiteSpace(_apkUri);
        var hasPair = !string.IsNullOrWhiteSpace(_metadataUri) &&
                      !string.IsNullOrWhiteSpace(_nativeUri);

        if (!hasApk && !hasPair)
        {
            _status.Text = "Seleciona um APK ou os dois ficheiros: metadados e biblioteca nativa.";
            return;
        }

        _status.Text = "Seleção registada. Esta versão ainda não executa o motor Cpp2IL.";
    }
}
