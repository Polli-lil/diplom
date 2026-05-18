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
    public partial class CreatureDirectoryPage : ContentPage
    {
        private int _typeId;

        public CreatureDirectoryPage(int typeId)
        {
            InitializeComponent();
            _typeId = typeId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadCreatures();
        }

        private async System.Threading.Tasks.Task LoadCreatures()
        {
            try
            {
                // Запрос к API (замените на ваш эндпоинт)
                string url = $"https://your-api.com{_typeId}";
                var creatures = await HttpHelper.GetAsync<List<CreatureDirectory>>(url);
                CreaturesList.ItemsSource = creatures;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }

        private async void OnCreatureSelected(object sender, SelectionChangedEventArgs e)
        {
            var selected = e.CurrentSelection.FirstOrDefault() as CreatureDirectory;
            if (selected != null)
            {
                // Переход на страницу деталей существа с озвучкой
                await Navigation.PushAsync(new DetailsPage(new TypeDirectory
                {
                    Name = selected.Name,
                    Description = selected.Description
                }));
            }
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
