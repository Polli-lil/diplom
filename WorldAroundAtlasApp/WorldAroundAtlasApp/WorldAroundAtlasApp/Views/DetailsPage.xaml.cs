using Plugin.TextToSpeech;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Urho;
using WorldAroundAtlasApp.Models;
using WorldAroundAtlasApp.Services._3Ds;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace WorldAroundAtlasApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DetailsPage : ContentPage
    {
        private readonly TypeDirectory _data;

        // Конструктор теперь принимает объект TypeDirectory
        public DetailsPage(TypeDirectory data)
        {
            InitializeComponent();
            _data = data ?? throw new ArgumentNullException(nameof(data));

            // Заполняем интерфейс данными из объекта
            NameLabel.Text = _data.Name;
            DescriptionLabel.Text = _data.Description;
        }

        // Событие срабатывает при открытии страницы
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Автоматическая озвучка при входе
            if (!string.IsNullOrWhiteSpace(_data.Description))
            {
                await CrossTextToSpeech.Current.Speak(_data.Description);
            }

            // Запускаем Urho внутри контрола
            //var creatureApp = await UrhoView.Show<CreatureScene>(new ApplicationOptions(assetsFolder: "Data"));

            // Передаем ссылку из вашей модели БД
            if (BindingContext is CreatureDirectory creature)
            {
               // creatureApp.SetModelUrl(creature.Object3D);
            }
        }

        // Кнопка для повторного прослушивания
        private async void OnSpeakClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_data.Description))
            {
                await CrossTextToSpeech.Current.Speak(_data.Description);
            }
        }

        // Остановка речи при выходе со страницы (опционально)
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Если плагин поддерживает стоп, можно вызвать здесь
        }
    }
}
