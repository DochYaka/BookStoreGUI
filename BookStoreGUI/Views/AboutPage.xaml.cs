using System.Windows.Controls;
using BookStoreGUI.Services;

namespace BookStoreGUI.Views
{
    public partial class AboutPage : Page
    {
        /// <summary>
        /// Инициализирует страницу «О программе» и загружает её содержимое.
        /// </summary>
        /// <summary>
        /// Инициализирует страницу «О программе» и загружает содержимое документа.
        /// </summary>
        public AboutPage()
        {
            InitializeComponent();
            rtbAbout.Document = FlowDocumentLoader.Load(@"Documents\AboutContent.xaml");
        }
    }
}
