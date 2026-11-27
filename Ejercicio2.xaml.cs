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

namespace Ejercicio9_WPF_TextBlock
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            Grid grid = new Grid();

            Button boton = new Button();
            boton.HorizontalAlignment = HorizontalAlignment.Center;
            boton.VerticalAlignment = VerticalAlignment.Center;
            boton.FontWeight = FontWeights.Bold;

            WrapPanel wrapPanel = new WrapPanel();

            TextBlock texto1 = new TextBlock();
            texto1.Text = "Texto verde";
            texto1.Foreground = Brushes.Green;
            texto1.Margin = new Thickness(10);

            TextBlock texto2 = new TextBlock();
            texto2.Text = "Texto azul";
            texto2.Foreground = Brushes.Blue;
            texto2.Margin = new Thickness(10);

            TextBlock texto3 = new TextBlock();
            texto3.Text = "Texto";
            texto3.Margin = new Thickness(10);

            wrapPanel.Children.Add(texto1);
            wrapPanel.Children.Add(texto2);
            wrapPanel.Children.Add(texto3);

            boton.Content = wrapPanel;

            grid.Children.Add(boton);

            Content = grid;
        }
    }
}