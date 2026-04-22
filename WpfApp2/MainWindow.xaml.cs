using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp2
{
    public class Car : INotifyPropertyChanged
    {
        private int _speed;

        public string Name { get; set; }

        public int Speed
        {
            get => _speed;
            set
            {
                _speed = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Speed)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class CarsList : INotifyPropertyChanged
    {
        private ObservableCollection<Car> _availableCars;
        private ObservableCollection<Car> _addedCars;

        public ObservableCollection<Car> AvailableCars
        {
            get => _availableCars;
            set
            {
                _availableCars = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AvailableCars)));
            }
        }

        public ObservableCollection<Car> AddedCars
        {
            get => _addedCars;
            set
            {
                _addedCars = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AddedCars)));
            }
        }

        public CarsList()
        {
            var allCars = new ObservableCollection<Car>
            {
                new Car { Name = "BMW", Speed = GetRandomSpeed() },
                new Car { Name = "Mercedes", Speed = GetRandomSpeed() },
                new Car { Name = "Audi", Speed = GetRandomSpeed() },
                new Car { Name = "Hyundai", Speed = GetRandomSpeed() },
                new Car { Name = "Honda", Speed = GetRandomSpeed() }
            };

            AddedCars = new ObservableCollection<Car>();
            AvailableCars = new ObservableCollection<Car>();

            foreach (var car in allCars)
            {
                if (car.Name == "BMW" || car.Name == "Mercedes")
                {
                    AddedCars.Add(car);
                }
                else
                {
                    AvailableCars.Add(car);
                }
            }
        }

        private int GetRandomSpeed()
        {
            Random rand = new Random();
            return rand.Next(100, 281);
        }

        public void AddCar(Car car)
        {
            if (AvailableCars.Contains(car))
            {
                AvailableCars.Remove(car);
                AddedCars.Add(car);
            }
        }

        public void RemoveCar(Car car)
        {
            if (AddedCars.Contains(car))
            {
                AddedCars.Remove(car);
                AvailableCars.Add(car);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public partial class MainWindow : Window
    {
        private CarsList _carsList;

        public MainWindow()
        {
            InitializeComponent();
            _carsList = (CarsList)this.Resources["MyCars"];

            AvailableCarsListBox.SelectionChanged += AvailableCarsListBox_SelectionChanged;
            AddedCarsListBox.SelectionChanged += AddedCarsListBox_SelectionChanged;
        }

        private void AvailableCarsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AddButton.IsEnabled = AvailableCarsListBox.SelectedItem != null;
        }

        private void AddedCarsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RemoveButton.IsEnabled = AddedCarsListBox.SelectedItem != null;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableCarsListBox.SelectedItem is Car selectedCar)
            {
                _carsList.AddCar(selectedCar);
            }
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (AddedCarsListBox.SelectedItem is Car selectedCar)
            {
                _carsList.RemoveCar(selectedCar);
            }
        }
    }
}