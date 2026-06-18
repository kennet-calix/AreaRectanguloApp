using AreaRectanguloApp.ViewModels;

namespace AreaRectanguloApp.Views;

public partial class AreaRectanguloPage : ContentPage
{
    public AreaRectanguloPage()
    {
        InitializeComponent();
        BindingContext = new AreaRectanguloViewModel();
    }
}