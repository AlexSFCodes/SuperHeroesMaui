using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using S12P4.Models;

namespace S12P4.ViewModels
{
    public class SuperHeroesViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<SuperHero> Heroes { get; set; } = new ObservableCollection<SuperHero>();

        public SuperHero selectedHero;

        public SuperHero SelectedHero
        {
            get => selectedHero;
            set
            {
                if (selectedHero != value)
                {
                    selectedHero = value;
                    OnPropertyChanged(nameof(SelectedHero));
                }
            }
        }

        public ICommand ShowHeroCommand { get; set; }

        public SuperHeroesViewModel()
        {
            Heroes = new ObservableCollection<SuperHero>
            {
                new SuperHero { Name = "iroman", Power = "dinero", Image = "https://i.pinimg.com/736x/8f/cd/4e/8fcd4e5f84357e01d0c7d0613d547956.jpg" },
                new SuperHero { Name = "Capitan america", Power = "SuperSoldado", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRG0LkSJLCcupdNKfVvrtlhdAgbUreJ056vvM13TDiAgXHw&s=10" },
                new SuperHero { Name = "wolverine", Power = "curacion", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQKwxgvfyQT0tKHYN-7MrWnHgIJIINF0Qxt2qYKEpWzyQ&s=10" }
            };

            SelectedHero = Heroes.Count > 0 ? Heroes[0] : null;

            ShowHeroCommand = new Command(async () =>
            {
                if (SelectedHero == null)
                {
                    await Application.Current.Windows[0].Page.DisplayAlert("Super", "Selecciona un heroe", "OK");
                }
                else
                {
                    await Application.Current.Windows[0].Page.DisplayAlert("Heroe Seleccionado", $"{SelectedHero.Name}\nPoder: {SelectedHero.Power}", "OK");
                }
            });
        }

        public void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}