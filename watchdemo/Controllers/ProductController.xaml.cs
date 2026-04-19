using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using watchdemo.Models;
using System.IO;

namespace watchdemo
{
    /// <summary>
    /// Interaction logic for ProductController.xaml
    /// </summary>
    public partial class ProductController : UserControl
    {
        private string projectpath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        public ProductController(Product product)
        {
            InitializeComponent();
            DataContext = product;

            string path;

            if (product.Picture == null)
            {
                path = Path.Combine(projectpath, "Images", "Defaults", "picture.png");
            }
            else
            {
                path = Path.Combine(projectpath, "Images", "Save", product.Picture);
            }

            Uri uri = new Uri(path);
            BitmapImage bitmap = new BitmapImage(uri);
            ImageBox.Source = bitmap;

            if (product.Discount > 15)
            {
                Color color = Color.FromRgb(46, 139, 87);
                discountBrush.Background = new SolidColorBrush(color);
            }

            if (product.Discount >= 1)
            {
                PriceBox.TextDecorations.Add(TextDecorations.Strikethrough);
                PriceBox.Foreground = new SolidColorBrush(Colors.Red);

                NewPriceBox.Text = (product.Price - product.Price * product.Discount / 100).ToString();
            }

            if (product.Amount == 0)
            {
                MainAmountBox.Foreground = new SolidColorBrush(Colors.Cyan);
            }

        }
    }
}
