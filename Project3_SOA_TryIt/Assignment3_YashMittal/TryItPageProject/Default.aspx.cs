using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace TryItPageProject
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // 1. WSDL Call Logic
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                // ASSUMPTION: You named your Service Reference "WordFilterRef"
                WordFilterRef.Service1SoapClient proxy = new WordFilterRef.Service1SoapClient();
                string result = proxy.WordFilter(txtFilterInput.Text);
                lblFilterOutput.Text = result;
            }
            catch (Exception ex)
            {
                lblFilterOutput.Text = "Error calling WSDL Service: " + ex.Message;
            }
        }

        // 2. REST Call Logic (WordCount)
        protected async void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Using your provided port 44332
                    string url = "http://localhost:55503/api/wordcount/" + Uri.EscapeDataString(txtCountInput.Text);
                    string result = await client.GetStringAsync(url);
                    lblCountOutput.Text = result;
                }
            }
            catch (Exception ex)
            {
                lblCountOutput.Text = "Error calling REST Service: " + ex.Message;
            }
        }

        // 3. REST Call Logic (CurrencyConverter)
        protected async void btnCurrency_Click(object sender, EventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Using your provided port 44394
                    string url = string.Format("http://localhost:55501/api/currency/{0}/{1}/{2}",
                        txtAmount.Text, txtFrom.Text, txtTo.Text);

                    string result = await client.GetStringAsync(url);
                    lblCurrencyOutput.Text = result;
                }
            }
            catch (Exception ex)
            {
                lblCurrencyOutput.Text = "Error calling Elective Service: " + ex.Message;
            }
        }
    }
}