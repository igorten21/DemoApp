using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DemoApp.Views
{
    public partial class MainWindow : Window
    {
        // Стандартный конструктор (нужен для дизайнера Avalonia)
        public MainWindow()
        {
            InitializeComponent();
        }

        // Конструктор, принимающий данные после авторизации
        public MainWindow(string role, string fullName)
        {
            InitializeComponent();
            
            // Устанавливаем DataContext для привязки ФИО и кнопки выхода
            DataContext = new MainWindowViewModel(role, fullName, this);
        }
    }

    // Простой класс для обработки данных на главной форме
    public class MainWindowViewModel
    {
        public string UserFullName { get; set; }
        private Window _window;

        public MainWindowViewModel(string role, string fullName, Window window)
        {
            UserFullName = $"{fullName} ({role})";
            _window = window;
        }

        // Этот метод сработает при нажатии кнопки "Выход"
        public void LogoutCommand()
        {
            var login = new LoginWindow();
            login.Show();
            _window.Close();
        }
    }
}