using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaPOS
{
    public class InputDialogWindow : Window
    {
        public string? Resultado { get; private set; }

        public InputDialogWindow(string mensaje, string valorDefault = "")
        {
            Title = "Ingrese un valor";
            Width = 400;
            Height = 180;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            var grid = new Grid();
            grid.Margin = new Thickness(20);
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var lblMensaje = new TextBlock { Text = mensaje, FontSize = 14, Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(lblMensaje, 0);

            var txtInput = new TextBox { Height = 35, FontSize = 14, Padding = new Thickness(5), Text = valorDefault };
            Grid.SetRow(txtInput, 1);

            var stackBotones = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 15, 0, 0) };
            Grid.SetRow(stackBotones, 2);

            var btnAceptar = new Button { Content = "Aceptar", Width = 100, Height = 35, Margin = new Thickness(0, 0, 10, 0), Background = Brushes.Green, Foreground = Brushes.White };
            btnAceptar.Click += (s, e) => { Resultado = txtInput.Text; DialogResult = true; Close(); };

            var btnCancelar = new Button { Content = "Cancelar", Width = 100, Height = 35, Background = Brushes.Gray, Foreground = Brushes.White };
            btnCancelar.Click += (s, e) => { DialogResult = false; Close(); };

            stackBotones.Children.Add(btnAceptar);
            stackBotones.Children.Add(btnCancelar);

            grid.Children.Add(lblMensaje);
            grid.Children.Add(txtInput);
            grid.Children.Add(stackBotones);

            Content = grid;
        }
    }
}