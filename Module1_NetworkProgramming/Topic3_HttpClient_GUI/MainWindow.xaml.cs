using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using Topic3_HttpClient_GUI.Models;

namespace Topic3_HttpClient_GUI
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient client = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void btnGetData_Click(object sender, RoutedEventArgs e)
        {
            string uri = txtURL.Text;
            try
            {
                HttpResponseMessage response = await client.GetAsync(uri);
                response.EnsureSuccessStatusCode();

                string contentType = response.Content.Headers.ContentType?.MediaType ?? "";

                if (contentType.Contains("application/json"))
                {
                    string json = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var productResponse = JsonSerializer.Deserialize<ProductResponse>(json, options);

                    if (productResponse != null && productResponse.Products != null)
                    {
                        dgJson.ItemsSource = productResponse.Products;
                        dgJson.Visibility = Visibility.Visible;
                        txtContent.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu sản phẩm.");
                    }
                }
                else if (contentType.Contains("text/html"))
                {
                    string html = await response.Content.ReadAsStringAsync();
                    txtContent.Text = html.Trim();
                    txtContent.Visibility = Visibility.Visible;
                    dgJson.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MessageBox.Show($"Content-Type không được hỗ trợ: {contentType}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtContent.Text = string.Empty;
            dgJson.ItemsSource = null;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}