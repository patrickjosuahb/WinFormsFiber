using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Windows.Forms;

namespace CRUDPatrick.Helpers
{
    public static class ApiHelper
    {
        private const string BaseUrl = "http://127.0.0.1:3000";

        // Post the data to the api
        public static async Task SendDataAsync<T>(T model, string endpoint)
        {
            try
            {
                //Convert model to JSON
                string jsonData = JsonConvert.SerializeObject(model);

                //Send POST request
                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(BaseUrl + endpoint, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Data sent successfully!");
                    }
                    else
                    {
                        MessageBox.Show($"Failed to send data. Status: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        /// Get all the data from the api
        public static async Task<DataTable> FetchDataAsDataTableAsync(string endpoint)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(BaseUrl + endpoint);

                    if (!response.IsSuccessStatusCode)
                    {
                        return new DataTable();
                    }

                    string jsonData = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrWhiteSpace(jsonData))
                        return new DataTable();

                    // Deserialize to wrapper
                    var wrapper = JsonConvert.DeserializeObject<ApiResponse>(jsonData);

                    if (wrapper?.data == null)
                        return new DataTable();

                    // Convert data to List
                    var list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(wrapper.data.ToString());

                    if (list == null || list.Count == 0)
                        return new DataTable();

                    return ConvertToDataTable(list);
                }
            }
            catch
            {
                return new DataTable();
            }
        }

        // Helper class to match API response
        public class ApiResponse
        {
            public bool success { get; set; }
            public string message { get; set; }
            public object data { get; set; }
        }

        /// Converts a list of dictionaries to a DataTable.
        private static DataTable ConvertToDataTable(List<Dictionary<string, object>> list)
        {
            DataTable table = new DataTable();

            if (list.Count == 0)
                return table;

            // Create columns
            foreach (var key in list[0].Keys)
            {
                table.Columns.Add(key);
            }

            // Add rows
            foreach (var dict in list)
            {
                var row = table.NewRow();
                foreach (var kv in dict)
                {
                    row[kv.Key] = kv.Value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public static async Task UpdateDataAsync<T>(T model, string endpoint)
        {
            try
            {
                // Convert model to JSON
                string jsonData = JsonConvert.SerializeObject(model);

                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                    // Send PUT request (update)
                    HttpResponseMessage response = await client.PutAsync(BaseUrl + endpoint, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Data updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show($"Failed to update data. Status: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public static async Task DeleteDataAsync(string endpoint)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.DeleteAsync(BaseUrl + endpoint);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Data deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show($"Failed to delete data. Status: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

    }
}
