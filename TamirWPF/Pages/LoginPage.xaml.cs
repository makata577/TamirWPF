using ApiInterface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TamirExpressModel;
using UsersAccess;

namespace TamirWPF.Pages
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUser.Text;
            string password = txtPassword.Password;
            string email = txtEmail.Text;
            // לפחות שני תווים בשם משתמש
            if (!Regex.IsMatch(username, @"^[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Username must contain at least 2 English letters");
                return;
            }
            // לפחות 5 תווים אותיות מספרים ותו מיוחד
            if (!Regex.IsMatch(password, @"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{5,}$"))
            {
                MessageBox.Show("Password must contain at least 5 characters, including special characters and numbers");
                return;
            }
            // (@gmail.com-אימייל חוקי (מסתיים ב
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Invalid Email");
                return;
            }
            // Login
            ApiService service = new ApiService();
            Users u = new Users() { Email = email, User = username, Password = password };
            int ans = await service.Login(u);
            if (ans == 1)
            { MessageBox.Show("Login Successful"); NavigationService.Navigate(new ProfilePage()); }
            else
                MessageBox.Show("Login Failed");
        }

        private async void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUser.Text;
            string password = txtPassword.Password;
            string email = txtEmail.Text;
            //בדיקת שם משתמש
            if (!Regex.IsMatch(username, @"^[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Username must contain at least 2 English letters");
                return;
            }
            // בדיקת סיסמה
            if (!Regex.IsMatch(password, @"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{5,}$"))
            {
                MessageBox.Show("Password must contain at least 5 characters, a letter, a number and a special character");
                return;
            }
            // בדיקת מייל
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Please enter a valid Gmail address");
                return;
            }
            // Register
            ApiService service = new ApiService();
            Users u = new Users() { Email = email, User = username, Password = password };

            int ans = await service.Register(u);
            if (ans == 1)
            { MessageBox.Show("Register Successful"); NavigationService.Navigate(new ProfilePage()); }
            else
                MessageBox.Show("Register Failed");
        }
    }
}
