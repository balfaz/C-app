using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Input;
using System.Collections.Generic;
using System.Linq;

namespace AppCfa;

public partial class MainWindow : Window
{
    private class TabInfo
    {
        public string Header { get; set; } = "";
        public UserControl Content { get; set; } = null!;
    }

    private readonly List<TabInfo> _tabs = new();
    private const double EdgeActivationWidth = 10; // px

    public MainWindow()
    {
        InitializeComponent();
        LoadDashboardTab();
    }

    private void LoadDashboardTab()
    {
        _tabs.Clear();
        _tabs.Add(new TabInfo { Header = "Home", Content = new UCDashboard() });
        RefreshTabs();
        MainTabControl.SelectedIndex = 0;
    }

    private void RefreshTabs()
    {
        MainTabControl.ItemsSource = _tabs.Select(tab => new TabItem
        {
            Header = tab.Header,
            Content = tab.Content
        }).ToList();
    }

    private void BtnHome_Click(object? sender, RoutedEventArgs e)
    {
        var dashboardTab = _tabs.FirstOrDefault(t => t.Header == "Home");
        if (dashboardTab == null)
        {
            _tabs.Insert(0, new TabInfo { Header = "Home", Content = new UCDashboard() });
        }
        else
        {
            _tabs.Remove(dashboardTab);
            _tabs.Insert(0, dashboardTab);
        }
        RefreshTabs();
        MainTabControl.SelectedIndex = 0;
    }

    private void BtnArticolo_Click(object? sender, RoutedEventArgs e)
    {
        AddOrFocusTab("Articoli", new UCArticoli());
    }

    private void BtnMagazzini_Click(object? sender, RoutedEventArgs e)
    {
        AddOrFocusTab("Magazzini", new UCMagazzini());
    }

    private void AddOrFocusTab(string header, UserControl content)
    {
        var tab = _tabs.FirstOrDefault(t => t.Header == header);
        if (tab == null)
        {
            _tabs.Add(new TabInfo { Header = header, Content = content });
            RefreshTabs();
            MainTabControl.SelectedIndex = _tabs.Count - 1;
        }
        else
        {
            MainTabControl.SelectedIndex = _tabs.IndexOf(tab);
        }
    }

    private void Hamburger_Click(object? sender, RoutedEventArgs e)
    {
        MainSplitView.IsPaneOpen = !MainSplitView.IsPaneOpen;
    }

    private void Window_PointerMoved(object? sender, PointerEventArgs e)
    {
        var point = e.GetPosition(this);
        if (!MainSplitView.IsPaneOpen && point.X <= EdgeActivationWidth)
        {
            MainSplitView.IsPaneOpen = true;
        }
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.M)
        {
            MainSplitView.IsPaneOpen = true;
        }
    }
}