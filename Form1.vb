Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged

    End Sub

    Private Sub cboItem_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboItem.SelectedIndexChanged
        If cboItem.Text = "Bag" Then
            txtPrice.Text = 1000
        ElseIf cboItem.Text = "Shoes" Then
            txtPrice.Text = 2500
        ElseIf cboItem.Text = "Clothes" Then
            txtPrice.Text = 1200
        ElseIf cboItem.Text = "Slippers" Then
            txtPrice.Text = 800
        End If
    End Sub

    Private Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        txtSubTotal.Text = Val(txtQuantity.Text) * Val(txtPrice.Text)
    End Sub

    Private Sub cboDisc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDisc.SelectedIndexChanged
        Dim discount As Double
        If cboDisc.Text = "Senior" Then
            discount = Val(txtSubTotal.Text) * 0.2
            txtGrandTotal.Text = Val(txtSubTotal.Text) - discount
        ElseIf cboDisc.Text = "PWD" Then
            discount = Val(txtSubTotal.Text) * 0.15
            txtGrandTotal.Text = Val(txtSubTotal.Text) - discount
        Else
            txtGrandTotal.Text = Val(txtSubTotal.Text)
        End If
    End Sub

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        If Val(txtAmountPaid.Text) < Val(txtGrandTotal.Text) Then
            MsgBox("Insufficient Payment", MsgBoxStyle.Exclamation)
        Else
            txtChange.Text = Val(txtAmountPaid.Text) - Val(txtGrandTotal.Text)
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtAmountPaid.Text = ""
        txtChange.Text = ""
        txtCustomerName.Text = ""
        txtGrandTotal.Text = ""
        txtPrice.Text = ""
        txtQuantity.Text = ""
        txtSubTotal.Text = ""
        cboDisc.Text = ""
        cboItem.Text = ""
        MsgBox("Form Cleared", MsgBoxStyle.Information)

    End Sub
End Class
