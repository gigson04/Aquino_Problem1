Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate the ComboBox with beverage options
        cmbBeverage.Items.AddRange(New String() {"Espresso", "Latte", "Cappuccino", "Americano", "Mocha"})
    End Sub

    Private Sub btnPlaceOrder_Click(sender As Object, e As EventArgs) Handles btnPlaceOrder.Click
        Try
            ' 1. Validate customer name
            If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
                MessageBox.Show("Please enter the customer's name.", "Input Error")
                Exit Sub
            End If

            If cmbBeverage.SelectedIndex = -1 Then
                MessageBox.Show("Please select a beverage.", "Input Error")
                Exit Sub
            End If

            Dim quantity As Integer = Convert.ToInt32(numQuantity.Value)
            If quantity <= 0 Then
                MessageBox.Show("Quantity must be greater than zero.", "Input Error")
                Exit Sub
            End If


            Dim price As Decimal
            Select Case cmbBeverage.SelectedItem.ToString()
                Case "Espresso"
                    price = 120
                Case "Latte"
                    price = 150
                Case "Cappuccino"
                    price = 160
                Case "Americano"
                    price = 130
                Case "Mocha"
                    price = 170
                Case Else
                    price = 0
            End Select

            ' 5. Perform calculations
            Dim subtotal As Decimal = price * quantity
            Dim discount As Decimal = 0

            If chkDiscount.Checked Then
                discount = subtotal * 0.1D
            End If

            Dim finalTotal As Decimal = subtotal - discount

            ' 6. Display results in labels
            lblSubtotal.Text = "Subtotal: ₱" & subtotal.ToString("N2")
            lblDiscount.Text = "Discount: ₱" & discount.ToString("N2")
            lblTotal.Text = "Final Total: ₱" & finalTotal.ToString("N2")

            ' 7. Show confirmation message
            MessageBox.Show("Order for " & txtCustomerName.Text &
                            " submitted. Total: ₱" & finalTotal.ToString("N2"),
                            "Order Confirmed")

        Catch ex As Exception
            ' Error handling
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error")
        End Try
    End Sub

End Class
