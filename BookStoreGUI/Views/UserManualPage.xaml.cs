using System.Windows.Controls;
using BookStoreGUI.Services;

namespace BookStoreGUI.Views
{
    public partial class UserManualPage : Page
    {
        /// <summary>
        /// Инициализирует страницу руководства и загружает её содержимое.
        /// </summary>
        /// <summary>
        /// Инициализирует страницу руководства и загружает содержимое документа.
        /// </summary>
        public UserManualPage()
        {
            InitializeComponent();
            rtbAbout.Document = FlowDocumentLoader.Load(@"Documents\UserManualContent.xaml");
        }
    }
}
