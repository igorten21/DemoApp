using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using DemoApp.Data;
using DemoApp.Models;
using System.Linq;

namespace DemoApp.Views
{
    public partial class OrderWindow : Window
    {
        private string _currentUserRole;
        public OrderWindow() 
        {
            InitializeComponent();
        }

        public OrderWindow(string role)
        {
            InitializeComponent();
            _currentUserRole = role;

            if (role == "Администратор")
            {
                AddBtn.IsVisible = true;
                EditBtn.IsVisible = true;
                DeleteBtn.IsVisible = true;
            }
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                OrdersGrid.ItemsSource = db.Orders
                    .Include(o => o.Status)
                    .Include(o => o.PickupPoint)
                    .ToList();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => LoadData();

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is Order selectedOrder)
            {
                using (var db = new AppDbContext())
                {
                    db.Orders.Remove(selectedOrder);
                    db.SaveChanges();
                }
                LoadData();
            }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new OrderEditWindow();
            editWin.Closed += (s, args) => LoadData(); 
            editWin.ShowDialog(this);
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is Order selectedOrder)
            {
                var editWin = new OrderEditWindow(selectedOrder.OrderArticle);
                editWin.Closed += (s, args) => LoadData();
                editWin.ShowDialog(this);
            }
        }
    }
}