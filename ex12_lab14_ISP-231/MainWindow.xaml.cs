using ex12_lab14_ISP_231.Data1;
using System.Globalization;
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

namespace ex12_lab14_ISP_231
{
    
    public partial class MainWindow : Window
    {

        public List<Person_> People = new List<Person_>
        {
            new Person_{Name = "denis", Age = 30},
            new Person_{Name = "vika", Age = 18},
            new Person_{Name = "danara", Age = 17},
            new Person_{Name = "nikita", Age = 19},
        };



        public MainWindow()
        {
            InitializeComponent();
            ListBoxNames.ItemsSource = People;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = ListBoxNames.SelectedItems;
            foreach (var item in selectedItems)
            {
                //MessageBox.Show(item.GetType().ToString());
                var person = (Person_)item;
                MessageBox.Show(person.Name);
            }
        }
    }
}