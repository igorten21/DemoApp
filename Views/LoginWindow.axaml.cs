using Avalonia.Controls;
using Avalonia.Interactivity;
using DemoApp.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DemoApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // Пытаемся найти пользователя
                    var user = db.Users.Include(u => u.Role)
                        .FirstOrDefault(u => u.Login == LoginTb.Text && u.Password == PasswordTb.Text);

                    if (user != null)
                    {
                        var mainWindow = new MainWindow(user.Role.Name, user.FullName);
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        ErrorText.Text = "Неверный логин или пароль!";
                    }
                }
            }
            catch (System.Exception ex)
            {
                // Если БД не найдена или пароль от БД неверный, приложение не вылетит,
                // а покажет точную причину ошибки прямо на экране!
                ErrorText.Text = "Ошибка БД: " + ex.Message;
            }
        }
        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow("Гость", "Гость");
            mainWindow.Show();
            this.Close();
        }
    }
}