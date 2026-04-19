using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
using System.IO;
using watchdemo.Models;

namespace watchdemo.Views
{
    /// <summary>
    /// Interaction logic for AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        private User currentUser;
        private MyContext db = new MyContext();
        private Product selected;
        private string ImageName = string.Empty;
        public AddEditWindow(Product product, User user)
        {
            InitializeComponent();
            currentUser = user;
            selected = product;
            LoadInfo();
            if (selected != null)
            {
                LoadCurrentInfo();
            }
        }

        private void LoadCurrentInfo()
        {
            ArticleBox.Text = selected.Article;
            NameBox.Text = selected.Name;
            PriceBox.Text = selected.Price.ToString();
            ProviderBox.SelectedIndex = (int)(selected.ProviderId - 1);
            ProducerBox.SelectedIndex = (int)(selected.ProducerId - 1);
            TypeBox.SelectedIndex = (int)(selected.CategoryId - 1);
            UnitBox.SelectedIndex = (int)(selected.UnitId - 1);
            discountBox.Text = selected.Discount.ToString();
            AmountBox.Text = selected.Amount.ToString();
            DescriptionBox.Text = selected.Description;
            ImageName = selected.Picture;
        }
        private void LoadInfo()
        {
            List<Provider> Providers = db.Providers.ToList();
            foreach (var Provider in Providers)
            {
                ProviderBox.Items.Add(Provider.Name);
            }

            List<Producer> Producers = db.Producers.ToList();
            foreach (var Producer in Producers)
            {
                ProducerBox.Items.Add(Producer.Name);
            }

            List<Category> types = db.Categories.ToList();
            foreach (var type in types)
            {
                TypeBox.Items.Add(type.Name);
            }

            List<Unit> units = db.Units.ToList();
            foreach (var unit in units)
            {
                UnitBox.Items.Add(unit.Unit1);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow(currentUser);
            mainWindow.Show();
            this.Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleBox.Text;
            string name = NameBox.Text;
            string description = DescriptionBox.Text;
            int price = int.Parse(PriceBox.Text);
            int Amount = int.Parse(AmountBox.Text);
            int discount = int.Parse(discountBox.Text);
            int Provider = ProviderBox.SelectedIndex + 1;
            int unit = UnitBox.SelectedIndex + 1;
            int Producer = ProducerBox.SelectedIndex + 1;
            int type = TypeBox.SelectedIndex + 1;

            if (string.IsNullOrEmpty(article))
            {
                MessageBox.Show("Введите автикул");
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название");
                return;
            }

            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Введите описнаие");
                return;
            }

            if (price == null || price < 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            if (Amount == null || Amount < 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            if (discount == null || discount < 0 || discount > 100)
            {
                MessageBox.Show("Введите корректную скидку");
                return;
            }

            if (type == null)
            {
                MessageBox.Show("Выберите тип");
                return;
            }

            if (Provider == null)
            {
                MessageBox.Show("Выберите поставщика");
                return;
            }

            if (unit == null)
            {
                MessageBox.Show("Выберите единицу измерения");
                return;
            }

            if (Producer == null)
            {
                MessageBox.Show("Выберите производителя");
                return;
            }


            if (selected == null)
            {
                Product product = new Product
                {
                    Article = article,
                    Name = name,
                    UnitId = unit,
                    Price = price,
                    ProviderId = Provider,
                    ProducerId = Producer,
                    CategoryId = type,
                    Discount = discount,
                    Description = description,
                    Amount = Amount,
                    Picture = ImageName
                };

                this.Tag = product;
                this.DialogResult = true;
            }

            else
            {
                selected.Article = article;
                selected.Name = name;
                selected.UnitId = unit;
                selected.Price = price;
                selected.ProviderId = Provider;
                selected.ProducerId = Producer;
                selected.CategoryId = type;
                selected.Discount = discount;
                selected.Description = description;
                selected.Amount = Amount;
                selected.Picture = ImageName;

                this.Tag = selected;
                this.DialogResult = true;
            }
        }

        private void PhotoBox_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = false;
            openFileDialog.Filter = "Изображения(*.png; *.jpg)| *.png; *.jpg";

            if (openFileDialog.ShowDialog() == true)
            {
                string path = openFileDialog.FileName;
                ImageName = Path.GetFileName(path);

            }
        }
    }
}
