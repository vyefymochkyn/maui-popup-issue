using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp1;

public partial class ViewModelOne(IPopupService popupService) : ObservableObject
{
    [RelayCommand]
    public async Task OpenPopupAsync()
    {
        await popupService.ShowPopupAsync<PopupViewModel>(Shell.Current);
    }
}

public partial class TestOne : ContentPage
{
    public TestOne(ViewModelOne viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}