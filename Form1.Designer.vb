<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.label9 = New System.Windows.Forms.Label()
        Me.label8 = New System.Windows.Forms.Label()
        Me.label7 = New System.Windows.Forms.Label()
        Me.label6 = New System.Windows.Forms.Label()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label4 = New System.Windows.Forms.Label()
        Me.label3 = New System.Windows.Forms.Label()
        Me.label2 = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnCompute = New System.Windows.Forms.Button()
        Me.txtChange = New System.Windows.Forms.RichTextBox()
        Me.txtAmountPaid = New System.Windows.Forms.RichTextBox()
        Me.txtGrandTotal = New System.Windows.Forms.RichTextBox()
        Me.txtSubTotal = New System.Windows.Forms.RichTextBox()
        Me.txtQuantity = New System.Windows.Forms.RichTextBox()
        Me.txtPrice = New System.Windows.Forms.RichTextBox()
        Me.cboDisc = New System.Windows.Forms.ComboBox()
        Me.cboItem = New System.Windows.Forms.ComboBox()
        Me.txtCustomerName = New System.Windows.Forms.RichTextBox()
        Me.richTextBox8 = New System.Windows.Forms.RichTextBox()
        Me.SuspendLayout()
        '
        'label9
        '
        Me.label9.AutoSize = True
        Me.label9.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label9.Location = New System.Drawing.Point(331, 508)
        Me.label9.Name = "label9"
        Me.label9.Size = New System.Drawing.Size(82, 24)
        Me.label9.TabIndex = 46
        Me.label9.Text = "Change:"
        '
        'label8
        '
        Me.label8.AutoSize = True
        Me.label8.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label8.Location = New System.Drawing.Point(290, 457)
        Me.label8.Name = "label8"
        Me.label8.Size = New System.Drawing.Size(123, 24)
        Me.label8.TabIndex = 45
        Me.label8.Text = "Amount Paid:"
        '
        'label7
        '
        Me.label7.AutoSize = True
        Me.label7.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.Location = New System.Drawing.Point(298, 399)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(118, 24)
        Me.label7.TabIndex = 44
        Me.label7.Text = "Grand Total: "
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label6.Location = New System.Drawing.Point(277, 349)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(136, 24)
        Me.label6.TabIndex = 43
        Me.label6.Text = "Discount Type:"
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label5.Location = New System.Drawing.Point(323, 294)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(90, 24)
        Me.label5.TabIndex = 42
        Me.label5.Text = "SubTotal:"
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.Location = New System.Drawing.Point(330, 245)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(83, 24)
        Me.label4.TabIndex = 41
        Me.label4.Text = "Quantity:"
        '
        'label3
        '
        Me.label3.AutoSize = True
        Me.label3.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label3.Location = New System.Drawing.Point(355, 197)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(58, 24)
        Me.label3.TabIndex = 40
        Me.label3.Text = "Price:"
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label2.Location = New System.Drawing.Point(363, 153)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(50, 24)
        Me.label2.TabIndex = 39
        Me.label2.Text = "Item:"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.Location = New System.Drawing.Point(264, 101)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(152, 24)
        Me.label1.TabIndex = 38
        Me.label1.Text = "Customer Name:"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(555, 559)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(105, 54)
        Me.btnClear.TabIndex = 37
        Me.btnClear.Text = "CLEAR"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnCompute
        '
        Me.btnCompute.Location = New System.Drawing.Point(407, 559)
        Me.btnCompute.Name = "btnCompute"
        Me.btnCompute.Size = New System.Drawing.Size(105, 54)
        Me.btnCompute.TabIndex = 36
        Me.btnCompute.Text = "COMPUTE"
        Me.btnCompute.UseVisualStyleBackColor = True
        '
        'txtChange
        '
        Me.txtChange.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange.Location = New System.Drawing.Point(451, 508)
        Me.txtChange.Name = "txtChange"
        Me.txtChange.Size = New System.Drawing.Size(327, 28)
        Me.txtChange.TabIndex = 35
        Me.txtChange.Text = ""
        '
        'txtAmountPaid
        '
        Me.txtAmountPaid.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmountPaid.Location = New System.Drawing.Point(450, 457)
        Me.txtAmountPaid.Name = "txtAmountPaid"
        Me.txtAmountPaid.Size = New System.Drawing.Size(327, 28)
        Me.txtAmountPaid.TabIndex = 34
        Me.txtAmountPaid.Text = ""
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal.Location = New System.Drawing.Point(451, 399)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.Size = New System.Drawing.Size(327, 28)
        Me.txtGrandTotal.TabIndex = 33
        Me.txtGrandTotal.Text = ""
        '
        'txtSubTotal
        '
        Me.txtSubTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(450, 294)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.Size = New System.Drawing.Size(327, 28)
        Me.txtSubTotal.TabIndex = 32
        Me.txtSubTotal.Text = ""
        '
        'txtQuantity
        '
        Me.txtQuantity.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantity.Location = New System.Drawing.Point(450, 245)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(327, 28)
        Me.txtQuantity.TabIndex = 31
        Me.txtQuantity.Text = ""
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(450, 197)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(327, 28)
        Me.txtPrice.TabIndex = 30
        Me.txtPrice.Text = ""
        '
        'cboDisc
        '
        Me.cboDisc.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDisc.FormattingEnabled = True
        Me.cboDisc.Items.AddRange(New Object() {"Senior", "PWD", "No Discount"})
        Me.cboDisc.Location = New System.Drawing.Point(451, 345)
        Me.cboDisc.Name = "cboDisc"
        Me.cboDisc.Size = New System.Drawing.Size(322, 28)
        Me.cboDisc.TabIndex = 29
        '
        'cboItem
        '
        Me.cboItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboItem.FormattingEnabled = True
        Me.cboItem.Items.AddRange(New Object() {"Bag", "Shoes", "Clothes", "Slippers"})
        Me.cboItem.Location = New System.Drawing.Point(450, 149)
        Me.cboItem.Name = "cboItem"
        Me.cboItem.Size = New System.Drawing.Size(327, 28)
        Me.cboItem.TabIndex = 28
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomerName.Location = New System.Drawing.Point(450, 101)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(327, 28)
        Me.txtCustomerName.TabIndex = 27
        Me.txtCustomerName.Text = ""
        '
        'richTextBox8
        '
        Me.richTextBox8.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.richTextBox8.Location = New System.Drawing.Point(71, 50)
        Me.richTextBox8.Name = "richTextBox8"
        Me.richTextBox8.Size = New System.Drawing.Size(934, 582)
        Me.richTextBox8.TabIndex = 47
        Me.richTextBox8.Text = ""
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1061, 679)
        Me.Controls.Add(Me.label9)
        Me.Controls.Add(Me.label8)
        Me.Controls.Add(Me.label7)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.label5)
        Me.Controls.Add(Me.label4)
        Me.Controls.Add(Me.label3)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCompute)
        Me.Controls.Add(Me.txtChange)
        Me.Controls.Add(Me.txtAmountPaid)
        Me.Controls.Add(Me.txtGrandTotal)
        Me.Controls.Add(Me.txtSubTotal)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.cboDisc)
        Me.Controls.Add(Me.cboItem)
        Me.Controls.Add(Me.txtCustomerName)
        Me.Controls.Add(Me.richTextBox8)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents label9 As Label
    Private WithEvents label8 As Label
    Private WithEvents label7 As Label
    Private WithEvents label6 As Label
    Private WithEvents label5 As Label
    Private WithEvents label4 As Label
    Private WithEvents label3 As Label
    Private WithEvents label2 As Label
    Private WithEvents label1 As Label
    Private WithEvents btnClear As Button
    Private WithEvents btnCompute As Button
    Private WithEvents txtChange As RichTextBox
    Private WithEvents txtAmountPaid As RichTextBox
    Private WithEvents txtGrandTotal As RichTextBox
    Private WithEvents txtSubTotal As RichTextBox
    Private WithEvents txtQuantity As RichTextBox
    Private WithEvents txtPrice As RichTextBox
    Private WithEvents cboDisc As ComboBox
    Private WithEvents cboItem As ComboBox
    Private WithEvents txtCustomerName As RichTextBox
    Private WithEvents richTextBox8 As RichTextBox
End Class
