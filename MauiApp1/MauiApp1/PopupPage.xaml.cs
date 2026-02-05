using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiApp1;

public partial class PopupViewModel : ObservableObject
{
    public PopupViewModel()
    {
        Console.WriteLine($"MyClass instance hash: {this.GetHashCode()}");
    }
}

public partial class PopupPage : Popup
{
    public PopupPage(PopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}