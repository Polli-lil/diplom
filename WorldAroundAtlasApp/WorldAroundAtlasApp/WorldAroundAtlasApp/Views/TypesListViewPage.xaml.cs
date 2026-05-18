using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using WorldAroundAtlasApp.Models;
using WorldAroundAtlasApp.Services.HttpHelpers;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace WorldAroundAtlasApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TypesOfDirectoryPage : ContentPage
    {
        // Ссылка на ваш API (замените на реальный адрес)
        private const string ApiUrl = "https://127.0.0.1:7221/api/TypeDirectory";

    public TypesOfDirectoryPage()
    {
        InitializeComponent();
    }

    // Вызывается при появлении страницы на экране
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTypes();
    }

    private async Task LoadTypes()
    {
        try
        {
            // Используем созданный ранее универсальный HttpHelper
            List<TypeDirectory> types = await HttpHelper.GetAsync<List<TypeDirectory>>(ApiUrl);

            // Привязываем результат к списку
            TypesListView.ItemsSource = types;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadTypes();
    }

        private async void OnTypeSelected(object sender, SelectionChangedEventArgs e)
        {
            var selectedType = e.CurrentSelection.FirstOrDefault() as TypeDirectory;
            if (selectedType != null)
            {
                // Переходим к списку существ, передавая ID выбранного типа
                await Navigation.PushAsync(new CreatureDirectoryPage(selectedType.Id));
            }

        ((CollectionView)sender).SelectedItem = null;
        }
    }
}
