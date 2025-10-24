using System;
using System.Collections.Generic;
using System.Linq;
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

using System.Linq;
using System.Windows;
using MonthlySalarySystem.Models;

namespace MonthlySalarySystem
{
    public partial class ManagerViews : Window
    {
        private readonly ClaimStatus _repo;
        private readonly DataGrid DataGridClaims; // Fix: Remove duplicate declaration and ensure only one DataGridClaims field

        public ManagerViews(ClaimStatus repo, DataGrid dataGridClaims)
        {
            InitializeComponent();
            _repo = repo;
            DataGridClaims = dataGridClaims;
            RefreshGrid();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void RefreshGrid()
        {
            DataGridClaims.ItemsSource = _repo.GetAll().ToList();
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridClaims.SelectedItem is Claim claim)
            {
                _repo.ApproveClaim(claim.ClaimID);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Please select a claim first.");
            }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridClaims.SelectedItem is Claim claim)
            {
                _repo.RejectClaim(claim.ClaimID);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Please select a claim first.");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid();
        }
    }
}
