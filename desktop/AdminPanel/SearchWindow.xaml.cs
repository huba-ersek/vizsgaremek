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
        readonly PropertyInfo[] props;
        public SearchWindow(string tableName, DataGrid mainTable)
        {
            this.tableName = tableName;
            this.mainTable = mainTable;
            props = GetProperties();
            buttonInfos[0].click = (sender, e) => FindNext();
            buttonInfos[1].click = (sender, e) => FindPrevious();
            buttonInfos[2].click = (sender, e) => Close();
            InitializeComponent();
        }

        private static T? FindChild<T>(DependencyObject parent, Predicate<T>? filter = null)
            where T : DependencyObject
        {
            if (parent == null)
                return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T result && filter?.Invoke(result) == true)
                    return result;

                T? descendant = FindChild(child, filter);

                if (descendant != null)
                    return descendant;
            }

            return null;
        }

        private bool FindPredicate(string text)
        {
            foreach (PropertyInfo prop in props)
            {
                var textBox = FindChild<TextBox>(this, item => item.Name == prop.Name);
                if (textBox != null && !text.Contains(textBox.Text))
                {
                    return false;
                }
            }
            return true;
        }

        private void FindNext()
        {
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            if (mainTable.SelectedIndex == -1)
                mainTable.SelectedIndex = 0;
            var (index, item) = set.AsEnumerable().Index().Skip(mainTable.SelectedIndex)
                .FirstOrDefault(item => FindPredicate(item.Item.ToString()!), (-1, string.Empty));
            if (index == -1)
                return;
            mainTable.SelectedIndex = index;
            mainTable.ScrollIntoView(mainTable.SelectedItem);
        }

        private void FindPrevious()
        {
            using var ctx = new FitnessContext();
            var set = ctx.GetSetByTableName(tableName) ?? throw new InvalidDataException("unknown table name");
            if (mainTable.SelectedIndex == -1)
                mainTable.SelectedIndex = mainTable.Items.Count - 1;
            var (index, item) = set.AsEnumerable().Index().Take(mainTable.SelectedIndex)
                .LastOrDefault(item => FindPredicate(item.Item.ToString()!), (-1, string.Empty));
            if (index == -1)
                return;
            mainTable.SelectedIndex = index;
            mainTable.ScrollIntoView(mainTable.SelectedItem);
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
                Margin = new Thickness(0, 0, 5, 0),
                Name = text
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
            AddRows(props.Length + 1);
            AddSearchBoxes(props);
            AddButtonsPanel();
        }
    }
}
