using SistemaPOS.Datos;
using System.Windows;
using System.Windows.Input;

namespace SistemaPOS
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnIniciarSesion_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.",
                    "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var user = db.Usuarios
                        .FirstOrDefault(u => u.NombreUsuario == usuario && u.Password == password);

                    if (user == null)
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.",
                            "Error de autenticación", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MessageBox.Show($"¡Bienvenido {user.NombreCompleto}!",
                        "Login Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Abrir la ventana principal
                    MainWindow menuPrincipal = new MainWindow();
                    menuPrincipal.Show();

                    // Cerrar la ventana de login
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error del sistema", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnIniciarSesion_Click(sender, e);
            }
        }

        private void TxtOlvideContrasena_MouseDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show(
                "Para restablecer tu contraseña, contacta al administrador del sistema.\n\n" +
                "📧 soporte@agudelotech.com\n" +
                "📱 WhatsApp: +57 XXX XXX XXXX",
                "Recuperar Contraseña",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}