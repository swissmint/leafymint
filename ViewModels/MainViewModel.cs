using Avalonia;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using GetStartedApp.Models;

namespace GetStartedApp.ViewModels;

public partial class MainViewModel : ObservableObject
{

    /*
    *
    *  first block , color , corners
    *
    *
    * secound, colors
    *
    *last , colors, corners
    *
    */
    private readonly Model _model = new();


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BrushTop))]
    private Color _gtk4ColorTop = Color.Parse("#28282b");

    // NEW: the text box's own string
    [ObservableProperty]
    private string _hexTextTop = "#28282b"; 


     [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BrushMiddle))]
    private Color _gtk4ColorMiddle = Color.Parse("#e8e8e8");

    // NEW: the text box's own string
    [ObservableProperty]
    private string _hexTextMiddle = "#e8e8e8"; 


     [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BrushDown))]
    private Color _gtk4ColorDown = Color.Parse("#0717a0");

    // NEW: the text box's own string
    [ObservableProperty]
    private string _hexTextDown = "#0717a0"; 


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Radius))]
    private double _cornersRounding = 8;


    public IBrush BrushTop => new SolidColorBrush(Gtk4ColorTop);
    public IBrush BrushMiddle => new SolidColorBrush(Gtk4ColorMiddle);
    public IBrush BrushDown => new SolidColorBrush(Gtk4ColorDown);

    public CornerRadius Radius => new(CornersRounding);

    public MainViewModel()
    {
        // put the starting values in the dictionary
        OnGtk4ColorTopChanged(Gtk4ColorTop);
        OnGtk4ColorMiddleChanged(Gtk4ColorMiddle);
        OnGtk4ColorDownChanged(Gtk4ColorDown);
        OnCornersRoundingChanged(CornersRounding);
    }

    // CHANGED: also updates the text box
    partial void OnGtk4ColorTopChanged(Color value)
    {
        HexTextTop = $"#{value.R:x2}{value.G:x2}{value.B:x2}";
        _model.AddChangeAttributes("button", "background-color", HexTextTop);
    }

    // NEW: runs while you type
    partial void OnHexTextTopChanged(string value)
    {
        if (value?.Length == 7 && value.StartsWith('#') && Color.TryParse(value, out var color))
            Gtk4ColorTop = color;
    }


    partial void OnGtk4ColorMiddleChanged(Color value)
    {
        HexTextMiddle = $"#{value.R:x2}{value.G:x2}{value.B:x2}";
        _model.AddChangeAttributes("button", "background-color", HexTextMiddle);
    }

    // NEW: runs while you type
    partial void OnHexTextMiddleChanged(string value)
    {
        if (value?.Length == 7 && value.StartsWith('#') && Color.TryParse(value, out var color))
            Gtk4ColorMiddle = color;
    }

    
    partial void OnGtk4ColorDownChanged(Color value)
    {
        HexTextDown = $"#{value.R:x2}{value.G:x2}{value.B:x2}";
        _model.AddChangeAttributes("button", "background-color", HexTextDown);
    }

    // NEW: runs while you type
    partial void OnHexTextDownChanged(string value)
    {
        if (value?.Length == 7 && value.StartsWith('#') && Color.TryParse(value, out var color))
            Gtk4ColorDown = color;
    }

    partial void OnCornersRoundingChanged(double value) =>
        _model.AddChangeAttributes("button", "border-radius", $"{value:0}px");
}