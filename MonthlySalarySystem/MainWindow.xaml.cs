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


namespace MonthlySalarySystem;

public partial class App : Application
{
    public App()
    {
    }

    protected override void OnStartup(StartupEventArgs e)
    { }

    private var repo = new Models.ClaimStatus();
        // For testing open LecturerView
        new LecturerViews(repo).Show();

    void CallBaseOnStartup(StartupEventArgs e) => base.StartupUri(
            e);

        void NewMethod(StartupEventArgs e)
        {
        CallBaseOnStartup(e);
        }

        void NewMethod1(StartupEventArgs e)
        {
            NewMethod(e);
        }
        // Also allow ManagerView to be opened manually if you want:
        // new ManagerView(repo).Show();
    }
}
