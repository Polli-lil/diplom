using System;
using System.Collections.Generic;
using System.ComponentModel;
using WorldAroundAtlasApp.Models;
using WorldAroundAtlasApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace WorldAroundAtlasApp.Views
{
    public partial class NewItemPage : ContentPage
    {
        public Item Item { get; set; }

        public NewItemPage()
        {
            InitializeComponent();
            BindingContext = new NewItemViewModel();
        }
    }
}