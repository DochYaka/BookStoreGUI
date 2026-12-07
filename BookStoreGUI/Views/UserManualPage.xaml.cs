using System.Windows.Controls;
using BookStoreGUI.Services;

namespace BookStoreGUI.Views
{
    public partial class UserManualPage : Page
    {
        public UserManualPage()
        {
            InitializeComponent();
            rtbAbout.Document = FlowDocumentLoader.Load(@"Documents\UserManualContent.xaml");
        }
    }
}