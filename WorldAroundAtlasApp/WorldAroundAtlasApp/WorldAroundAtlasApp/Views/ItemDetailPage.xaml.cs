using System.ComponentModel;
using WorldAroundAtlasApp.ViewModels;
using Xamarin.Forms;

namespace WorldAroundAtlasApp.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}