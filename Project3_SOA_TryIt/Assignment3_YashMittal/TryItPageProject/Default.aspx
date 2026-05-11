<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TryItPageProject.Default" ValidateRequest="false" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Assignment 3 - TryIt Page</title>
</head>
<body style="font-family: Arial; padding: 20px;">
    <form id="form1" runat="server">
        <div>
            <h1>Travel Booking App - Service Testing (TryIt)</h1>
            <p>Developer: Yash Mittal</p> 

            <!-- SERVICE 1: WordFilter -->
            <div style="border:2px solid #000; padding:15px; margin-bottom:20px; background-color:#f9f9f9;">
                <h3>1. WordFilter Service (WSDL)</h3>
                <p><b>(A) Description:</b> Removes XML/HTML tags and specific stop words (a, an, the, etc.) from input text.</p>
                <p><b>(B) URL:</b> http://localhost:44326/Service1.asmx</p>
                <p><b>(C) Method Signature:</b> string WordFilter(string str)</p>
                
                <b>(D) Input Text:</b><br />
                <asp:TextBox ID="txtFilterInput" runat="server" Width="400px"></asp:TextBox><br /><br />
                
                <b>(E)</b> <asp:Button ID="btnFilter" runat="server" Text="Invoke WordFilter" OnClick="btnFilter_Click" /><br /><br />
                
                <b>(F) Output:</b> <asp:Label ID="lblFilterOutput" runat="server" ForeColor="Blue" Font-Bold="true"></asp:Label>
            </div>

            <!-- SERVICE 2: WordCount -->
            <div style="border:2px solid #000; padding:15px; margin-bottom:20px; background-color:#f0f7f0;">
                <h3>2. WordCount Service (REST)</h3>
                <p><b>(A) Description:</b> Analyzes a string and returns a JSON object containing the frequency of each word.</p>
                <p><b>(B) URL:</b> http://localhost:44332/api/wordcount/{text}</p>
                <p><b>(C) Method Signature:</b> string GetWordCount(string text)</p>
                
                <b>(D) Input Text:</b><br />
                <asp:TextBox ID="txtCountInput" runat="server" Width="400px"></asp:TextBox><br /><br />
                
                <b>(E)</b> <asp:Button ID="btnCount" runat="server" Text="Invoke WordCount" OnClick="btnCount_Click" /><br /><br />
                
                <b>(F) Output (JSON):</b> <asp:Label ID="lblCountOutput" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>
            </div>

            <!-- SERVICE 3: CurrencyConverter -->
            <div style="border:2px solid #000; padding:15px; margin-bottom:20px; background-color:#f0f0f7;">
                <h3>3. CurrencyConverter Service (REST - Elective)</h3>
                <p><b>(A) Description:</b> Converts travel budget amounts between USD, EUR, and GBP.</p>
                <p><b>(B) URL:</b> http://localhost:44394/api/currency/{amount}/{from}/{to}</p>
                <p><b>(C) Method Signature:</b> decimal GetConvertedAmount(decimal amount, string from, string to)</p>
                
                <b>(D) Inputs:</b><br />
                Amount: <asp:TextBox ID="txtAmount" runat="server" Width="80px"></asp:TextBox> 
                From (e.g. USD): <asp:TextBox ID="txtFrom" runat="server" Width="60px"></asp:TextBox>
                To (e.g. EUR): <asp:TextBox ID="txtTo" runat="server" Width="60px"></asp:TextBox><br /><br />
                
                <b>(E)</b> <asp:Button ID="btnCurrency" runat="server" Text="Invoke CurrencyConverter" OnClick="btnCurrency_Click" /><br /><br />
                
                <b>(F) Output:</b> <asp:Label ID="lblCurrencyOutput" runat="server" ForeColor="DarkSlateBlue" Font-Bold="true"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>