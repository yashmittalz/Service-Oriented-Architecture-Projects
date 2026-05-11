using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

namespace Assignment1Client
{
    public partial class MyBrowser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text;

            // Simple validation to ensure URL starts with http/https
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            try
            {
                // WebClient is a helper class to download data from the web
                WebClient client = new WebClient();

                // Download the raw HTML string from the URL
                string htmlContent = client.DownloadString(url);

                // Display the content in the text box
                txtContent.Text = htmlContent;
            }
            catch (Exception ex)
            {
                // Handle errors (like 404 Not Found, or no internet)
                txtContent.Text = "Error retrieving page: " + ex.Message;
            }
        }

        // --- CALCULATOR LOGIC ---
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = double.Parse(txtCalcNum1.Text);
                double n2 = double.Parse(txtCalcNum2.Text);
                string op = ddlCalcOp.SelectedValue;
                double res = 0;

                switch (op)
                {
                    case "+": res = n1 + n2; break;
                    case "-": res = n1 - n2; break;
                    case "*": res = n1 * n2; break;
                    case "/":
                        if (n2 == 0) { lblCalcResult.Text = "Cannot divide by zero"; return; }
                        res = n1 / n2; break;
                }
                lblCalcResult.Text = "Result: " + res;
            }
            catch
            {
                lblCalcResult.Text = "Invalid Input";
            }
        }

        // --- ENCRYPTION LOGIC ---
        protected void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                EncryptionServiceRef.ServiceClient client = new EncryptionServiceRef.ServiceClient();
                string result = client.Encrypt(txtEncryptInput.Text);
                lblEncryptResult.Text = "Encrypted: " + result;
            }
            catch (Exception ex)
            {
                lblEncryptResult.Text = "Error: " + ex.Message;
            }
        }

        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                EncryptionServiceRef.ServiceClient client = new EncryptionServiceRef.ServiceClient();
                string result = client.Decrypt(txtEncryptInput.Text);
                lblEncryptResult.Text = "Decrypted: " + result;
            }
            catch (Exception ex)
            {
                lblEncryptResult.Text = "Error: " + ex.Message;
            }
        }
    }
}