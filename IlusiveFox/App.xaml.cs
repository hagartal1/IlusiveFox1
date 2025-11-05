using IlusiveFox.ModelsLogic;

namespace IlusiveFox
{

    public partial class App : Application
    {
        public User user = new();
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}