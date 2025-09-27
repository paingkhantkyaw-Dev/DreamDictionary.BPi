using Newtonsoft.Json;

namespace DreamDictionaryUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            HttpClient httpClient = new HttpClient();

            var response = httpClient.GetAsync("https://localhost:7289/api/Dream/Number_list").Result;

            if (response.IsSuccessStatusCode)
            {
                string json = response.Content.ReadAsStringAsync().Result;

                var dreamList = JsonConvert.DeserializeObject<List<Blogheader>>(json);
                dreamList.Insert(0, new Blogheader
                {
                    BlogId = 0,
                    BlogTitle = "--Select One---"

                });
                cbo.DataSource = dreamList;
                cbo.DisplayMember = "BlogTitle";
                cbo.ValueMember = "BlogId";



            }
        }

        public class Response
        {
            public Blogheader[] BlogHeader { get; set; }
            public Blogdetail[] BlogDetail { get; set; }
        }

        public class Blogheader
        {
            public int BlogId { get; set; }
            public string BlogTitle { get; set; }
        }

        public class Blogdetail
        {
            public int BlogDetailId { get; set; }
            public int BlogId { get; set; }
            public string BlogContent { get; set; }
        }

        private void Rtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo.SelectedItem is Blogheader selected)
            {

                Rtb.Clear();
                int selectedId = selected.BlogId;



                Rtb.Text = "Loading details...";

                HttpClient client = new HttpClient();
                var response = client.GetAsync($"https://localhost:7289/api/Dream/Number_list/{selected.BlogId}").Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    var blogDetails = JsonConvert.DeserializeObject<List<Blogdetail>>(json);

                    if (blogDetails != null && blogDetails.Any())
                    {
                        Rtb.Clear();
                        foreach (var detail in blogDetails)
                        {
                            Rtb.AppendText($" {detail.BlogDetailId}  \t ({detail.BlogContent})\r\n\n");
                        }
                    }



                }

                if (cbo.ValueMember is null)
                {
                    MessageBox.Show("API returned an error: " + response.StatusCode);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
