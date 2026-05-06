using Beauty_Salon.Models;
using Beauty_Salon.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Beauty_Salon
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private ServiceService service;
        private ObservableCollection<Service> services;
        private ObservableCollection<string> sorts;
        private ObservableCollection<string> filters;
        private string discountFrom;
        private string discountTo;
        private int currentCount;
        private bool isAdmin;
        private string code;
        public ICollectionView servicesView;
        private string searchBox;
        public ObservableCollection<Service> Services
        {
            get { return services; }
            set { services = value;
                OnPropertyChanged();
            }
        }
        public ICollectionView ServicesView
        {
            get { return servicesView; }
            set
            {
                servicesView = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<string> Sorts
        {
            get { return sorts; }
            set { sorts = value; }
        }
        public ObservableCollection<string> Filters
        {
            get { return filters; }
            set { filters = value; }
        }
        public string SearchBox
        {
            get { return searchBox; }
            set {
                searchBox = value;
                OnPropertyChanged();
            }
        }
        public bool IsAdmin
        {
            get { return isAdmin; }
            set
            {
                isAdmin = value;
                OnPropertyChanged();
            }
        }
        public string Code
        {
            get { return code; }
            set
            {
                if (value == "0000")
                {
                    MessageBox.Show("Вы вошли в режим админа");
                    IsAdmin = true;
                }
                code = value;
                OnPropertyChanged();
            }
        }
        public int Count
        {
            get { return Services.Count; }
        }
        public int CurrentCount
        {
            get {
                if (servicesView is CollectionView dataView)
                {
                    return dataView.Count;
                }
                return 0;
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            service = new ServiceService();
            services = new ObservableCollection<Service>();

            sorts = new ObservableCollection<string>();
            sorts.Add("Показать всё");
            sorts.Add("По возрастанию");
            sorts.Add("По убыванию");
            filters = new ObservableCollection<string>();
            filters.Add("Показать всё");
            filters.Add("от 0 до 5%");
            filters.Add("от 5 до 15%");
            filters.Add("от 15 до 30%");
            filters.Add("от 30 до 70%");
            filters.Add("от 80 до 100%");

            Load();
        }
        private void ComboBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {

                switch (comboBox.SelectedIndex)
                {
                    case 0:
                        discountFrom = "0";
                        discountTo = "100";
                        break;
                    case 1:
                        discountFrom = "0";
                        discountTo = "5";
                        break;
                    case 2:
                        discountFrom = "5";
                        discountTo = "15";
                        break;
                    case 3:
                        discountFrom = "15";
                        discountTo = "30";
                        break;
                    case 4:
                        discountFrom = "30";
                        discountTo = "70";
                        break;
                    case 5:
                        discountFrom = "70";
                        discountTo = "100";
                        break;
                }
                ServicesView.Refresh();
                OnPropertyChanged(nameof(currentCount));
            }
        }
        private void Load()
        {
            var services = service.GetAll();
            Services.Clear();
            foreach (Service obj in services)
            {
                Services.Add(obj);
            }
            ServicesView = CollectionViewSource.GetDefaultView(Services);
            ServicesView.Filter = Filter;
            ServicesView.Refresh();

        }
        public bool Filter(object obj)
        {
            var service = (Service)obj;
            if (SearchBox != null && !service.Title.Contains(SearchBox))
                return false;
            if (!string.IsNullOrEmpty(discountFrom))
            {
                if (Convert.ToDouble(discountFrom) > service.Discount * 100)
                {
                    return false;
                }
            }
            if (!string.IsNullOrEmpty(discountTo))
            {
                if (Convert.ToDouble(discountTo) <= service.Discount * 100)
                {
                    return false;
                }
            }
            return true;

        }
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                servicesView.SortDescriptions.Clear();
                switch (comboBox.SelectedIndex)
                {
                    case 1:
                        servicesView.SortDescriptions.Add(new SortDescription("FinalPrice", ListSortDirection.Ascending));
                        break;
                    case 2:
                        servicesView.SortDescriptions.Add(new SortDescription("FinalPrice", ListSortDirection.Descending));
                        break;
                }
                servicesView.Refresh();
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

            ServicesView.Refresh();
            OnPropertyChanged(nameof(currentCount));

        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Service tagService = button.CommandParameter as Service;
            EditWindow editWindow = new EditWindow(tagService);
            editWindow.ShowDialog();
            Load();
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Service tagService = button.CommandParameter as Service;
            MessageBoxResult result = MessageBox.Show("Удалить выбранную услугу?", "Подтверждение", MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                service.Delete(tagService.Id);
                Services.Remove(tagService);
                MessageBox.Show("Услуга успешно удалена");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void Add(object sender, RoutedEventArgs e)
        {
            EditWindow addWindow = new EditWindow();
            addWindow.ShowDialog();
            Load();
        }
    }
}