using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media;
using com.calitha.goldparser;
using System.Threading;
namespace GrammarTester.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputCode = string.Empty;

    [ObservableProperty]
    private string _parseOutput = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private IBrush _statusBackground = Brushes.Transparent;

    [ObservableProperty]
    private IBrush _statusForeground = Brushes.Gray;

    public ObservableCollection<TokenEntry> TokenList { get; } = new();

    private const string GrammarFileName = "MyGrammer.cgt";

    private void Parse()
    {
        TokenList.Clear();

        var output = new StringBuilder();

        string? grammarFile = ResolveGrammarPath();

        var myParser = new MyParser(grammarFile);

        bool success = myParser.Parse(InputCode);


        foreach (var (lexeme, tokenName) in myParser.Tokens)
        {

            TokenList.Add(new TokenEntry
            {
                Lexeme = lexeme,
                Token = tokenName,
            });
        }

        if (success)
        {
            output.AppendLine("PARSE SUCCESSFUL");
            SetStatus("Parse succeeded", "#DFF6DD", "#1B5E20");
        }
        else
        {
            output.AppendLine("PARSE FAILED");
            output.AppendLine();
            if (myParser.Errors.Count > 0)
            {
                output.AppendLine("Errors:");
                foreach (var err in myParser.Errors)
                    output.AppendLine($"  • {err}");
            }
            SetStatus("Parse failed", "#FFD7D7", "#8B0000");
        }


        ParseOutput = output.ToString();
    }

    [RelayCommand]
    private void Clear()
    {
        InputCode = string.Empty;
        ParseOutput = string.Empty;
        TokenList.Clear();
        SetStatus("", "#000000", "#000000");

    }

    private static string? ResolveGrammarPath()
{
    var path = Path.Combine(AppContext.BaseDirectory, "Assets", GrammarFileName);
    
    return File.Exists(path) ? path : null;
}

    private void SetStatus(string message, string bg, string fg)
    {
        StatusMessage = message;

            StatusBackground = bg == "Transparent"
                ? Brushes.Transparent
                : new SolidColorBrush(Color.Parse(bg));

            StatusForeground = fg == "Gray"
                ? Brushes.Gray
                : new SolidColorBrush(Color.Parse(fg));
    }

    partial void OnInputCodeChanged(string value)
    {
        ParseOutput = string.Empty;
        TokenList.Clear();
        if (InputCode == string.Empty)
        {

            Clear();
        }
        else
        {
            Parse();
        }
    }
}