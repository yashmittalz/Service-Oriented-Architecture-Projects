<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment1Client.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Service Consumer</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; margin: 20px;">
            <h2>Task 3: Service Consumer</h2>
            
            <!-- Temperature Conversion Section -->
            <h3>Temperature Converter</h3>
            <asp:TextBox ID="txtTempInput" runat="server" placeholder="Enter Temp"></asp:TextBox>
            <br /><br />
            <asp:Button ID="btnC2F" runat="server" Text="Convert C to F" OnClick="btnC2F_Click" />
            <asp:Button ID="btnF2C" runat="server" Text="Convert F to C" OnClick="btnF2C_Click" />
            <br /><br />
            <asp:Label ID="lblTempResult" runat="server" Text="Result: " Font-Bold="true"></asp:Label>
            
            <hr />

            <!-- Sorting Section -->
            <h3>Number Sorter</h3>
            <p>Enter numbers separated by commas (e.g., 5,1,9,3)</p>
            <asp:TextBox ID="txtSortInput" runat="server" Width="300px"></asp:TextBox>
            <br /><br />
            <asp:Button ID="btnSort" runat="server" Text="Sort Numbers" OnClick="btnSort_Click" />
            <br /><br />
            <asp:Label ID="lblSortResult" runat="server" Text="Result: " Font-Bold="true"></asp:Label>
        </div>
    </form>
</body>
</html>