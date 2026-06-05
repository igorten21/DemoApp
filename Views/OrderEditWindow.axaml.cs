using Avalonia.Controls;
using Avalonia.Interactivity;
using DemoApp.Data;
using DemoApp.Models;
using System;
using System.Linq;

namespace DemoApp.Views
{
public partial class OrderEditWindow : Window
    {
        private string _editArticle;


        public OrderEditWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        public OrderEditWindow(string articleToEdit)
        {
            InitializeComponent();
            _editArticle = articleToEdit;
            LoadComboBoxes();
            
            ArticleTb.IsEnabled = false;
            LoadOrderData();
        }

        private void LoadComboBoxes()
        {
            using (var db = new AppDbContext())
            {
                StatusCb.ItemsSource = db.OrderStatuses.ToList();
                PickupCb.ItemsSource = db.PickupPoints.ToList();
            }
        }

        private void LoadOrderData()
        {
            using (var db = new AppDbContext())
            {
                var order = db.Orders.Find(_editArticle);
                if (order != null)
                {
                    ArticleTb.Text = order.OrderArticle;
                    OrderDatePicker.SelectedDate = order.OrderDate;
                    DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                    
                    // Установка выбранных элементов в ComboBox
                    StatusCb.SelectedItem = ((System.Collections.Generic.List<OrderStatus>)StatusCb.ItemsSource).FirstOrDefault(s => s.Id == order.StatusId);
                    PickupCb.SelectedItem = ((System.Collections.Generic.List<PickupPoint>)PickupCb.ItemsSource).FirstOrDefault(p => p.Id == order.PickupPointId);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                Order order = _editArticle == null ? new Order() : db.Orders.Find(_editArticle);

                order.OrderArticle = ArticleTb.Text;
                order.OrderDate = OrderDatePicker.SelectedDate?.DateTime ?? DateTime.Now;
                order.DeliveryDate = DeliveryDatePicker.SelectedDate?.DateTime ?? DateTime.Now.AddDays(3);
                order.StatusId = ((OrderStatus)StatusCb.SelectedItem).Id;
                order.PickupPointId = ((PickupPoint)PickupCb.SelectedItem).Id;

                if (_editArticle == null)
                {
                    db.Orders.Add(order);
                }

                db.SaveChanges();
            }
            this.Close();
        }
    }
}