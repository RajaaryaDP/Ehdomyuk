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

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSub As Label
    Friend WithEvents pnlBrandDivider As Panel
    Friend WithEvents lblBrandDesc As Label
    Friend WithEvents lblBrandFooter As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents lblNim As Label
    Friend WithEvents pnlNimBox As Panel
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents pnlPasswordBox As Panel
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents chkIngatSaya As CheckBox
    Friend WithEvents lnkForgotPassword As LinkLabel
    Friend WithEvents lblError As Label
    Friend WithEvents btnLogin As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlLeft = New Panel()
        lblBrand = New Label()
        lblBrandSub = New Label()
        pnlBrandDivider = New Panel()
        lblBrandDesc = New Label()
        lblBrandFooter = New Label()
        pnlLogin = New Panel()
        chkIngatSaya = New CheckBox()
        lblTitle = New Label()
        lblHint = New Label()
        lblNim = New Label()
        pnlNimBox = New Panel()
        txtNim = New TextBox()
        lblPassword = New Label()
        pnlPasswordBox = New Panel()
        txtPassword = New TextBox()
        chkShowPassword = New CheckBox()
        lnkForgotPassword = New LinkLabel()
        lblError = New Label()
        btnLogin = New Button()
        pnlLeft.SuspendLayout()
        pnlLogin.SuspendLayout()
        pnlNimBox.SuspendLayout()
        pnlPasswordBox.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLeft
        ' 
        pnlLeft.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        pnlLeft.Controls.Add(lblBrandFooter)
        pnlLeft.Controls.Add(lblBrandDesc)
        pnlLeft.Controls.Add(pnlBrandDivider)
        pnlLeft.Controls.Add(lblBrandSub)
        pnlLeft.Controls.Add(lblBrand)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Location = New Point(0, 0)
        pnlLeft.Margin = New Padding(3, 4, 3, 4)
        pnlLeft.Name = "pnlLeft"
        pnlLeft.Size = New Size(400, 747)
        pnlLeft.TabIndex = 1
        ' 
        ' lblBrand
        ' 
        lblBrand.AutoSize = True
        lblBrand.Font = New Font("Georgia", 32.0F, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(46, 256)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(202, 62)
        lblBrand.TabIndex = 0
        lblBrand.Text = "EDOM"
        ' 
        ' lblBrandSub
        ' 
        lblBrandSub.AutoSize = True
        lblBrandSub.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblBrandSub.ForeColor = Color.FromArgb(CByte(214), CByte(226), CByte(220))
        lblBrandSub.Location = New Point(50, 326)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(286, 25)
        lblBrandSub.TabIndex = 1
        lblBrandSub.Text = "Evaluasi Dosen oleh Mahasiswa"
        ' 
        ' pnlBrandDivider
        ' 
        pnlBrandDivider.BackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        pnlBrandDivider.Location = New Point(50, 368)
        pnlBrandDivider.Name = "pnlBrandDivider"
        pnlBrandDivider.Size = New Size(52, 3)
        pnlBrandDivider.TabIndex = 2
        ' 
        ' lblBrandDesc
        ' 
        lblBrandDesc.Font = New Font("Segoe UI", 9.5F)
        lblBrandDesc.ForeColor = Color.FromArgb(CByte(184), CByte(202), CByte(194))
        lblBrandDesc.Location = New Point(50, 386)
        lblBrandDesc.Name = "lblBrandDesc"
        lblBrandDesc.Size = New Size(300, 64)
        lblBrandDesc.TabIndex = 3
        lblBrandDesc.Text = "Portal evaluasi perkuliahan semester aktif bagi mahasiswa, dosen pengampu, dan pengelola akademik."
        ' 
        ' lblBrandFooter
        ' 
        lblBrandFooter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblBrandFooter.AutoSize = True
        lblBrandFooter.Font = New Font("Segoe UI", 8.5F)
        lblBrandFooter.ForeColor = Color.FromArgb(CByte(148), CByte(172), CByte(163))
        lblBrandFooter.Location = New Point(50, 690)
        lblBrandFooter.Name = "lblBrandFooter"
        lblBrandFooter.Size = New Size(256, 20)
        lblBrandFooter.TabIndex = 4
        lblBrandFooter.Text = "Jurusan Teknik Informatika dan Komputer"
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlLogin.Controls.Add(chkIngatSaya)
        pnlLogin.Controls.Add(lblTitle)
        pnlLogin.Controls.Add(lblHint)
        pnlLogin.Controls.Add(lblNim)
        pnlLogin.Controls.Add(pnlNimBox)
        pnlLogin.Controls.Add(lblPassword)
        pnlLogin.Controls.Add(pnlPasswordBox)
        pnlLogin.Controls.Add(chkShowPassword)
        pnlLogin.Controls.Add(lnkForgotPassword)
        pnlLogin.Controls.Add(lblError)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Dock = DockStyle.Fill
        pnlLogin.Location = New Point(400, 0)
        pnlLogin.Margin = New Padding(3, 4, 3, 4)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(629, 747)
        pnlLogin.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Georgia", 22.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(31), CByte(36), CByte(33))
        lblTitle.Location = New Point(84, 132)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(128, 43)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Login"
        ' 
        ' lblHint
        ' 
        lblHint.AutoSize = True
        lblHint.Font = New Font("Segoe UI", 10.0F)
        lblHint.ForeColor = Color.FromArgb(CByte(84), CByte(90), CByte(86))
        lblHint.Location = New Point(86, 186)
        lblHint.Name = "lblHint"
        lblHint.Size = New Size(457, 23)
        lblHint.TabIndex = 1
        lblHint.Text = "Masukkan NIM / NIP dan password akun Anda."
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblNim.ForeColor = Color.FromArgb(CByte(31), CByte(36), CByte(33))
        lblNim.Location = New Point(86, 248)
        lblNim.Name = "lblNim"
        lblNim.Size = New Size(89, 23)
        lblNim.TabIndex = 2
        lblNim.Text = "NIM / NIP"
        ' 
        ' pnlNimBox
        ' 
        pnlNimBox.BackColor = Color.White
        pnlNimBox.Controls.Add(txtNim)
        pnlNimBox.Cursor = Cursors.IBeam
        pnlNimBox.Location = New Point(86, 278)
        pnlNimBox.Margin = New Padding(3, 4, 3, 4)
        pnlNimBox.Name = "pnlNimBox"
        pnlNimBox.Padding = New Padding(14, 12, 14, 0)
        pnlNimBox.Size = New Size(457, 52)
        pnlNimBox.TabIndex = 3
        ' 
        ' txtNim
        ' 
        txtNim.BackColor = Color.White
        txtNim.BorderStyle = BorderStyle.None
        txtNim.Dock = DockStyle.Top
        txtNim.Font = New Font("Segoe UI", 11.0F)
        txtNim.ForeColor = Color.FromArgb(CByte(31), CByte(36), CByte(33))
        txtNim.Location = New Point(14, 12)
        txtNim.Margin = New Padding(3, 4, 3, 4)
        txtNim.MaxLength = 50
        txtNim.Name = "txtNim"
        txtNim.Size = New Size(429, 25)
        txtNim.TabIndex = 0
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(31), CByte(36), CByte(33))
        lblPassword.Location = New Point(86, 354)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(82, 23)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' pnlPasswordBox
        ' 
        pnlPasswordBox.BackColor = Color.White
        pnlPasswordBox.Controls.Add(txtPassword)
        pnlPasswordBox.Cursor = Cursors.IBeam
        pnlPasswordBox.Location = New Point(86, 384)
        pnlPasswordBox.Margin = New Padding(3, 4, 3, 4)
        pnlPasswordBox.Name = "pnlPasswordBox"
        pnlPasswordBox.Padding = New Padding(14, 12, 14, 0)
        pnlPasswordBox.Size = New Size(457, 52)
        pnlPasswordBox.TabIndex = 5
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.White
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Dock = DockStyle.Top
        txtPassword.Font = New Font("Segoe UI", 11.0F)
        txtPassword.ForeColor = Color.FromArgb(CByte(31), CByte(36), CByte(33))
        txtPassword.Location = New Point(14, 12)
        txtPassword.Margin = New Padding(3, 4, 3, 4)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(429, 25)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Cursor = Cursors.Hand
        chkShowPassword.Font = New Font("Segoe UI", 9.5F)
        chkShowPassword.ForeColor = Color.FromArgb(CByte(84), CByte(90), CByte(86))
        chkShowPassword.Location = New Point(86, 452)
        chkShowPassword.Margin = New Padding(3, 4, 3, 4)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(173, 25)
        chkShowPassword.TabIndex = 2
        chkShowPassword.Text = "Tampilkan password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' chkIngatSaya
        ' 
        chkIngatSaya.AutoSize = True
        chkIngatSaya.Cursor = Cursors.Hand
        chkIngatSaya.Font = New Font("Segoe UI", 9.5F)
        chkIngatSaya.ForeColor = Color.FromArgb(CByte(84), CByte(90), CByte(86))
        chkIngatSaya.Location = New Point(268, 452)
        chkIngatSaya.Name = "chkIngatSaya"
        chkIngatSaya.Size = New Size(98, 25)
        chkIngatSaya.TabIndex = 3
        chkIngatSaya.Text = "Ingat saya"
        chkIngatSaya.UseVisualStyleBackColor = True
        ' 
        ' lnkForgotPassword
        ' 
        lnkForgotPassword.ActiveLinkColor = Color.FromArgb(CByte(14), CByte(31), CByte(27))
        lnkForgotPassword.AutoSize = True
        lnkForgotPassword.Font = New Font("Segoe UI", 9.5F)
        lnkForgotPassword.LinkColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lnkForgotPassword.Location = New Point(421, 454)
        lnkForgotPassword.Name = "lnkForgotPassword"
        lnkForgotPassword.Size = New Size(122, 21)
        lnkForgotPassword.TabIndex = 4
        lnkForgotPassword.TabStop = True
        lnkForgotPassword.Text = "Lupa password?"
        ' 
        ' lblError
        ' 
        lblError.Font = New Font("Segoe UI", 9.5F)
        lblError.ForeColor = Color.FromArgb(CByte(180), CByte(35), CByte(24))
        lblError.Location = New Point(86, 492)
        lblError.Name = "lblError"
        lblError.Size = New Size(457, 48)
        lblError.TabIndex = 6
        lblError.Visible = False
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(14), CByte(31), CByte(27))
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(22), CByte(45), CByte(39))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(86, 548)
        btnLogin.Margin = New Padding(3, 4, 3, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(457, 56)
        btnLogin.TabIndex = 5
        btnLogin.Text = "Masuk ke EDOM"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        ClientSize = New Size(1029, 747)
        Controls.Add(pnlLogin)
        Controls.Add(pnlLeft)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM - Login"
        pnlLeft.ResumeLayout(False)
        pnlLeft.PerformLayout()
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        pnlNimBox.ResumeLayout(False)
        pnlNimBox.PerformLayout()
        pnlPasswordBox.ResumeLayout(False)
        pnlPasswordBox.PerformLayout()
        ResumeLayout(False)
    End Sub

End Class
