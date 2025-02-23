using Avalonia.Controls;
using Avalonia.Input;
using gui.Views;

namespace gui;

public partial class MainWindow : Window
{
    private readonly HomeForm _homeForm = new();
    private readonly ModulesForm _modulesForm = new();
    public MainWindow()
    {
        InitializeComponent();
        MainView.Children.Add(_homeForm);
        MainView.Children.Add(_modulesForm);
        _modulesForm.IsVisible = false;
    }

    private void ModulesBtn_OnTapped(object? sender, TappedEventArgs e)
    {
        foreach (var child in MainView.Children)
            child.IsVisible = child == _modulesForm;
    }

    private void HomeBtn_OnTapped(object? sender, TappedEventArgs e)
    {
        foreach (var child in MainView.Children)
            child.IsVisible = child == _homeForm;
    }
}