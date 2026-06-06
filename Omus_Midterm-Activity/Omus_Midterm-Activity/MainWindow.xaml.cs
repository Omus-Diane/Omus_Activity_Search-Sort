using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;


namespace Omus_Midterm_Activity
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Item> Items { get; set; }

        public List<Item> Carts { get; set; }

        public class Item
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Description { get; set; }
            public int Price { get; set; }
        }


        public MainWindow()
        {
            InitializeComponent();
            Items = new List<Item>();
            Carts = new List<Item>();
            DataContext = this;
        }

        private void addItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (txtID.Text == "" || txtName.Text == "" || txtDescription.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill in all fiels");
                return;
            }

            Items.Add(new Item
            {
                ProductID = int.Parse(txtID.Text),
                ProductName = txtName.Text,
                Description = txtDescription.Text,
                Price = int.Parse(txtPrice.Text),
            });

            AvailableItemsGrid.Items.Refresh();
            ClearFields();
            ShowAllItems();
            MessageBox.Show("Item successfully added!");
        }

        private void removeButton_Click(object sender, RoutedEventArgs e)
        {
            Item availableItem = AvailableItemsGrid.SelectedItem as Item;

            if (availableItem != null)
            {
                Items.Remove(availableItem);
                AvailableItemsGrid.Items.Refresh();

                MessageBox.Show("Item removed from available items!");
                return;
            }

            Item cartItem = ShoppingCartGrid.SelectedItem as Item;

            if (cartItem != null)
            {
                Carts.Remove(cartItem);

                ShoppingCartGrid.ItemsSource = null;
                ShoppingCartGrid.ItemsSource = Carts;

                MessageBox.Show("Item removed from cart!");
                return;
            }

            MessageBox.Show("Please select an item to remove.");
        }

        private void clearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void addToCartButton_Click(object sender, RoutedEventArgs e)
        {
            Item selectedItem = AvailableItemsGrid.SelectedItem as Item;

            if (selectedItem == null)
            {
                MessageBox.Show("Please select an available item.");
                return;
            }

            Carts.Add(selectedItem);
            Items.Remove(selectedItem);

            AvailableItemsGrid.Items.Refresh();
            ShoppingCartGrid.ItemsSource = null;
            ShoppingCartGrid.ItemsSource = Carts;

            ClearFields();
            MessageBox.Show("Item successfully added to cart!");
        }

        private void ShowAllItems()
        {
            AvailableItemsGrid.ItemsSource = null;
            AvailableItemsGrid.ItemsSource = Items;

            if (txtSearch != null)
            {
                txtSearch.Clear();
            }
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                AvailableItemsGrid.ItemsSource = Items;
                return;
            }

            var filteredItems = Items.Where(item =>
                item.ProductID.ToString().Contains(keyword) ||
                item.ProductName.ToLower().Contains(keyword) ||
                item.Description.ToLower().Contains(keyword)
            ).ToList();

            AvailableItemsGrid.ItemsSource = filteredItems;
        }

        private void cmbSort_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbSort.SelectedItem == null)
                return;

            string selectedSort =
                ((System.Windows.Controls.ComboBoxItem)cmbSort.SelectedItem)
                .Content.ToString();

            switch (selectedSort)
            {
                case "ID Ascending":
                    Items = Items.OrderBy(x => x.ProductID).ToList();
                    break;

                case "ID Descending":
                    Items = Items.OrderByDescending(x => x.ProductID).ToList();
                    break;

                case "Name A-Z":
                    Items = Items.OrderBy(x => x.ProductName).ToList();
                    break;

                case "Name Z-A":
                    Items = Items.OrderByDescending(x => x.ProductName).ToList();
                    break;

                case "Price Low to High":
                    Items = Items.OrderBy(x => x.Price).ToList();
                    break;

                case "Price High to Low":
                    Items = Items.OrderByDescending(x => x.Price).ToList();
                    break;
            }

            AvailableItemsGrid.ItemsSource = null;
            AvailableItemsGrid.ItemsSource = Items;
        }
    }
}
