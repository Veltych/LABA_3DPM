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
using static AAAAAAAAAA.MainWindow;

namespace AAAAAAAAAA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public abstract class Figure
        {
            public Color Color { get; set; }
            public abstract UIElement CreateUIElement(double size = 50);
        }
        public class Circle : Figure
        {
            public override UIElement CreateUIElement(double size = 50)
            {
                return new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = new SolidColorBrush(Color),
                    Margin = new Thickness(5)
                };
            }
        }
        public class Square : Figure
        {
            public override UIElement CreateUIElement(double size = 50)
            {

                return new Rectangle
                {
                    Width = size,
                    Height = size,
                    Fill = new SolidColorBrush(Color),
                    Margin = new Thickness(5)
                };
            }
        }
        public class Triangle : Figure
        {
            public override UIElement CreateUIElement(double size = 50)
            {
                var polygon = new Polygon
                {
                    Points = new PointCollection
                    {
                        new Point(size / 2, 0),
                        new Point(0, size),
                        new Point(size, size)
                    },
                    Fill = new SolidColorBrush(Color),
                    Margin = new Thickness(5),
                    Width = size,
                    Height = size,
                    Stretch = Stretch.Fill
                };
                return polygon;
            }
        }

        public interface IFigureFactory
        {
            Circle CreateCircle();
            Square CreateSquare();
            Triangle CreateTriangle();
        }
        public class RedFactory : IFigureFactory
        {
            public Circle CreateCircle() => new Circle
            {
                Color = Colors.Red
            };
            public Square CreateSquare() => new Square
            {
                Color = Colors.Red
            };
            public Triangle CreateTriangle() => new Triangle
            {
                Color = Colors.Red
            };
        }

        public class GreenFactory : IFigureFactory
        {
            public Circle CreateCircle() => new Circle
            {
                Color = Colors.Green
            };
            public Square CreateSquare() => new Square
            {
                Color = Colors.Green
            };
            public Triangle CreateTriangle() => new Triangle
            {
                Color = Colors.Green
            };
        }

        public class BlueFactory : IFigureFactory
        {
            public Circle CreateCircle() => new Circle
            {
                Color = Colors.Blue
            };
            public Square CreateSquare() => new Square
            {
                Color = Colors.Blue

            };
            public Triangle CreateTriangle() => new Triangle
            {
                Color = Colors.Blue
            };
        }

        private IFigureFactory currentFactory;
        private void Button_Click(object sender,
        EventArgs e)
        {
            if (cmbColor.SelectedItem is ComboBoxItem selectedItem)
            {
                string colorName = selectedItem.Content.ToString();
                switch (colorName)
                {
                    case "красный":
                        currentFactory = new RedFactory();
                        break;
                    case "синий":
                        currentFactory = new BlueFactory();
                        break;
                    case "зелёный":
                        currentFactory = new GreenFactory();
                        break;
                    default:
                        return;

                }
                ShapesCanvas.Children.Clear();

                var circle = currentFactory.CreateCircle();
                var square = currentFactory.CreateSquare();
                var triangle = currentFactory.CreateTriangle();

                var circleElement = circle.CreateUIElement(80);
                var squareElement = square.CreateUIElement(80);
                var triangleElement = triangle.CreateUIElement(80);

                Canvas.SetLeft(circleElement, 50);
                Canvas.SetTop(circleElement, 50);

                Canvas.SetLeft(squareElement, 200);
                Canvas.SetTop(squareElement, 50);

                Canvas.SetLeft(triangleElement, 350);
                Canvas.SetTop(triangleElement, 50);

                ShapesCanvas.Children.Add(circleElement);
                ShapesCanvas.Children.Add(squareElement);
                ShapesCanvas.Children.Add(triangleElement);
            }
        }
    }
}