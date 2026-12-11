using S12P4.ViewModels;
namespace S12P4
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new SuperHeroesViewModel();
        }


    }
}
