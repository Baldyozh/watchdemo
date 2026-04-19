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
using watchdemo.Models;
using watchdemo.Views;
using Microsoft.EntityFrameworkCore;

namespace watchdemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MyContext db = new MyContext();
        private User currentUser;
        private bool RiseSort = true;
        private bool DownSort = false;
        public MainWindow(User user)
        {
            InitializeComponent();
            LoadProducts();
            currentUser = user;

            if (currentUser == null)
            {
                currentUser = new User();
                currentUser.Fullname = "Гость";
                currentUser.RoleId = 3;
            }

            if (currentUser.RoleId == 3)
            {
                AddButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
                SearchBox.Visibility = Visibility.Collapsed;
                SearchLabel.Visibility = Visibility.Collapsed;
                UpOrder.Visibility = Visibility.Collapsed;
                DownOrder.Visibility = Visibility.Collapsed;
                ProviderBox.Visibility = Visibility.Collapsed;
            }

            if (currentUser.RoleId == 2)
            {
                AddButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
            }

            NameBox.Text = currentUser.Fullname;
            RoleBox.Text = db.Roles.Where(q => q.Id == currentUser.RoleId).FirstOrDefault().Name;

            ProviderBox.Items.Add("Все поставщики");
            ProviderBox.SelectedIndex = 0;
            List<Provider> Providers = db.Providers.ToList();
            foreach (var Provider in Providers)
            {
                ProviderBox.Items.Add(Provider.Name);
            }
        }

        private void LoadProducts()
        {
            ListBox.Items.Clear();
            string serachedtext = SearchBox.Text.ToLower();

            List<Product> products = db.Products
                .Include(q => q.Category)
                .Include(q => q.Producer)
                .Include(q => q.Provider)
                .Include(q => q.Unit)
                .ToList();

            if (!string.IsNullOrEmpty(serachedtext))
            {
                products = products.Where(q => q.Name.ToLower().Contains(serachedtext) == true
                || q.Description.ToLower().Contains(serachedtext) == true
                || q.Category.Name.ToLower().Contains(serachedtext)).ToList();
            }

            if (ProviderBox.SelectedIndex != 0)
            {
                products = products.Where(q => q.ProviderId == ProviderBox.SelectedIndex).ToList();
            }

            if (RiseSort)
            {
                products = products.OrderBy(q => q.Amount).ToList();
            }

            if (DownSort)
            {
                products = products.OrderByDescending(q => q.Amount).ToList();
            }


            foreach (var product in products)
            {
                ProductController productController = new ProductController(product);
                ListBox.Items.Add(productController);
            }
        }



        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationWindow authorizationWindow = new AuthorizationWindow();
            authorizationWindow.Show();
            this.Close();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts();
        }

        private void ProviderBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void UpOrder_Checked(object sender, RoutedEventArgs e)
        {
            RiseSort = true;
            DownSort = false;
            LoadProducts();
        }

        private void DownOrder_Checked(object sender, RoutedEventArgs e)
        {
            RiseSort = false;
            DownSort = true;
            LoadProducts();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            ProductController productController = ListBox.SelectedItem as ProductController;
            Product product = productController.DataContext as Product;

            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
                LoadProducts();
            }
            else
            {
                MessageBox.Show("Выберите объект");
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddEditWindow addEditWindow = new AddEditWindow(null, currentUser);
            addEditWindow.ShowDialog();

            if (addEditWindow.Tag != null)
            {
                Product newProduct = addEditWindow.Tag as Product;
                db.Products.Add(newProduct);
                db.SaveChanges();
                LoadProducts();
            }
        }

        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ProductController productController = ListBox.SelectedItem as ProductController;
            Product product = productController.DataContext as Product;
            if (currentUser.RoleId != 1)
            {
                return;
            }
            AddEditWindow addEditWindow = new AddEditWindow(product, currentUser);
            addEditWindow.ShowDialog();

            if (addEditWindow.Tag != null)
            {
                db.Update(product);
                db.SaveChanges();
                LoadProducts();
            }
        }
    }
}