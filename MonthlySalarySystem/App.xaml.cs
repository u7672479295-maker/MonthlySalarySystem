using System.Windows;
using CMCS;
using MonthlySalarySystem.Models;

namespace MonthlySalarySystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Create repository instance (shared data)
            var repo = new ClaimStatus();

            // Open Lecturer view window
            new LecturerViews(repo).Show();

            // To test the Manager view instead, comment the above line and uncomment below:
            // new ManagerView(repo).Show();
        }
    }
}
