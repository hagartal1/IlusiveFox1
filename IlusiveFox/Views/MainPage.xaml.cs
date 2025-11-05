using IlusiveFox.ViewModels;
namespace IlusiveFox.Views;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainPageVM();
    }
}
