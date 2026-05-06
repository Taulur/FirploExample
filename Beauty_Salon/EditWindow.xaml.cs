using Beauty_Salon.Models;
using Beauty_Salon.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Beauty_Salon
{
    /// <summary>
    /// Логика взаимодействия для EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        private ServiceService service;
        private PictureService pictureService;
        private Service current;
        private Service original;
        private ObservableCollection<Picture> pictures;
 
        public Service Current
        {
            get { return current; }
            set { current = value; }
        }
        public ObservableCollection<Picture> Pictures
        {
            get { return pictures; }
            set { pictures = value; }
        }
        public EditWindow(Service? _service = null)
        {
            if (_service != null)
            {
                original = _service;
                Current = new Service
                {
                    Id = _service.Id,
                    Title = _service.Title,
                    Picture = _service.Picture,
                    PictureId = _service.PictureId,
                    Price = _service.Price,
                    Discount = _service.Discount,
                    Length = _service.Length,
                };
            }
            else
            {
                Current = new Service();
            }
            service = new ServiceService();
            pictureService = new PictureService();
            Pictures = new ObservableCollection<Picture>();
            DataContext = this;
            Load();
            InitializeComponent();
        }

        private void Load()
        {
            var pictures = pictureService.GetAll();
            foreach (Picture picture in pictures)
            {
                Pictures.Add(picture);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (original != null)
            {
                MessageBoxResult result = MessageBox.Show("Сохранить изменения?", "Подтверждение", MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    Current.PictureId = Current.Picture.Id;
                    service.Update(Current);
                    original.Title = Current.Title;
                    original.Picture = Current.Picture;
                    original.PictureId = Current.PictureId;
                    original.Price = Current.Price;
                    original.Discount = Current.Discount;
                    original.Length = Current.Length;
                    MessageBox.Show("Изменение успешно сохранены");
                    this.Close();
                }
            }
            else
            {
                if (current.Title != null && current.Length != null && current.Price != null && current.Discount != null && current.Picture != null)
                {
                    MessageBoxResult result = MessageBox.Show("Создать услугу?", "Подтверждение", MessageBoxButton.OKCancel);
                    if (result == MessageBoxResult.OK)
                    {
                        Current.PictureId = Current.Picture.Id;
                        Current.Picture = null;
                        service.Add(Current);
                        MessageBox.Show("Услуга успешно создана");
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Заполните все поля");
                }
              
            }
          
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
