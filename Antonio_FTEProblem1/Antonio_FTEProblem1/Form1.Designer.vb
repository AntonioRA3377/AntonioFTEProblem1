<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnAdd = New Button()
        btnAnalyze = New Button()
        txtPrice = New TextBox()
        txtArtist = New TextBox()
        comboBoxCategory = New ComboBox()
        btnClear = New Button()
        DataGridView1 = New DataGridView()
        ArtworkTitle = New DataGridViewTextBoxColumn()
        Artist = New DataGridViewTextBoxColumn()
        Catergory = New DataGridViewTextBoxColumn()
        Prices = New DataGridViewTextBoxColumn()
        NumericUpDown1 = New NumericUpDown()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(169, 214)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(104, 26)
        btnAdd.TabIndex = 4
        btnAdd.Text = "Add Artwork"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnAnalyze
        ' 
        btnAnalyze.Location = New Point(347, 214)
        btnAnalyze.Name = "btnAnalyze"
        btnAnalyze.Size = New Size(104, 26)
        btnAnalyze.TabIndex = 5
        btnAnalyze.Text = "Analyze Exhibit"
        btnAnalyze.UseVisualStyleBackColor = True
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(434, 103)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(148, 23)
        txtPrice.TabIndex = 6
        ' 
        ' txtArtist
        ' 
        txtArtist.Location = New Point(237, 103)
        txtArtist.Name = "txtArtist"
        txtArtist.Size = New Size(145, 23)
        txtArtist.TabIndex = 7
        ' 
        ' comboBoxCategory
        ' 
        comboBoxCategory.FormattingEnabled = True
        comboBoxCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        comboBoxCategory.Location = New Point(327, 65)
        comboBoxCategory.Name = "comboBoxCategory"
        comboBoxCategory.Size = New Size(148, 23)
        comboBoxCategory.TabIndex = 8
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(507, 214)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(104, 26)
        btnClear.TabIndex = 9
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {ArtworkTitle, Artist, Catergory, Prices})
        DataGridView1.Location = New Point(169, 246)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(442, 180)
        DataGridView1.TabIndex = 10
        ' 
        ' ArtworkTitle
        ' 
        ArtworkTitle.HeaderText = "Artwork Title"
        ArtworkTitle.Name = "ArtworkTitle"
        ' 
        ' Artist
        ' 
        Artist.HeaderText = "Artist"
        Artist.Name = "Artist"
        ' 
        ' Catergory
        ' 
        Catergory.HeaderText = "Catregory"
        Catergory.Name = "Catergory"
        ' 
        ' Prices
        ' 
        Prices.HeaderText = "Prices"
        Prices.Name = "Prices"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(327, 148)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(148, 23)
        NumericUpDown1.TabIndex = 11
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(NumericUpDown1)
        Controls.Add(DataGridView1)
        Controls.Add(btnClear)
        Controls.Add(comboBoxCategory)
        Controls.Add(txtArtist)
        Controls.Add(txtPrice)
        Controls.Add(btnAnalyze)
        Controls.Add(btnAdd)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnAnalyze As Button
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtArtist As TextBox
    Friend WithEvents comboBoxCategory As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ArtworkTitle As DataGridViewTextBoxColumn
    Friend WithEvents Artist As DataGridViewTextBoxColumn
    Friend WithEvents Catergory As DataGridViewTextBoxColumn
    Friend WithEvents Prices As DataGridViewTextBoxColumn
    Friend WithEvents NumericUpDown1 As NumericUpDown

End Class
