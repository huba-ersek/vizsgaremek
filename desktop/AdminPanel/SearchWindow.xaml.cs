using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AdminPanel
{
    /// <summary>
    /// Interaction logic for SearchWindow.xaml
    /// </summary>
    public partial class SearchWindow : Window
    {
        static readonly (string text, RoutedEventHandler? click)[] buttonInfos = [
            ("Következő", null),
            ("Előző", null),
            ("Bezárás", null)
        ];
        readonly string tableName;
        readonly DataGrid mainTable;
        public SearchWindow(string tableName, DataGrid mainTable)
        {
            this.tableName = tableName;
            this.mainTable = mainTable;
            buttonInfos[2].click = (sender, e) => Close();
            InitializeComponent();
        }

        private void SetIntoGrid(UIElement elem, int col, int row)
        {
            Grid.Children.Add(elem);
            Grid.SetColumn(elem, col);
            Grid.SetRow(elem, row);
        }

        private void AddRows(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Grid.RowDefinitions.Add(new RowDefinition()
                {
                    Height = new GridLength(1, GridUnitType.Auto),
                });
            }
        }

        private void AddTextBox(int row, string text)
        {
            var label = new Label()
            {
                Content = text
            };
            var textBox = new TextBox()
            {
                Margin = new Thickness(0, 0, 5, 0)
            };
            SetIntoGrid(label, 0, row);
            SetIntoGrid(textBox, 1, row);
        }

        private void AddSearchBoxes(PropertyInfo[] props)
        {
            foreach (var (row, prop) in props.Index())
            {
                if (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string))
                {
                    AddTextBox(row, prop.Name);
                }
            }
        }

        private static void AddButtons(StackPanel stackPanel)
        {
            foreach (var (text, click) in buttonInfos)
            {
                var button = new Button()
                {
                    Content = text,
                    Padding = new Thickness(15, 5, 15, 5),
                    Margin = new Thickness(10, 0, 0, 0)
                };
                if (click != null)
                    button.Click += click;
                stackPanel.Children.Add(button);
            }
        }

        private void AddButtonsPanel()
        {
            var stackPanel = new StackPanel()
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 10, 5, 0)
            };
            AddButtons(stackPanel);
            SetIntoGrid(stackPanel, 1, Grid.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(stackPanel, 2);
        }

        private PropertyInfo[] GetProperties()
        {
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            var props = set.GetType().GetGenericArguments()[0].GetProperties();
            return props;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var props = GetProperties();
            AddRows(props.Length + 1);
            AddSearchBoxes(props);
            AddButtonsPanel();
        }
    }
}
