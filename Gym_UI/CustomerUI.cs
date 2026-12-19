using GymBL;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Gym_UI
{
    public class CustomerUI:MainWindow
    {
        public CustomerUI()
        {
            InitializeComponent();
        }

        public static void LoadAllCustomers(DataGrid dgAllclients)
        {
            
            dgAllclients.ItemsSource = new CustomerBL().GetCustomers();

            
        }


    }
}