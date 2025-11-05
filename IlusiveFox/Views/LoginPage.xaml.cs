using IlusiveFox.ViewModels;
namespace IlusiveFox.Views;
public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = new LoginPageVM();
    }
}