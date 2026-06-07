using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {

        List<User> people = new List<User>();

        public MainWindow()
        {
            InitializeComponent();
        }


        public class User
        {
            public string Name { get; set; }
            public string Phone { get; set; }

            public override string ToString()
            {
                
                return "Name: " + Name + " Phone: " + Phone;
               
            }
        }



        private void Button_Add(object sender, RoutedEventArgs e)
        {

            if (txtName.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Please enter name and phone");
                return;
            }

            User p = new User();

            p.Name = txtName.Text;
            p.Phone = txtPhone.Text;

            people.Add(p);


            listUsers.Items.Add(p);

            txtName.Clear();
            txtPhone.Clear();

            txtName.Focus();
        }


        private void Button_Search(object sender, RoutedEventArgs e)
        {
            string searchName = txtSearch.Text;

            bool found = false;

            foreach (User p in people)
            {

                if (p.Name.ToLower() == searchName.ToLower())
                {
                    txtResult.Text = "Found: " + p.Name + " - " + p.Phone;

                    listUsers.SelectedItem = p;

                    found = true;

                    break;
                }
            }

            if (!found)
            {
                txtResult.Text = "Not Found";
            }

            txtSearch.Clear();
            txtSearch.Focus();

        }



        private void listUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            User p = (User)listUsers.SelectedItem;

            if (p != null)
            {
                txtName.Text = p.Name;
                txtPhone.Text = p.Phone;
            }
        }



        private void Button_Edit(object sender, RoutedEventArgs e)
        {
            User p = (User)listUsers.SelectedItem;

            if (p != null)
            {
                p.Name = txtName.Text;
                p.Phone = txtPhone.Text;

                listUsers.Items.Refresh();

                txtResult.Text = p.Name + " - " + p.Phone;

                txtName.Clear();
                txtPhone.Clear();

                txtName.Focus();

                MessageBox.Show("Updated");
            }
            else
            {
                txtResult.Text = "Please Select User";
            }
        }
    }
}