using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment1Client
{
    public partial class Default : System.Web.UI.Page
    {
        // Create an instance of the service proxy
        MyServiceRef.Service1Client proxy = new MyServiceRef.Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnC2F_Click(object sender, EventArgs e)
        {
            try
            {
                int input = int.Parse(txtTempInput.Text);
                int result = proxy.c2f(input);
                lblTempResult.Text = "Result: " + result + " °F";
            }
            catch (Exception)
            {
                lblTempResult.Text = "Error: Please enter a valid integer.";
            }
        }

        protected void btnF2C_Click(object sender, EventArgs e)
        {
            try
            {
                int input = int.Parse(txtTempInput.Text);
                int result = proxy.f2c(input);
                lblTempResult.Text = "Result: " + result + " °C";
            }
            catch (Exception)
            {
                lblTempResult.Text = "Error: Please enter a valid integer.";
            }
        }

        protected void btnSort_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtSortInput.Text;
                string result = proxy.sort(input);
                lblSortResult.Text = "Sorted: " + result;
            }
            catch (Exception ex)
            {
                lblSortResult.Text = "Error: " + ex.Message;
            }
        }

        protected global::System.Web.UI.WebControls.Label lblSortResult;
        protected global::System.Web.UI.WebControls.TextBox txtTempInput;
        protected global::System.Web.UI.WebControls.TextBox txtSortInput;
        protected global::System.Web.UI.WebControls.Label lblTempResult;
    }
}