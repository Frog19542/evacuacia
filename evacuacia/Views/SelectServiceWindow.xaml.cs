using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace evacuacia
{
    public partial class SelectServiceWindow : Window
    {
        private EvacuaciaContext _context;
        public Service SelectedService { get; private set; }

        public SelectServiceWindow(EvacuaciaContext context)
        {
            InitializeComponent();
            _context = context;
            ServicesGrid.ItemsSource = _context.Services.ToList();
        }

        private void ServicesGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ServicesGrid.SelectedItem is Service service)
            {
                SelectedService = service;
                DialogResult = true;
                Close();
            }
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (ServicesGrid.SelectedItem is Service service)
            {
                SelectedService = service;
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}