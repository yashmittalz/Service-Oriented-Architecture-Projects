<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyBrowser.aspx.cs" Inherits="Assignment1Client.MyBrowser" ValidateRequest="false"  %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Simple Web Browser</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; margin: 20px;">
            <h2>Task 4: Simple Web Browser</h2>
            
            <p>Enter URL (e.g., http://www.google.com):</p>
            
            <!-- URL Input -->
            <asp:TextBox ID="txtUrl" runat="server" Width="400px" placeholder="http://..."></asp:TextBox>
            <asp:Button ID="btnGo" runat="server" Text="Go" OnClick="btnGo_Click" />
            
            <br /><br />
            
            <!-- The "Window" to display content -->
            <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Height="500px" Width="800px"></asp:TextBox>
            
            <hr />

            <!-- Sub-Question 1: Calculator -->
            <h3>Calculator</h3>
            <asp:TextBox ID="txtCalcNum1" runat="server" placeholder="Number 1"></asp:TextBox>
            <asp:DropDownList ID="ddlCalcOp" runat="server">
                <asp:ListItem Text="+" Value="+"></asp:ListItem>
                <asp:ListItem Text="-" Value="-"></asp:ListItem>
                <asp:ListItem Text="*" Value="*"></asp:ListItem>
                <asp:ListItem Text="/" Value="/"></asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtCalcNum2" runat="server" placeholder="Number 2"></asp:TextBox>
            <asp:Button ID="btnCalculate" runat="server" Text="=" OnClick="btnCalculate_Click" />
            <asp:Label ID="lblCalcResult" runat="server" Text="Result: " Font-Bold="true"></asp:Label>

            <hr />

            <!-- Sub-Question 2: Encryption -->
            <h3>Encryption Service</h3>
            <p>Service: http://venus.sod.asu.edu/WSRepository/Services/EncryptionWcf/Service.svc</p>
            <asp:TextBox ID="txtEncryptInput" runat="server" placeholder="Enter text"></asp:TextBox>
            <asp:Button ID="btnEncrypt" runat="server" Text="Encrypt" OnClick="btnEncrypt_Click" />
            <asp:Button ID="btnDecrypt" runat="server" Text="Decrypt" OnClick="btnDecrypt_Click" />
            <br />
            <asp:Label ID="lblEncryptResult" runat="server" Text="Result: " Font-Bold="true"></asp:Label>
        </div>
    </form>
</body>
</html>
