using System.Windows.Controls;
using BookStoreGUI.Services;

namespace BookStoreGUI.Views
{
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
            rtbAbout.Document = FlowDocumentLoader.Load(@"Documents\AboutContent.xaml");
        }
    }
}