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
using static PROSTOHYETA.MainWindow;

namespace PROSTOHYETA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window //FABRICKA METHOD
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

        public abstract class CircleCreator
        {
            public abstract Circle CreateCircle();
        }

        public class RedCircleCreator : CircleCreator
        {
            public override Circle CreateCircle() => new Circle
            {
                Color = Colors.Red
            };
        }

        public class GreenCircleCreator : CircleCreator
        {
            public override Circle CreateCircle() => new Circle
            {
                Color = Colors.Green
            };
        }

        public class BlueCircleCreator : CircleCreator
        {
            public override Circle CreateCircle() => new Circle
            {
                Color = Colors.Blue
            };
        }

        public abstract class SquareCreator
        {
            public abstract Square CreateSquare();
        }

        public class RedSquareCreator : SquareCreator
        {
            public override Square CreateSquare() => new Square
            {
                Color = Colors.Red
            };
        }

        public class GreenSquareCreator : SquareCreator
        {
            public override Square CreateSquare() => new Square
            {
                Color = Colors.Green
            };
        }

        public class BlueSquareCreator : SquareCreator
        {
            public override Square CreateSquare() => new Square
            {
                Color = Colors.Blue
            };
        }

        public abstract class TriangleCreator
        {
            public abstract Triangle CreateTriangle();
        }

        public class RedTriangleCreator : TriangleCreator
        {
            public override Triangle CreateTriangle() => new Triangle
            { 
                Color = Colors.Red
            };
        }

        public class GreenTriangleCreator : TriangleCreator
        {
            public override Triangle CreateTriangle() => new Triangle
            {
                Color = Colors.Green
            };
        }

        public class BlueTriangleCreator : TriangleCreator
        {
            public override Triangle CreateTriangle() => new Triangle
            {
                Color = Colors.Blue
            };
        }

        CircleCreator circleCreator;
        SquareCreator squareCreator;
        TriangleCreator triangleCreator;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmbColor.SelectedItem is ComboBoxItem selectedItem)
            {
                string colorName = selectedItem.Content.ToString();
                switch (colorName)
                {

                    case "красный":
                        circleCreator = new RedCircleCreator();
                        squareCreator = new RedSquareCreator();
                        triangleCreator = new RedTriangleCreator();
                        break;
                    case "синий":
                        circleCreator = new BlueCircleCreator();
                        squareCreator = new BlueSquareCreator();
                        triangleCreator = new BlueTriangleCreator();
                        break;
                    case "зелёный":
                        circleCreator = new GreenCircleCreator();
                        squareCreator = new GreenSquareCreator();
                        triangleCreator = new GreenTriangleCreator();
                        break;
                    default:
                        return;
                }
                ShapesCanvas.Children.Clear();

                var circle = circleCreator.CreateCircle(); 
                var square = squareCreator.CreateSquare(); 
                var triangle = triangleCreator.CreateTriangle(); 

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


