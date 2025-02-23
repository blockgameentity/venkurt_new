using Avalonia.Controls;
using Avalonia.Input;
using gui.Views;

namespace gui;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void HomeViewItem_OnTapped(object? sender, TappedEventArgs e)
    {
        UcManager.Children.Clear();
        UcManager.Children.Add(new HomeForm());
    }

    private void ModulesViewItem_OnTapped(object? sender, TappedEventArgs e)
    {
        UcManager.Children.Clear();
        UcManager.Children.Add(new ModulesForm());
    }

    private void StoreViewItem_OnTapped(object? sender, TappedEventArgs e)
    {
        UcManager.Children.Clear();
        UcManager.Children.Add(new StoreForm());
    }
}