using System.Windows.Controls;
using csharp_DBCourseWork_sem5.Services;

namespace csharp_DBCourseWork_sem5.Views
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