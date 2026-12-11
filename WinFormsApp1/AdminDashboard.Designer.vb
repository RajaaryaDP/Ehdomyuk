<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdminDashboard
    Inherits System.Windows.Forms.Form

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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AdminDashboard))
        sidebar = New Panel()
        lblRole = New Label()
        btnPertanyaan = New Button()
        btnAkun = New Button()
        btnKelola = New Button()
        btnRekapSkor = New Button()
        btnLogout = New Button()
        btnProgres = New Button()
        lblBrandSubtitle = New Label()
        lblBrand = New Label()
        pnlProgres = New Panel()
        dgvProgres = New DataGridView()
        colPMataKuliah = New DataGridViewTextBoxColumn()
        colPKelas = New DataGridViewTextBoxColumn()
        colPDosen = New DataGridViewTextBoxColumn()
        colPProgres = New DataGridViewTextBoxColumn()
        pnlProgresState = New Panel()
        btnProgresRetry = New Button()
        lblProgresState = New Label()
        pnlProgresSpacer = New Panel()
        pnlProgresFilter = New Panel()
        tblProgresFilter = New TableLayoutPanel()
        lblFilterPeriode = New Label()
        cmbFilterPeriode = New ComboBox()
        lblFilterProdi = New Label()
        cmbFilterProdi = New ComboBox()
        lblFilterDosen = New Label()
        txtSearchDosen = New TextBox()
        lblFilterMatkul = New Label()
        txtSearchMatkul = New TextBox()
        lblProgresHint = New Label()
        pnlProgresHeader = New Panel()
        lblLastUpdated = New Label()
        btnRefresh = New Button()
        lblProgresSummary = New Label()
        lblProgresTitle = New Label()
        pnlKelola = New Panel()
        tblKelola = New TableLayoutPanel()
        pnlDosen = New Panel()
        dgvDosen = New DataGridView()
        colDNama = New DataGridViewTextBoxColumn()
        colDNidn = New DataGridViewTextBoxColumn()
        pnlDosenSearch = New Panel()
        txtCariDosenKelola = New TextBox()
        lblCariDosenCount = New Label()
        pnlDosenForm = New Panel()
        flpDosenAksi = New FlowLayoutPanel()
        btnDosenKosongkan = New Button()
        btnDosenHapus = New Button()
        btnDosenSimpan = New Button()
        btnDosenTambah = New Button()
        lblDosenError = New Label()
        txtDosenNidn = New TextBox()
        lblDosenNidn = New Label()
        txtDosenNama = New TextBox()
        lblDosenNama = New Label()
        lblDosenTitle = New Label()
        pnlMk = New Panel()
        dgvMk = New DataGridView()
        colMNama = New DataGridViewTextBoxColumn()
        colMDosen = New DataGridViewTextBoxColumn()
        colMRuang = New DataGridViewTextBoxColumn()
        pnlMkSearch = New Panel()
        txtCariMkKelola = New TextBox()
        pnlMkSearchGap = New Panel()
        cmbCariMkProdi = New ComboBox()
        lblCariMkCount = New Label()
        pnlMkForm = New Panel()
        flpMkAksi = New FlowLayoutPanel()
        btnMkKosongkan = New Button()
        btnMkHapus = New Button()
        btnMkSimpan = New Button()
        btnMkTambah = New Button()
        lblMkError = New Label()
        cmbMkDosen = New ComboBox()
        lblMkDosen = New Label()
        cmbMkKelas = New ComboBox()
        lblMkKelas = New Label()
        txtMkRuang = New TextBox()
        lblMkRuang = New Label()
        txtMkNama = New TextBox()
        lblMkNama = New Label()
        pnlMkHeaderBar = New Panel()
        cmbKelolaPeriode = New ComboBox()
        lblMkTitle = New Label()
        lblKelolaError = New Label()
        lblKelolaTitle = New Label()
        pnlPertanyaan = New Panel()
        pnlPertanyaanCard = New Panel()
        dgvPertanyaan = New DataGridView()
        colQNomor = New DataGridViewTextBoxColumn()
        colQKompetensi = New DataGridViewTextBoxColumn()
        colQTeks = New DataGridViewTextBoxColumn()
        colQStatus = New DataGridViewTextBoxColumn()
        colQJawaban = New DataGridViewTextBoxColumn()
        pnlPertanyaanForm = New Panel()
        btnPKosongkan = New Button()
        btnPHapus = New Button()
        btnPSimpan = New Button()
        btnPTambah = New Button()
        lblPPesan = New Label()
        txtPTeks = New TextBox()
        lblPTeks = New Label()
        chkPAktif = New CheckBox()
        cmbPKompetensi = New ComboBox()
        lblPKompetensi = New Label()
        lblPertanyaanHint = New Label()
        lblPertanyaanSummary = New Label()
        lblPertanyaanTitle = New Label()
        pnlRekapSkor = New Panel()
        dgvRekapSkor = New DataGridView()
        colRNo = New DataGridViewTextBoxColumn()
        colRNama = New DataGridViewTextBoxColumn()
        colRNip = New DataGridViewTextBoxColumn()
        colRProdi = New DataGridViewTextBoxColumn()
        colRKelas = New DataGridViewTextBoxColumn()
        colRResponden = New DataGridViewTextBoxColumn()
        colRPed = New DataGridViewTextBoxColumn()
        colRProf = New DataGridViewTextBoxColumn()
        colRKep = New DataGridViewTextBoxColumn()
        colRSos = New DataGridViewTextBoxColumn()
        colRFuzzyZ = New DataGridViewTextBoxColumn()
        colRPredikat = New DataGridViewTextBoxColumn()
        colRAksi = New DataGridViewTextBoxColumn()
        pnlRekapState = New Panel()
        btnRekapRetry = New Button()
        lblRekapState = New Label()
        pnlRekapSpacer = New Panel()
        pnlRekapFilter = New Panel()
        tblRekapFilter = New TableLayoutPanel()
        lblRekapPeriode = New Label()
        cmbRekapPeriode = New ComboBox()
        lblRekapProdi = New Label()
        cmbRekapProdi = New ComboBox()
        lblRekapPredikat = New Label()
        cmbRekapPredikat = New ComboBox()
        lblRekapCari = New Label()
        txtCariRekapDosen = New TextBox()
        lblRekapHint = New Label()
        pnlRekapHeader = New Panel()
        lblRekapLastUpdated = New Label()
        btnRekapRefresh = New Button()
        lblRekapSummary = New Label()
        lblRekapTitle = New Label()
        pnlAkun = New Panel()
        pnlAkunCard = New Panel()
        dgvAkun = New DataGridView()
        colAUsername = New DataGridViewTextBoxColumn()
        colANama = New DataGridViewTextBoxColumn()
        colARole = New DataGridViewTextBoxColumn()
        colAKeterangan = New DataGridViewTextBoxColumn()
        pnlAkunSearch = New Panel()
        txtCariAkun = New TextBox()
        pnlAkunSearchGap = New Panel()
        cmbFilterRoleAkun = New ComboBox()
        lblCariAkunCount = New Label()
        pnlAkunForm = New Panel()
        flpAkunAksi = New FlowLayoutPanel()
        btnAkunKosongkan = New Button()
        btnAkunHapus = New Button()
        btnAkunSimpan = New Button()
        btnAkunTambah = New Button()
        lblAkunPesan = New Label()
        tblAkunInput = New TableLayoutPanel()
        lblAkunUsername = New Label()
        txtAkunUsername = New TextBox()
        lblAkunNama = New Label()
        txtAkunNama = New TextBox()
        pnlAkunPwdHeader = New Panel()
        chkAkunShowPwd = New CheckBox()
        lblAkunPassword = New Label()
        txtAkunPassword = New TextBox()
        lblAkunRole = New Label()
        cmbAkunRole = New ComboBox()
        lblAkunKelas = New Label()
        cmbAkunKelas = New ComboBox()
        lblAkunDosen = New Label()
        cmbAkunDosen = New ComboBox()
        pnlAkunHeader = New Panel()
        btnAkunRefresh = New Button()
        lblAkunSummary = New Label()
        lblAkunTitle = New Label()
        sidebar.SuspendLayout()
        pnlProgres.SuspendLayout()
        CType(dgvProgres, ComponentModel.ISupportInitialize).BeginInit()
        pnlProgresState.SuspendLayout()
        pnlProgresFilter.SuspendLayout()
        tblProgresFilter.SuspendLayout()
        pnlProgresHeader.SuspendLayout()
        pnlKelola.SuspendLayout()
        tblKelola.SuspendLayout()
        pnlDosen.SuspendLayout()
        CType(dgvDosen, ComponentModel.ISupportInitialize).BeginInit()
        pnlDosenSearch.SuspendLayout()
        pnlDosenForm.SuspendLayout()
        flpDosenAksi.SuspendLayout()
        pnlMk.SuspendLayout()
        CType(dgvMk, ComponentModel.ISupportInitialize).BeginInit()
        pnlMkSearch.SuspendLayout()
        pnlMkForm.SuspendLayout()
        flpMkAksi.SuspendLayout()
        pnlMkHeaderBar.SuspendLayout()
        pnlPertanyaan.SuspendLayout()
        pnlPertanyaanCard.SuspendLayout()
        CType(dgvPertanyaan, ComponentModel.ISupportInitialize).BeginInit()
        pnlPertanyaanForm.SuspendLayout()
        pnlRekapSkor.SuspendLayout()
        CType(dgvRekapSkor, ComponentModel.ISupportInitialize).BeginInit()
        pnlRekapState.SuspendLayout()
        pnlRekapFilter.SuspendLayout()
        tblRekapFilter.SuspendLayout()
        pnlRekapHeader.SuspendLayout()
        pnlAkun.SuspendLayout()
        pnlAkunCard.SuspendLayout()
        CType(dgvAkun, ComponentModel.ISupportInitialize).BeginInit()
        pnlAkunSearch.SuspendLayout()
        pnlAkunForm.SuspendLayout()
        flpAkunAksi.SuspendLayout()
        tblAkunInput.SuspendLayout()
        pnlAkunPwdHeader.SuspendLayout()
        pnlAkunHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' sidebar
        ' 
        sidebar.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        sidebar.Controls.Add(lblRole)
        sidebar.Controls.Add(btnPertanyaan)
        sidebar.Controls.Add(btnAkun)
        sidebar.Controls.Add(btnKelola)
        sidebar.Controls.Add(btnRekapSkor)
        sidebar.Controls.Add(btnLogout)
        sidebar.Controls.Add(btnProgres)
        sidebar.Controls.Add(lblBrandSubtitle)
        sidebar.Controls.Add(lblBrand)
        sidebar.Dock = DockStyle.Left
        sidebar.Location = New Point(0, 0)
        sidebar.Margin = New Padding(3, 4, 3, 4)
        sidebar.Name = "sidebar"
        sidebar.Size = New Size(274, 740)
        sidebar.TabIndex = 0
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblRole.ForeColor = Color.FromArgb(CByte(214), CByte(226), CByte(206))
        lblRole.Location = New Point(34, 124)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(56, 20)
        lblRole.TabIndex = 2
        lblRole.Text = "Admin"
        ' 
        ' btnPertanyaan
        ' 
        btnPertanyaan.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnPertanyaan.Cursor = Cursors.Hand
        btnPertanyaan.FlatAppearance.BorderSize = 0
        btnPertanyaan.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnPertanyaan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnPertanyaan.FlatStyle = FlatStyle.Flat
        btnPertanyaan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnPertanyaan.ForeColor = Color.White
        btnPertanyaan.Location = New Point(0, 374)
        btnPertanyaan.Margin = New Padding(3, 4, 3, 4)
        btnPertanyaan.Name = "btnPertanyaan"
        btnPertanyaan.Padding = New Padding(28, 0, 12, 0)
        btnPertanyaan.Size = New Size(274, 46)
        btnPertanyaan.TabIndex = 7
        btnPertanyaan.Text = "Butir Pertanyaan"
        btnPertanyaan.TextAlign = ContentAlignment.MiddleLeft
        btnPertanyaan.UseVisualStyleBackColor = False
        ' 
        ' btnAkun
        ' 
        btnAkun.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnAkun.Cursor = Cursors.Hand
        btnAkun.FlatAppearance.BorderSize = 0
        btnAkun.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnAkun.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnAkun.FlatStyle = FlatStyle.Flat
        btnAkun.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnAkun.ForeColor = Color.White
        btnAkun.Location = New Point(0, 322)
        btnAkun.Margin = New Padding(3, 4, 3, 4)
        btnAkun.Name = "btnAkun"
        btnAkun.Padding = New Padding(28, 0, 12, 0)
        btnAkun.Size = New Size(274, 46)
        btnAkun.TabIndex = 6
        btnAkun.Text = "Kelola Akun"
        btnAkun.TextAlign = ContentAlignment.MiddleLeft
        btnAkun.UseVisualStyleBackColor = False
        ' 
        ' btnKelola
        ' 
        btnKelola.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnKelola.Cursor = Cursors.Hand
        btnKelola.FlatAppearance.BorderSize = 0
        btnKelola.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnKelola.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnKelola.FlatStyle = FlatStyle.Flat
        btnKelola.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnKelola.ForeColor = Color.White
        btnKelola.Location = New Point(0, 270)
        btnKelola.Margin = New Padding(3, 4, 3, 4)
        btnKelola.Name = "btnKelola"
        btnKelola.Padding = New Padding(28, 0, 12, 0)
        btnKelola.Size = New Size(274, 46)
        btnKelola.TabIndex = 5
        btnKelola.Text = "Dosen && Mata Kuliah"
        btnKelola.TextAlign = ContentAlignment.MiddleLeft
        btnKelola.UseVisualStyleBackColor = False
        ' 
        ' btnRekapSkor
        ' 
        btnRekapSkor.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnRekapSkor.Cursor = Cursors.Hand
        btnRekapSkor.FlatAppearance.BorderSize = 0
        btnRekapSkor.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnRekapSkor.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnRekapSkor.FlatStyle = FlatStyle.Flat
        btnRekapSkor.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnRekapSkor.ForeColor = Color.White
        btnRekapSkor.Location = New Point(0, 218)
        btnRekapSkor.Margin = New Padding(3, 4, 3, 4)
        btnRekapSkor.Name = "btnRekapSkor"
        btnRekapSkor.Padding = New Padding(28, 0, 12, 0)
        btnRekapSkor.Size = New Size(274, 46)
        btnRekapSkor.TabIndex = 4
        btnRekapSkor.Text = "Rekap Skor Dosen"
        btnRekapSkor.TextAlign = ContentAlignment.MiddleLeft
        btnRekapSkor.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnLogout.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(200), CByte(35), CByte(51))
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(29, 658)
        btnLogout.Margin = New Padding(3, 4, 3, 4)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(217, 56)
        btnLogout.TabIndex = 8
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnProgres
        ' 
        btnProgres.BackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnProgres.Cursor = Cursors.Hand
        btnProgres.FlatAppearance.BorderSize = 0
        btnProgres.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnProgres.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnProgres.FlatStyle = FlatStyle.Flat
        btnProgres.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnProgres.ForeColor = Color.White
        btnProgres.Location = New Point(0, 166)
        btnProgres.Margin = New Padding(3, 4, 3, 4)
        btnProgres.Name = "btnProgres"
        btnProgres.Padding = New Padding(28, 0, 12, 0)
        btnProgres.Size = New Size(274, 46)
        btnProgres.TabIndex = 3
        btnProgres.Text = "Progres EDOM"
        btnProgres.TextAlign = ContentAlignment.MiddleLeft
        btnProgres.UseVisualStyleBackColor = False
        ' 
        ' lblBrandSubtitle
        ' 
        lblBrandSubtitle.AutoSize = True
        lblBrandSubtitle.Font = New Font("Segoe UI", 8.5F)
        lblBrandSubtitle.ForeColor = Color.FromArgb(CByte(190), CByte(205), CByte(220))
        lblBrandSubtitle.Location = New Point(34, 93)
        lblBrandSubtitle.Name = "lblBrandSubtitle"
        lblBrandSubtitle.Size = New Size(217, 20)
        lblBrandSubtitle.TabIndex = 1
        lblBrandSubtitle.Text = "Evaluasi Dosen oleh Mahasiswa"
        ' 
        ' lblBrand
        ' 
        lblBrand.AutoSize = True
        lblBrand.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(31, 33)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(132, 50)
        lblBrand.TabIndex = 0
        lblBrand.Text = "EDOM"
        ' 
        ' pnlProgres
        ' 
        pnlProgres.AutoScroll = True
        pnlProgres.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlProgres.Controls.Add(dgvProgres)
        pnlProgres.Controls.Add(pnlProgresState)
        pnlProgres.Controls.Add(pnlProgresSpacer)
        pnlProgres.Controls.Add(pnlProgresFilter)
        pnlProgres.Controls.Add(lblProgresHint)
        pnlProgres.Controls.Add(pnlProgresHeader)
        pnlProgres.Dock = DockStyle.Fill
        pnlProgres.Location = New Point(274, 0)
        pnlProgres.Name = "pnlProgres"
        pnlProgres.Padding = New Padding(32, 24, 32, 24)
        pnlProgres.Size = New Size(966, 740)
        pnlProgres.TabIndex = 1
        ' 
        ' dgvProgres
        ' 
        dgvProgres.ColumnHeadersHeight = 29
        dgvProgres.Columns.AddRange(New DataGridViewColumn() {colPMataKuliah, colPKelas, colPDosen, colPProgres})
        dgvProgres.Dock = DockStyle.Fill
        dgvProgres.Location = New Point(32, 392)
        dgvProgres.MinimumSize = New Size(560, 220)
        dgvProgres.Name = "dgvProgres"
        dgvProgres.RowHeadersWidth = 51
        dgvProgres.Size = New Size(902, 324)
        dgvProgres.TabIndex = 5
        dgvProgres.Visible = False
        ' 
        ' colPMataKuliah
        ' 
        colPMataKuliah.FillWeight = 34.0F
        colPMataKuliah.HeaderText = "Mata Kuliah"
        colPMataKuliah.MinimumWidth = 6
        colPMataKuliah.Name = "colPMataKuliah"
        colPMataKuliah.ReadOnly = True
        colPMataKuliah.Width = 125
        ' 
        ' colPKelas
        ' 
        colPKelas.FillWeight = 16.0F
        colPKelas.HeaderText = "Kelas"
        colPKelas.MinimumWidth = 6
        colPKelas.Name = "colPKelas"
        colPKelas.ReadOnly = True
        colPKelas.Width = 125
        ' 
        ' colPDosen
        ' 
        colPDosen.FillWeight = 28.0F
        colPDosen.HeaderText = "Dosen Pengampu"
        colPDosen.MinimumWidth = 6
        colPDosen.Name = "colPDosen"
        colPDosen.ReadOnly = True
        colPDosen.Width = 125
        ' 
        ' colPProgres
        ' 
        colPProgres.FillWeight = 22.0F
        colPProgres.HeaderText = "Progress Pengisian"
        colPProgres.MinimumWidth = 6
        colPProgres.Name = "colPProgres"
        colPProgres.ReadOnly = True
        colPProgres.Width = 125
        ' 
        ' pnlProgresState
        ' 
        pnlProgresState.BackColor = Color.White
        pnlProgresState.Controls.Add(btnProgresRetry)
        pnlProgresState.Controls.Add(lblProgresState)
        pnlProgresState.Dock = DockStyle.Top
        pnlProgresState.Location = New Point(32, 268)
        pnlProgresState.Name = "pnlProgresState"
        pnlProgresState.Size = New Size(902, 124)
        pnlProgresState.TabIndex = 4
        ' 
        ' btnProgresRetry
        ' 
        btnProgresRetry.BackColor = Color.White
        btnProgresRetry.Cursor = Cursors.Hand
        btnProgresRetry.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnProgresRetry.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnProgresRetry.FlatStyle = FlatStyle.Flat
        btnProgresRetry.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnProgresRetry.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnProgresRetry.Location = New Point(24, 70)
        btnProgresRetry.Name = "btnProgresRetry"
        btnProgresRetry.Size = New Size(140, 40)
        btnProgresRetry.TabIndex = 1
        btnProgresRetry.Text = "Coba lagi"
        btnProgresRetry.UseVisualStyleBackColor = False
        btnProgresRetry.Visible = False
        ' 
        ' lblProgresState
        ' 
        lblProgresState.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblProgresState.Font = New Font("Segoe UI", 10.0F)
        lblProgresState.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblProgresState.Location = New Point(24, 20)
        lblProgresState.Name = "lblProgresState"
        lblProgresState.Size = New Size(854, 46)
        lblProgresState.TabIndex = 0
        lblProgresState.Text = "Memuat progres EDOM..."
        ' 
        ' pnlProgresSpacer
        ' 
        pnlProgresSpacer.BackColor = Color.Transparent
        pnlProgresSpacer.Dock = DockStyle.Top
        pnlProgresSpacer.Location = New Point(32, 254)
        pnlProgresSpacer.Name = "pnlProgresSpacer"
        pnlProgresSpacer.Size = New Size(902, 14)
        pnlProgresSpacer.TabIndex = 3
        ' 
        ' pnlProgresFilter
        ' 
        pnlProgresFilter.BackColor = Color.White
        pnlProgresFilter.Controls.Add(tblProgresFilter)
        pnlProgresFilter.Dock = DockStyle.Top
        pnlProgresFilter.Location = New Point(32, 170)
        pnlProgresFilter.Name = "pnlProgresFilter"
        pnlProgresFilter.Padding = New Padding(16, 12, 16, 12)
        pnlProgresFilter.Size = New Size(902, 84)
        pnlProgresFilter.TabIndex = 2
        ' 
        ' tblProgresFilter
        ' 
        tblProgresFilter.ColumnCount = 4
        tblProgresFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30.0F))
        tblProgresFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.0F))
        tblProgresFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.0F))
        tblProgresFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.0F))
        tblProgresFilter.Controls.Add(lblFilterPeriode, 0, 0)
        tblProgresFilter.Controls.Add(cmbFilterPeriode, 0, 1)
        tblProgresFilter.Controls.Add(lblFilterProdi, 1, 0)
        tblProgresFilter.Controls.Add(cmbFilterProdi, 1, 1)
        tblProgresFilter.Controls.Add(lblFilterDosen, 2, 0)
        tblProgresFilter.Controls.Add(txtSearchDosen, 2, 1)
        tblProgresFilter.Controls.Add(lblFilterMatkul, 3, 0)
        tblProgresFilter.Controls.Add(txtSearchMatkul, 3, 1)
        tblProgresFilter.Dock = DockStyle.Fill
        tblProgresFilter.Location = New Point(16, 12)
        tblProgresFilter.Name = "tblProgresFilter"
        tblProgresFilter.RowCount = 2
        tblProgresFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 38.0F))
        tblProgresFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 62.0F))
        tblProgresFilter.Size = New Size(870, 60)
        tblProgresFilter.TabIndex = 0
        ' 
        ' lblFilterPeriode
        ' 
        lblFilterPeriode.AutoSize = True
        lblFilterPeriode.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblFilterPeriode.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFilterPeriode.Location = New Point(0, 0)
        lblFilterPeriode.Margin = New Padding(0, 0, 12, 0)
        lblFilterPeriode.Name = "lblFilterPeriode"
        lblFilterPeriode.Size = New Size(176, 20)
        lblFilterPeriode.TabIndex = 0
        lblFilterPeriode.Text = "Tahun Ajaran / Semester"
        ' 
        ' cmbFilterPeriode
        ' 
        cmbFilterPeriode.Cursor = Cursors.Hand
        cmbFilterPeriode.Dock = DockStyle.Fill
        cmbFilterPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterPeriode.Font = New Font("Segoe UI", 10.0F)
        cmbFilterPeriode.FormattingEnabled = True
        cmbFilterPeriode.Location = New Point(0, 24)
        cmbFilterPeriode.Margin = New Padding(0, 2, 14, 0)
        cmbFilterPeriode.Name = "cmbFilterPeriode"
        cmbFilterPeriode.Size = New Size(247, 31)
        cmbFilterPeriode.TabIndex = 1
        ' 
        ' lblFilterProdi
        ' 
        lblFilterProdi.AutoSize = True
        lblFilterProdi.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblFilterProdi.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFilterProdi.Location = New Point(261, 0)
        lblFilterProdi.Margin = New Padding(0, 0, 12, 0)
        lblFilterProdi.Name = "lblFilterProdi"
        lblFilterProdi.Size = New Size(108, 20)
        lblFilterProdi.TabIndex = 0
        lblFilterProdi.Text = "Program Studi"
        ' 
        ' cmbFilterProdi
        ' 
        cmbFilterProdi.Cursor = Cursors.Hand
        cmbFilterProdi.Dock = DockStyle.Fill
        cmbFilterProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterProdi.Font = New Font("Segoe UI", 10.0F)
        cmbFilterProdi.FormattingEnabled = True
        cmbFilterProdi.Location = New Point(261, 24)
        cmbFilterProdi.Margin = New Padding(0, 2, 14, 0)
        cmbFilterProdi.Name = "cmbFilterProdi"
        cmbFilterProdi.Size = New Size(125, 31)
        cmbFilterProdi.TabIndex = 1
        ' 
        ' lblFilterDosen
        ' 
        lblFilterDosen.AutoSize = True
        lblFilterDosen.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblFilterDosen.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFilterDosen.Location = New Point(400, 0)
        lblFilterDosen.Margin = New Padding(0, 0, 12, 0)
        lblFilterDosen.Name = "lblFilterDosen"
        lblFilterDosen.Size = New Size(128, 20)
        lblFilterDosen.TabIndex = 2
        lblFilterDosen.Text = "Cari Nama Dosen"
        ' 
        ' txtSearchDosen
        ' 
        txtSearchDosen.Dock = DockStyle.Fill
        txtSearchDosen.Font = New Font("Segoe UI", 10.0F)
        txtSearchDosen.Location = New Point(400, 24)
        txtSearchDosen.Margin = New Padding(0, 2, 14, 0)
        txtSearchDosen.Name = "txtSearchDosen"
        txtSearchDosen.PlaceholderText = "Ketik nama dosen..."
        txtSearchDosen.Size = New Size(220, 30)
        txtSearchDosen.TabIndex = 3
        ' 
        ' lblFilterMatkul
        ' 
        lblFilterMatkul.AutoSize = True
        lblFilterMatkul.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblFilterMatkul.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFilterMatkul.Location = New Point(634, 0)
        lblFilterMatkul.Margin = New Padding(0)
        lblFilterMatkul.Name = "lblFilterMatkul"
        lblFilterMatkul.Size = New Size(122, 20)
        lblFilterMatkul.TabIndex = 4
        lblFilterMatkul.Text = "Cari Mata Kuliah"
        ' 
        ' txtSearchMatkul
        ' 
        txtSearchMatkul.Dock = DockStyle.Fill
        txtSearchMatkul.Font = New Font("Segoe UI", 10.0F)
        txtSearchMatkul.Location = New Point(634, 24)
        txtSearchMatkul.Margin = New Padding(0, 2, 0, 0)
        txtSearchMatkul.Name = "txtSearchMatkul"
        txtSearchMatkul.PlaceholderText = "Ketik nama mata kuliah..."
        txtSearchMatkul.Size = New Size(236, 30)
        txtSearchMatkul.TabIndex = 5
        ' 
        ' lblProgresHint
        ' 
        lblProgresHint.Dock = DockStyle.Top
        lblProgresHint.Font = New Font("Segoe UI", 9.5F)
        lblProgresHint.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblProgresHint.Location = New Point(32, 134)
        lblProgresHint.Name = "lblProgresHint"
        lblProgresHint.Size = New Size(902, 36)
        lblProgresHint.TabIndex = 1
        lblProgresHint.Text = "Diurutkan dari pengisian paling sedikit, supaya mata kuliah yang tertinggal terlihat lebih dulu."
        ' 
        ' pnlProgresHeader
        ' 
        pnlProgresHeader.Controls.Add(lblLastUpdated)
        pnlProgresHeader.Controls.Add(btnRefresh)
        pnlProgresHeader.Controls.Add(lblProgresSummary)
        pnlProgresHeader.Controls.Add(lblProgresTitle)
        pnlProgresHeader.Dock = DockStyle.Top
        pnlProgresHeader.Location = New Point(32, 24)
        pnlProgresHeader.Name = "pnlProgresHeader"
        pnlProgresHeader.Size = New Size(902, 114)
        pnlProgresHeader.TabIndex = 0
        ' 
        ' lblLastUpdated
        ' 
        lblLastUpdated.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblLastUpdated.Font = New Font("Segoe UI", 9.0F)
        lblLastUpdated.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblLastUpdated.Location = New Point(692, 58)
        lblLastUpdated.Name = "lblLastUpdated"
        lblLastUpdated.Size = New Size(210, 22)
        lblLastUpdated.TabIndex = 3
        lblLastUpdated.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.BackColor = Color.White
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRefresh.Location = New Point(752, 8)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(150, 44)
        btnRefresh.TabIndex = 2
        btnRefresh.Text = "Muat ulang"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' lblProgresSummary
        ' 
        lblProgresSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblProgresSummary.Font = New Font("Segoe UI", 11.0F)
        lblProgresSummary.ForeColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        lblProgresSummary.Location = New Point(2, 56)
        lblProgresSummary.Name = "lblProgresSummary"
        lblProgresSummary.Size = New Size(680, 56)
        lblProgresSummary.TabIndex = 1
        lblProgresSummary.Text = "Memuat data..."
        ' 
        ' lblProgresTitle
        ' 
        lblProgresTitle.AutoSize = True
        lblProgresTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblProgresTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblProgresTitle.Location = New Point(0, 6)
        lblProgresTitle.Name = "lblProgresTitle"
        lblProgresTitle.Size = New Size(224, 41)
        lblProgresTitle.TabIndex = 0
        lblProgresTitle.Text = "Progres EDOM"
        ' 
        ' pnlKelola
        ' 
        pnlKelola.AutoScroll = True
        pnlKelola.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlKelola.Controls.Add(tblKelola)
        pnlKelola.Controls.Add(lblKelolaError)
        pnlKelola.Controls.Add(lblKelolaTitle)
        pnlKelola.Dock = DockStyle.Fill
        pnlKelola.Location = New Point(274, 0)
        pnlKelola.Name = "pnlKelola"
        pnlKelola.Padding = New Padding(32, 24, 32, 24)
        pnlKelola.Size = New Size(966, 740)
        pnlKelola.TabIndex = 2
        pnlKelola.Visible = False
        ' 
        ' tblKelola
        ' 
        tblKelola.ColumnCount = 2
        tblKelola.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        tblKelola.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        tblKelola.Controls.Add(pnlDosen, 0, 0)
        tblKelola.Controls.Add(pnlMk, 1, 0)
        tblKelola.Dock = DockStyle.Fill
        tblKelola.Location = New Point(32, 112)
        tblKelola.MinimumSize = New Size(860, 520)
        tblKelola.Name = "tblKelola"
        tblKelola.RowCount = 1
        tblKelola.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblKelola.Size = New Size(902, 604)
        tblKelola.TabIndex = 2
        ' 
        ' pnlDosen
        ' 
        pnlDosen.BackColor = Color.White
        pnlDosen.Controls.Add(dgvDosen)
        pnlDosen.Controls.Add(pnlDosenSearch)
        pnlDosen.Controls.Add(pnlDosenForm)
        pnlDosen.Controls.Add(lblDosenTitle)
        pnlDosen.Dock = DockStyle.Fill
        pnlDosen.Location = New Point(0, 0)
        pnlDosen.Margin = New Padding(0, 0, 12, 0)
        pnlDosen.Name = "pnlDosen"
        pnlDosen.Padding = New Padding(20)
        pnlDosen.Size = New Size(393, 604)
        pnlDosen.TabIndex = 0
        ' 
        ' pnlDosenSearch
        ' 
        pnlDosenSearch.Controls.Add(txtCariDosenKelola)
        pnlDosenSearch.Controls.Add(lblCariDosenCount)
        pnlDosenSearch.Dock = DockStyle.Top
        pnlDosenSearch.Location = New Point(20, 282)
        pnlDosenSearch.Name = "pnlDosenSearch"
        pnlDosenSearch.Padding = New Padding(0, 6, 0, 8)
        pnlDosenSearch.Size = New Size(353, 44)
        pnlDosenSearch.TabIndex = 2
        ' 
        ' txtCariDosenKelola
        ' 
        txtCariDosenKelola.Dock = DockStyle.Fill
        txtCariDosenKelola.Font = New Font("Segoe UI", 9.5F)
        txtCariDosenKelola.Location = New Point(0, 6)
        txtCariDosenKelola.Name = "txtCariDosenKelola"
        txtCariDosenKelola.PlaceholderText = "Cari nama atau NIP dosen..."
        txtCariDosenKelola.Size = New Size(265, 29)
        txtCariDosenKelola.TabIndex = 0
        ' 
        ' lblCariDosenCount
        ' 
        lblCariDosenCount.Dock = DockStyle.Right
        lblCariDosenCount.Font = New Font("Segoe UI", 8.5F)
        lblCariDosenCount.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblCariDosenCount.Location = New Point(265, 6)
        lblCariDosenCount.Name = "lblCariDosenCount"
        lblCariDosenCount.Size = New Size(88, 30)
        lblCariDosenCount.TabIndex = 1
        lblCariDosenCount.Text = "0 dosen"
        lblCariDosenCount.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' dgvDosen
        ' 
        dgvDosen.ColumnHeadersHeight = 29
        dgvDosen.Columns.AddRange(New DataGridViewColumn() {colDNama, colDNidn})
        dgvDosen.Dock = DockStyle.Fill
        dgvDosen.Location = New Point(20, 274)
        dgvDosen.Name = "dgvDosen"
        dgvDosen.RowHeadersWidth = 51
        dgvDosen.Size = New Size(353, 310)
        dgvDosen.TabIndex = 2
        ' 
        ' colDNama
        ' 
        colDNama.FillWeight = 65.0F
        colDNama.HeaderText = "Nama dosen"
        colDNama.MinimumWidth = 6
        colDNama.Name = "colDNama"
        colDNama.ReadOnly = True
        colDNama.Width = 125
        ' 
        ' colDNidn
        ' 
        colDNidn.FillWeight = 35.0F
        colDNidn.HeaderText = "NIP"
        colDNidn.MinimumWidth = 6
        colDNidn.Name = "colDNidn"
        colDNidn.ReadOnly = True
        colDNidn.Width = 125
        ' 
        ' pnlDosenForm
        ' 
        pnlDosenForm.Controls.Add(flpDosenAksi)
        pnlDosenForm.Controls.Add(lblDosenError)
        pnlDosenForm.Controls.Add(txtDosenNidn)
        pnlDosenForm.Controls.Add(lblDosenNidn)
        pnlDosenForm.Controls.Add(txtDosenNama)
        pnlDosenForm.Controls.Add(lblDosenNama)
        pnlDosenForm.Dock = DockStyle.Top
        pnlDosenForm.Location = New Point(20, 64)
        pnlDosenForm.Name = "pnlDosenForm"
        pnlDosenForm.Size = New Size(353, 218)
        pnlDosenForm.TabIndex = 1
        ' 
        ' flpDosenAksi
        ' 
        flpDosenAksi.AutoSize = True
        flpDosenAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpDosenAksi.Controls.Add(btnDosenTambah)
        flpDosenAksi.Controls.Add(btnDosenSimpan)
        flpDosenAksi.Controls.Add(btnDosenHapus)
        flpDosenAksi.Controls.Add(btnDosenKosongkan)
        flpDosenAksi.Location = New Point(0, 166)
        flpDosenAksi.Margin = New Padding(0)
        flpDosenAksi.Name = "flpDosenAksi"
        flpDosenAksi.Size = New Size(353, 50)
        flpDosenAksi.TabIndex = 5
        ' 
        ' btnDosenKosongkan
        ' 
        btnDosenKosongkan.BackColor = Color.White
        btnDosenKosongkan.Cursor = Cursors.Hand
        btnDosenKosongkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(206), CByte(212), CByte(218))
        btnDosenKosongkan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(239), CByte(232))
        btnDosenKosongkan.FlatStyle = FlatStyle.Flat
        btnDosenKosongkan.Font = New Font("Segoe UI", 9.5F)
        btnDosenKosongkan.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        btnDosenKosongkan.Location = New Point(320, 0)
        btnDosenKosongkan.Margin = New Padding(0, 0, 8, 8)
        btnDosenKosongkan.Name = "btnDosenKosongkan"
        btnDosenKosongkan.Size = New Size(100, 42)
        btnDosenKosongkan.TabIndex = 8
        btnDosenKosongkan.Text = "Kosongkan"
        btnDosenKosongkan.UseVisualStyleBackColor = False
        ' 
        ' btnDosenHapus
        ' 
        btnDosenHapus.BackColor = Color.White
        btnDosenHapus.Cursor = Cursors.Hand
        btnDosenHapus.Enabled = False
        btnDosenHapus.FlatAppearance.BorderColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnDosenHapus.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(235), CByte(236))
        btnDosenHapus.FlatStyle = FlatStyle.Flat
        btnDosenHapus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnDosenHapus.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnDosenHapus.Location = New Point(232, 0)
        btnDosenHapus.Margin = New Padding(0, 0, 8, 8)
        btnDosenHapus.Name = "btnDosenHapus"
        btnDosenHapus.Size = New Size(80, 42)
        btnDosenHapus.TabIndex = 7
        btnDosenHapus.Text = "Hapus"
        btnDosenHapus.UseVisualStyleBackColor = False
        ' 
        ' btnDosenSimpan
        ' 
        btnDosenSimpan.BackColor = Color.White
        btnDosenSimpan.Cursor = Cursors.Hand
        btnDosenSimpan.Enabled = False
        btnDosenSimpan.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnDosenSimpan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnDosenSimpan.FlatStyle = FlatStyle.Flat
        btnDosenSimpan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnDosenSimpan.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnDosenSimpan.Location = New Point(128, 0)
        btnDosenSimpan.Margin = New Padding(0, 0, 8, 8)
        btnDosenSimpan.Name = "btnDosenSimpan"
        btnDosenSimpan.Size = New Size(90, 42)
        btnDosenSimpan.TabIndex = 6
        btnDosenSimpan.Text = "Simpan"
        btnDosenSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnDosenTambah
        ' 
        btnDosenTambah.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnDosenTambah.Cursor = Cursors.Hand
        btnDosenTambah.FlatAppearance.BorderSize = 0
        btnDosenTambah.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnDosenTambah.FlatStyle = FlatStyle.Flat
        btnDosenTambah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnDosenTambah.ForeColor = Color.White
        btnDosenTambah.Location = New Point(0, 0)
        btnDosenTambah.Margin = New Padding(0, 0, 8, 8)
        btnDosenTambah.Name = "btnDosenTambah"
        btnDosenTambah.Size = New Size(124, 42)
        btnDosenTambah.TabIndex = 5
        btnDosenTambah.Text = "Tambah dosen"
        btnDosenTambah.UseVisualStyleBackColor = False
        ' 
        ' lblDosenError
        ' 
        lblDosenError.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblDosenError.Font = New Font("Segoe UI", 9.0F)
        lblDosenError.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblDosenError.Location = New Point(0, 120)
        lblDosenError.Name = "lblDosenError"
        lblDosenError.Size = New Size(353, 42)
        lblDosenError.TabIndex = 4
        ' 
        ' txtDosenNidn
        ' 
        txtDosenNidn.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtDosenNidn.Font = New Font("Segoe UI", 10.0F)
        txtDosenNidn.Location = New Point(0, 86)
        txtDosenNidn.MaxLength = 20
        txtDosenNidn.Name = "txtDosenNidn"
        txtDosenNidn.Size = New Size(353, 30)
        txtDosenNidn.TabIndex = 3
        ' 
        ' lblDosenNidn
        ' 
        lblDosenNidn.AutoSize = True
        lblDosenNidn.Font = New Font("Segoe UI", 9.0F)
        lblDosenNidn.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblDosenNidn.Location = New Point(0, 62)
        lblDosenNidn.Name = "lblDosenNidn"
        lblDosenNidn.Size = New Size(103, 20)
        lblDosenNidn.TabIndex = 2
        lblDosenNidn.Text = "NIP (opsional)"
        ' 
        ' txtDosenNama
        ' 
        txtDosenNama.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtDosenNama.Font = New Font("Segoe UI", 10.0F)
        txtDosenNama.Location = New Point(0, 24)
        txtDosenNama.MaxLength = 100
        txtDosenNama.Name = "txtDosenNama"
        txtDosenNama.Size = New Size(353, 30)
        txtDosenNama.TabIndex = 1
        ' 
        ' lblDosenNama
        ' 
        lblDosenNama.AutoSize = True
        lblDosenNama.Font = New Font("Segoe UI", 9.0F)
        lblDosenNama.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblDosenNama.Location = New Point(0, 0)
        lblDosenNama.Name = "lblDosenNama"
        lblDosenNama.Size = New Size(93, 20)
        lblDosenNama.TabIndex = 0
        lblDosenNama.Text = "Nama dosen"
        ' 
        ' lblDosenTitle
        ' 
        lblDosenTitle.Dock = DockStyle.Top
        lblDosenTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblDosenTitle.ForeColor = Color.FromArgb(CByte(33), CByte(37), CByte(41))
        lblDosenTitle.Location = New Point(20, 20)
        lblDosenTitle.Name = "lblDosenTitle"
        lblDosenTitle.Size = New Size(353, 44)
        lblDosenTitle.TabIndex = 0
        lblDosenTitle.Text = "Dosen"
        ' 
        ' pnlMk
        ' 
        pnlMk.BackColor = Color.White
        pnlMk.Controls.Add(dgvMk)
        pnlMk.Controls.Add(pnlMkSearch)
        pnlMk.Controls.Add(pnlMkForm)
        pnlMk.Controls.Add(pnlMkHeaderBar)
        pnlMk.Dock = DockStyle.Fill
        pnlMk.Location = New Point(417, 0)
        pnlMk.Margin = New Padding(12, 0, 0, 0)
        pnlMk.Name = "pnlMk"
        pnlMk.Padding = New Padding(20)
        pnlMk.Size = New Size(485, 604)
        pnlMk.TabIndex = 1
        ' 
        ' pnlMkSearch
        ' 
        pnlMkSearch.Controls.Add(txtCariMkKelola)
        pnlMkSearch.Controls.Add(pnlMkSearchGap)
        pnlMkSearch.Controls.Add(cmbCariMkProdi)
        pnlMkSearch.Controls.Add(lblCariMkCount)
        pnlMkSearch.Dock = DockStyle.Top
        pnlMkSearch.Location = New Point(20, 282)
        pnlMkSearch.Name = "pnlMkSearch"
        pnlMkSearch.Padding = New Padding(0, 6, 0, 8)
        pnlMkSearch.Size = New Size(445, 44)
        pnlMkSearch.TabIndex = 2
        ' 
        ' txtCariMkKelola
        ' 
        txtCariMkKelola.Dock = DockStyle.Fill
        txtCariMkKelola.Font = New Font("Segoe UI", 9.5F)
        txtCariMkKelola.Location = New Point(138, 6)
        txtCariMkKelola.Name = "txtCariMkKelola"
        txtCariMkKelola.PlaceholderText = "Cari mata kuliah, kelas, atau dosen..."
        txtCariMkKelola.Size = New Size(219, 29)
        txtCariMkKelola.TabIndex = 1
        ' 
        ' pnlMkSearchGap
        ' 
        pnlMkSearchGap.Dock = DockStyle.Left
        pnlMkSearchGap.Location = New Point(130, 6)
        pnlMkSearchGap.Name = "pnlMkSearchGap"
        pnlMkSearchGap.Size = New Size(8, 30)
        pnlMkSearchGap.TabIndex = 3
        ' 
        ' cmbCariMkProdi
        ' 
        cmbCariMkProdi.Cursor = Cursors.Hand
        cmbCariMkProdi.Dock = DockStyle.Left
        cmbCariMkProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCariMkProdi.Font = New Font("Segoe UI", 9.5F)
        cmbCariMkProdi.FormattingEnabled = True
        cmbCariMkProdi.Location = New Point(0, 6)
        cmbCariMkProdi.Name = "cmbCariMkProdi"
        cmbCariMkProdi.Size = New Size(130, 29)
        cmbCariMkProdi.TabIndex = 0
        ' 
        ' lblCariMkCount
        ' 
        lblCariMkCount.Dock = DockStyle.Right
        lblCariMkCount.Font = New Font("Segoe UI", 8.5F)
        lblCariMkCount.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblCariMkCount.Location = New Point(357, 6)
        lblCariMkCount.Name = "lblCariMkCount"
        lblCariMkCount.Size = New Size(88, 30)
        lblCariMkCount.TabIndex = 2
        lblCariMkCount.Text = "0 MK"
        lblCariMkCount.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' dgvMk
        ' 
        dgvMk.ColumnHeadersHeight = 29
        dgvMk.Columns.AddRange(New DataGridViewColumn() {colMNama, colMDosen, colMRuang})
        dgvMk.Dock = DockStyle.Fill
        dgvMk.Location = New Point(20, 274)
        dgvMk.Name = "dgvMk"
        dgvMk.RowHeadersWidth = 51
        dgvMk.Size = New Size(445, 310)
        dgvMk.TabIndex = 2
        ' 
        ' colMNama
        ' 
        colMNama.FillWeight = 40.0F
        colMNama.HeaderText = "Mata kuliah"
        colMNama.MinimumWidth = 6
        colMNama.Name = "colMNama"
        colMNama.ReadOnly = True
        colMNama.Width = 125
        ' 
        ' colMDosen
        ' 
        colMDosen.FillWeight = 40.0F
        colMDosen.HeaderText = "Dosen pengampu"
        colMDosen.MinimumWidth = 6
        colMDosen.Name = "colMDosen"
        colMDosen.ReadOnly = True
        colMDosen.Width = 125
        ' 
        ' colMRuang
        ' 
        colMRuang.FillWeight = 22.0F
        colMRuang.HeaderText = "Kelas"
        colMRuang.MinimumWidth = 6
        colMRuang.Name = "colMRuang"
        colMRuang.ReadOnly = True
        colMRuang.Width = 125
        ' 
        ' pnlMkForm
        ' 
        pnlMkForm.Controls.Add(flpMkAksi)
        pnlMkForm.Controls.Add(lblMkError)
        pnlMkForm.Controls.Add(cmbMkDosen)
        pnlMkForm.Controls.Add(lblMkDosen)
        pnlMkForm.Controls.Add(cmbMkKelas)
        pnlMkForm.Controls.Add(lblMkKelas)
        pnlMkForm.Controls.Add(txtMkRuang)
        pnlMkForm.Controls.Add(lblMkRuang)
        pnlMkForm.Controls.Add(txtMkNama)
        pnlMkForm.Controls.Add(lblMkNama)
        pnlMkForm.Dock = DockStyle.Top
        pnlMkForm.Location = New Point(20, 64)
        pnlMkForm.Name = "pnlMkForm"
        pnlMkForm.Size = New Size(445, 218)
        pnlMkForm.TabIndex = 1
        ' 
        ' flpMkAksi
        ' 
        flpMkAksi.AutoSize = True
        flpMkAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpMkAksi.Controls.Add(btnMkTambah)
        flpMkAksi.Controls.Add(btnMkSimpan)
        flpMkAksi.Controls.Add(btnMkHapus)
        flpMkAksi.Controls.Add(btnMkKosongkan)
        flpMkAksi.Location = New Point(0, 166)
        flpMkAksi.Margin = New Padding(0)
        flpMkAksi.Name = "flpMkAksi"
        flpMkAksi.Size = New Size(445, 50)
        flpMkAksi.TabIndex = 7
        ' 
        ' btnMkKosongkan
        ' 
        btnMkKosongkan.BackColor = Color.White
        btnMkKosongkan.Cursor = Cursors.Hand
        btnMkKosongkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(206), CByte(212), CByte(218))
        btnMkKosongkan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(239), CByte(232))
        btnMkKosongkan.FlatStyle = FlatStyle.Flat
        btnMkKosongkan.Font = New Font("Segoe UI", 9.5F)
        btnMkKosongkan.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        btnMkKosongkan.Location = New Point(342, 0)
        btnMkKosongkan.Margin = New Padding(0, 0, 8, 8)
        btnMkKosongkan.Name = "btnMkKosongkan"
        btnMkKosongkan.Size = New Size(100, 42)
        btnMkKosongkan.TabIndex = 10
        btnMkKosongkan.Text = "Kosongkan"
        btnMkKosongkan.UseVisualStyleBackColor = False
        ' 
        ' btnMkHapus
        ' 
        btnMkHapus.BackColor = Color.White
        btnMkHapus.Cursor = Cursors.Hand
        btnMkHapus.Enabled = False
        btnMkHapus.FlatAppearance.BorderColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnMkHapus.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(235), CByte(236))
        btnMkHapus.FlatStyle = FlatStyle.Flat
        btnMkHapus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnMkHapus.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnMkHapus.Location = New Point(254, 0)
        btnMkHapus.Margin = New Padding(0, 0, 8, 8)
        btnMkHapus.Name = "btnMkHapus"
        btnMkHapus.Size = New Size(80, 42)
        btnMkHapus.TabIndex = 9
        btnMkHapus.Text = "Hapus"
        btnMkHapus.UseVisualStyleBackColor = False
        ' 
        ' btnMkSimpan
        ' 
        btnMkSimpan.BackColor = Color.White
        btnMkSimpan.Cursor = Cursors.Hand
        btnMkSimpan.Enabled = False
        btnMkSimpan.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnMkSimpan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnMkSimpan.FlatStyle = FlatStyle.Flat
        btnMkSimpan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnMkSimpan.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnMkSimpan.Location = New Point(164, 0)
        btnMkSimpan.Margin = New Padding(0, 0, 8, 8)
        btnMkSimpan.Name = "btnMkSimpan"
        btnMkSimpan.Size = New Size(82, 42)
        btnMkSimpan.TabIndex = 8
        btnMkSimpan.Text = "Simpan"
        btnMkSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnMkTambah
        ' 
        btnMkTambah.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnMkTambah.Cursor = Cursors.Hand
        btnMkTambah.FlatAppearance.BorderSize = 0
        btnMkTambah.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnMkTambah.FlatStyle = FlatStyle.Flat
        btnMkTambah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnMkTambah.ForeColor = Color.White
        btnMkTambah.Location = New Point(0, 0)
        btnMkTambah.Margin = New Padding(0, 0, 8, 8)
        btnMkTambah.Name = "btnMkTambah"
        btnMkTambah.Size = New Size(156, 42)
        btnMkTambah.TabIndex = 7
        btnMkTambah.Text = "Tambah mata kuliah"
        btnMkTambah.UseVisualStyleBackColor = False
        ' 
        ' lblMkError
        ' 
        lblMkError.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblMkError.Font = New Font("Segoe UI", 9.0F)
        lblMkError.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblMkError.Location = New Point(0, 120)
        lblMkError.Name = "lblMkError"
        lblMkError.Size = New Size(445, 42)
        lblMkError.TabIndex = 6
        ' 
        ' cmbMkDosen
        ' 
        cmbMkDosen.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cmbMkDosen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMkDosen.Font = New Font("Segoe UI", 10.0F)
        cmbMkDosen.FormattingEnabled = True
        cmbMkDosen.Location = New Point(208, 86)
        cmbMkDosen.Name = "cmbMkDosen"
        cmbMkDosen.Size = New Size(237, 31)
        cmbMkDosen.TabIndex = 7
        ' 
        ' lblMkDosen
        ' 
        lblMkDosen.AutoSize = True
        lblMkDosen.Font = New Font("Segoe UI", 9.0F)
        lblMkDosen.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblMkDosen.Location = New Point(208, 62)
        lblMkDosen.Name = "lblMkDosen"
        lblMkDosen.Size = New Size(127, 20)
        lblMkDosen.TabIndex = 6
        lblMkDosen.Text = "Dosen pengampu"
        ' 
        ' cmbMkKelas
        ' 
        cmbMkKelas.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbMkKelas.AutoCompleteSource = AutoCompleteSource.ListItems
        cmbMkKelas.Font = New Font("Segoe UI", 10.0F)
        cmbMkKelas.FormattingEnabled = True
        cmbMkKelas.Location = New Point(0, 86)
        cmbMkKelas.MaxLength = 30
        cmbMkKelas.Name = "cmbMkKelas"
        cmbMkKelas.Size = New Size(196, 31)
        cmbMkKelas.TabIndex = 3
        ' 
        ' lblMkKelas
        ' 
        lblMkKelas.AutoSize = True
        lblMkKelas.Font = New Font("Segoe UI", 9.0F)
        lblMkKelas.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblMkKelas.Location = New Point(0, 62)
        lblMkKelas.Name = "lblMkKelas"
        lblMkKelas.Size = New Size(44, 20)
        lblMkKelas.TabIndex = 2
        lblMkKelas.Text = "Kelas"
        ' 
        ' txtMkRuang
        ' 
        txtMkRuang.Font = New Font("Segoe UI", 10.0F)
        txtMkRuang.Location = New Point(152, 86)
        txtMkRuang.MaxLength = 20
        txtMkRuang.Name = "txtMkRuang"
        txtMkRuang.Size = New Size(124, 30)
        txtMkRuang.TabIndex = 5
        txtMkRuang.Visible = False
        ' 
        ' lblMkRuang
        ' 
        lblMkRuang.AutoSize = True
        lblMkRuang.Font = New Font("Segoe UI", 9.0F)
        lblMkRuang.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblMkRuang.Location = New Point(152, 62)
        lblMkRuang.Name = "lblMkRuang"
        lblMkRuang.Size = New Size(122, 20)
        lblMkRuang.TabIndex = 4
        lblMkRuang.Text = "Ruang (opsional)"
        lblMkRuang.Visible = False
        ' 
        ' txtMkNama
        ' 
        txtMkNama.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtMkNama.Font = New Font("Segoe UI", 10.0F)
        txtMkNama.Location = New Point(0, 24)
        txtMkNama.MaxLength = 100
        txtMkNama.Name = "txtMkNama"
        txtMkNama.Size = New Size(445, 30)
        txtMkNama.TabIndex = 1
        ' 
        ' lblMkNama
        ' 
        lblMkNama.AutoSize = True
        lblMkNama.Font = New Font("Segoe UI", 9.0F)
        lblMkNama.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblMkNama.Location = New Point(0, 0)
        lblMkNama.Name = "lblMkNama"
        lblMkNama.Size = New Size(130, 20)
        lblMkNama.TabIndex = 0
        lblMkNama.Text = "Nama mata kuliah"
        ' 
        ' pnlMkHeaderBar
        ' 
        pnlMkHeaderBar.Controls.Add(cmbKelolaPeriode)
        pnlMkHeaderBar.Controls.Add(lblMkTitle)
        pnlMkHeaderBar.Dock = DockStyle.Top
        pnlMkHeaderBar.Location = New Point(20, 20)
        pnlMkHeaderBar.Name = "pnlMkHeaderBar"
        pnlMkHeaderBar.Size = New Size(445, 44)
        pnlMkHeaderBar.TabIndex = 0
        ' 
        ' cmbKelolaPeriode
        ' 
        cmbKelolaPeriode.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cmbKelolaPeriode.Cursor = Cursors.Hand
        cmbKelolaPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelolaPeriode.Font = New Font("Segoe UI", 9.5F)
        cmbKelolaPeriode.FormattingEnabled = True
        cmbKelolaPeriode.Location = New Point(205, 3)
        cmbKelolaPeriode.Name = "cmbKelolaPeriode"
        cmbKelolaPeriode.Size = New Size(240, 29)
        cmbKelolaPeriode.TabIndex = 1
        ' 
        ' lblMkTitle
        ' 
        lblMkTitle.Dock = DockStyle.Left
        lblMkTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblMkTitle.ForeColor = Color.FromArgb(CByte(33), CByte(37), CByte(41))
        lblMkTitle.Location = New Point(0, 0)
        lblMkTitle.Name = "lblMkTitle"
        lblMkTitle.Size = New Size(240, 44)
        lblMkTitle.TabIndex = 0
        lblMkTitle.Text = "Mata kuliah"
        ' 
        ' lblKelolaError
        ' 
        lblKelolaError.Dock = DockStyle.Top
        lblKelolaError.Font = New Font("Segoe UI", 9.5F)
        lblKelolaError.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblKelolaError.Location = New Point(32, 80)
        lblKelolaError.Name = "lblKelolaError"
        lblKelolaError.Size = New Size(902, 32)
        lblKelolaError.TabIndex = 1
        lblKelolaError.Visible = False
        ' 
        ' lblKelolaTitle
        ' 
        lblKelolaTitle.Dock = DockStyle.Top
        lblKelolaTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblKelolaTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblKelolaTitle.Location = New Point(32, 24)
        lblKelolaTitle.Name = "lblKelolaTitle"
        lblKelolaTitle.Size = New Size(902, 56)
        lblKelolaTitle.TabIndex = 0
        lblKelolaTitle.Text = "Dosen && Mata Kuliah"
        ' 
        ' pnlPertanyaan
        ' 
        pnlPertanyaan.AutoScroll = True
        pnlPertanyaan.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlPertanyaan.Controls.Add(pnlPertanyaanCard)
        pnlPertanyaan.Controls.Add(lblPertanyaanHint)
        pnlPertanyaan.Controls.Add(lblPertanyaanSummary)
        pnlPertanyaan.Controls.Add(lblPertanyaanTitle)
        pnlPertanyaan.Dock = DockStyle.Fill
        pnlPertanyaan.Location = New Point(274, 0)
        pnlPertanyaan.Name = "pnlPertanyaan"
        pnlPertanyaan.Padding = New Padding(32, 24, 32, 24)
        pnlPertanyaan.Size = New Size(966, 740)
        pnlPertanyaan.TabIndex = 3
        pnlPertanyaan.Visible = False
        ' 
        ' pnlPertanyaanCard
        ' 
        pnlPertanyaanCard.BackColor = Color.White
        pnlPertanyaanCard.Controls.Add(dgvPertanyaan)
        pnlPertanyaanCard.Controls.Add(pnlPertanyaanForm)
        pnlPertanyaanCard.Dock = DockStyle.Fill
        pnlPertanyaanCard.Location = New Point(32, 164)
        pnlPertanyaanCard.MinimumSize = New Size(620, 440)
        pnlPertanyaanCard.Name = "pnlPertanyaanCard"
        pnlPertanyaanCard.Padding = New Padding(20)
        pnlPertanyaanCard.Size = New Size(902, 552)
        pnlPertanyaanCard.TabIndex = 3
        ' 
        ' dgvPertanyaan
        ' 
        dgvPertanyaan.ColumnHeadersHeight = 29
        dgvPertanyaan.Columns.AddRange(New DataGridViewColumn() {colQNomor, colQKompetensi, colQTeks, colQStatus, colQJawaban})
        dgvPertanyaan.Dock = DockStyle.Fill
        dgvPertanyaan.Location = New Point(20, 270)
        dgvPertanyaan.Name = "dgvPertanyaan"
        dgvPertanyaan.RowHeadersWidth = 51
        dgvPertanyaan.Size = New Size(862, 262)
        dgvPertanyaan.TabIndex = 1
        ' 
        ' colQNomor
        ' 
        colQNomor.FillWeight = 6.0F
        colQNomor.HeaderText = "No"
        colQNomor.MinimumWidth = 6
        colQNomor.Name = "colQNomor"
        colQNomor.ReadOnly = True
        colQNomor.SortMode = DataGridViewColumnSortMode.NotSortable
        colQNomor.Width = 125
        ' 
        ' colQKompetensi
        ' 
        colQKompetensi.FillWeight = 18.0F
        colQKompetensi.HeaderText = "Kompetensi"
        colQKompetensi.MinimumWidth = 6
        colQKompetensi.Name = "colQKompetensi"
        colQKompetensi.ReadOnly = True
        colQKompetensi.SortMode = DataGridViewColumnSortMode.NotSortable
        colQKompetensi.Width = 125
        ' 
        ' colQTeks
        ' 
        colQTeks.FillWeight = 56.0F
        colQTeks.HeaderText = "Pertanyaan"
        colQTeks.MinimumWidth = 6
        colQTeks.Name = "colQTeks"
        colQTeks.ReadOnly = True
        colQTeks.SortMode = DataGridViewColumnSortMode.NotSortable
        colQTeks.Width = 125
        ' 
        ' colQStatus
        ' 
        colQStatus.FillWeight = 10.0F
        colQStatus.HeaderText = "Status"
        colQStatus.MinimumWidth = 6
        colQStatus.Name = "colQStatus"
        colQStatus.ReadOnly = True
        colQStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colQStatus.Width = 125
        ' 
        ' colQJawaban
        ' 
        colQJawaban.FillWeight = 10.0F
        colQJawaban.HeaderText = "Dijawab"
        colQJawaban.MinimumWidth = 6
        colQJawaban.Name = "colQJawaban"
        colQJawaban.ReadOnly = True
        colQJawaban.SortMode = DataGridViewColumnSortMode.NotSortable
        colQJawaban.Width = 125
        ' 
        ' pnlPertanyaanForm
        ' 
        pnlPertanyaanForm.Controls.Add(btnPKosongkan)
        pnlPertanyaanForm.Controls.Add(btnPHapus)
        pnlPertanyaanForm.Controls.Add(btnPSimpan)
        pnlPertanyaanForm.Controls.Add(btnPTambah)
        pnlPertanyaanForm.Controls.Add(lblPPesan)
        pnlPertanyaanForm.Controls.Add(txtPTeks)
        pnlPertanyaanForm.Controls.Add(lblPTeks)
        pnlPertanyaanForm.Controls.Add(chkPAktif)
        pnlPertanyaanForm.Controls.Add(cmbPKompetensi)
        pnlPertanyaanForm.Controls.Add(lblPKompetensi)
        pnlPertanyaanForm.Dock = DockStyle.Top
        pnlPertanyaanForm.Location = New Point(20, 20)
        pnlPertanyaanForm.Name = "pnlPertanyaanForm"
        pnlPertanyaanForm.Size = New Size(862, 250)
        pnlPertanyaanForm.TabIndex = 0
        ' 
        ' btnPKosongkan
        ' 
        btnPKosongkan.BackColor = Color.White
        btnPKosongkan.Cursor = Cursors.Hand
        btnPKosongkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(206), CByte(212), CByte(218))
        btnPKosongkan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(239), CByte(232))
        btnPKosongkan.FlatStyle = FlatStyle.Flat
        btnPKosongkan.Font = New Font("Segoe UI", 9.5F)
        btnPKosongkan.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        btnPKosongkan.Location = New Point(364, 192)
        btnPKosongkan.Name = "btnPKosongkan"
        btnPKosongkan.Size = New Size(120, 42)
        btnPKosongkan.TabIndex = 9
        btnPKosongkan.Text = "Kosongkan"
        btnPKosongkan.UseVisualStyleBackColor = False
        ' 
        ' btnPHapus
        ' 
        btnPHapus.BackColor = Color.White
        btnPHapus.Cursor = Cursors.Hand
        btnPHapus.Enabled = False
        btnPHapus.FlatAppearance.BorderColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnPHapus.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(235), CByte(236))
        btnPHapus.FlatStyle = FlatStyle.Flat
        btnPHapus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnPHapus.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnPHapus.Location = New Point(272, 192)
        btnPHapus.Name = "btnPHapus"
        btnPHapus.Size = New Size(84, 42)
        btnPHapus.TabIndex = 8
        btnPHapus.Text = "Hapus"
        btnPHapus.UseVisualStyleBackColor = False
        ' 
        ' btnPSimpan
        ' 
        btnPSimpan.BackColor = Color.White
        btnPSimpan.Cursor = Cursors.Hand
        btnPSimpan.Enabled = False
        btnPSimpan.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnPSimpan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnPSimpan.FlatStyle = FlatStyle.Flat
        btnPSimpan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnPSimpan.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnPSimpan.Location = New Point(168, 192)
        btnPSimpan.Name = "btnPSimpan"
        btnPSimpan.Size = New Size(96, 42)
        btnPSimpan.TabIndex = 7
        btnPSimpan.Text = "Simpan"
        btnPSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnPTambah
        ' 
        btnPTambah.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnPTambah.Cursor = Cursors.Hand
        btnPTambah.FlatAppearance.BorderSize = 0
        btnPTambah.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnPTambah.FlatStyle = FlatStyle.Flat
        btnPTambah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnPTambah.ForeColor = Color.White
        btnPTambah.Location = New Point(0, 192)
        btnPTambah.Name = "btnPTambah"
        btnPTambah.Size = New Size(160, 42)
        btnPTambah.TabIndex = 6
        btnPTambah.Text = "Tambah butir"
        btnPTambah.UseVisualStyleBackColor = False
        ' 
        ' lblPPesan
        ' 
        lblPPesan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblPPesan.Font = New Font("Segoe UI", 9.0F)
        lblPPesan.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblPPesan.Location = New Point(0, 160)
        lblPPesan.Name = "lblPPesan"
        lblPPesan.Size = New Size(862, 24)
        lblPPesan.TabIndex = 5
        ' 
        ' txtPTeks
        ' 
        txtPTeks.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtPTeks.Font = New Font("Segoe UI", 10.0F)
        txtPTeks.Location = New Point(0, 90)
        txtPTeks.MaxLength = 255
        txtPTeks.Multiline = True
        txtPTeks.Name = "txtPTeks"
        txtPTeks.ScrollBars = ScrollBars.Vertical
        txtPTeks.Size = New Size(862, 64)
        txtPTeks.TabIndex = 4
        ' 
        ' lblPTeks
        ' 
        lblPTeks.AutoSize = True
        lblPTeks.Font = New Font("Segoe UI", 9.0F)
        lblPTeks.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblPTeks.Location = New Point(0, 66)
        lblPTeks.Name = "lblPTeks"
        lblPTeks.Size = New Size(251, 20)
        lblPTeks.TabIndex = 3
        lblPTeks.Text = "Teks pertanyaan (maks. 255 karakter)"
        ' 
        ' chkPAktif
        ' 
        chkPAktif.AutoSize = True
        chkPAktif.Checked = True
        chkPAktif.CheckState = CheckState.Checked
        chkPAktif.Cursor = Cursors.Hand
        chkPAktif.Font = New Font("Segoe UI", 9.5F)
        chkPAktif.ForeColor = Color.FromArgb(CByte(33), CByte(37), CByte(41))
        chkPAktif.Location = New Point(324, 27)
        chkPAktif.Name = "chkPAktif"
        chkPAktif.Size = New Size(289, 25)
        chkPAktif.TabIndex = 2
        chkPAktif.Text = "Aktif (muncul di formulir mahasiswa)"
        chkPAktif.UseVisualStyleBackColor = True
        ' 
        ' cmbPKompetensi
        ' 
        cmbPKompetensi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPKompetensi.Font = New Font("Segoe UI", 10.0F)
        cmbPKompetensi.FormattingEnabled = True
        cmbPKompetensi.Location = New Point(0, 24)
        cmbPKompetensi.Name = "cmbPKompetensi"
        cmbPKompetensi.Size = New Size(300, 31)
        cmbPKompetensi.TabIndex = 1
        ' 
        ' lblPKompetensi
        ' 
        lblPKompetensi.AutoSize = True
        lblPKompetensi.Font = New Font("Segoe UI", 9.0F)
        lblPKompetensi.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblPKompetensi.Location = New Point(0, 0)
        lblPKompetensi.Name = "lblPKompetensi"
        lblPKompetensi.Size = New Size(88, 20)
        lblPKompetensi.TabIndex = 0
        lblPKompetensi.Text = "Kompetensi"
        ' 
        ' lblPertanyaanHint
        ' 
        lblPertanyaanHint.Dock = DockStyle.Top
        lblPertanyaanHint.Font = New Font("Segoe UI", 9.5F)
        lblPertanyaanHint.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblPertanyaanHint.Location = New Point(32, 112)
        lblPertanyaanHint.Name = "lblPertanyaanHint"
        lblPertanyaanHint.Size = New Size(902, 52)
        lblPertanyaanHint.TabIndex = 2
        lblPertanyaanHint.Text = resources.GetString("lblPertanyaanHint.Text")
        ' 
        ' lblPertanyaanSummary
        ' 
        lblPertanyaanSummary.Dock = DockStyle.Top
        lblPertanyaanSummary.Font = New Font("Segoe UI", 11.0F)
        lblPertanyaanSummary.ForeColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        lblPertanyaanSummary.Location = New Point(32, 80)
        lblPertanyaanSummary.Name = "lblPertanyaanSummary"
        lblPertanyaanSummary.Size = New Size(902, 32)
        lblPertanyaanSummary.TabIndex = 1
        lblPertanyaanSummary.Text = "Memuat data..."
        ' 
        ' lblPertanyaanTitle
        ' 
        lblPertanyaanTitle.Dock = DockStyle.Top
        lblPertanyaanTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblPertanyaanTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblPertanyaanTitle.Location = New Point(32, 24)
        lblPertanyaanTitle.Name = "lblPertanyaanTitle"
        lblPertanyaanTitle.Size = New Size(902, 56)
        lblPertanyaanTitle.TabIndex = 0
        lblPertanyaanTitle.Text = "Butir Pertanyaan EDOM"
        ' 
        ' pnlRekapSkor
        ' 
        pnlRekapSkor.AutoScroll = True
        pnlRekapSkor.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlRekapSkor.Controls.Add(dgvRekapSkor)
        pnlRekapSkor.Controls.Add(pnlRekapState)
        pnlRekapSkor.Controls.Add(pnlRekapSpacer)
        pnlRekapSkor.Controls.Add(pnlRekapFilter)
        pnlRekapSkor.Controls.Add(lblRekapHint)
        pnlRekapSkor.Controls.Add(pnlRekapHeader)
        pnlRekapSkor.Dock = DockStyle.Fill
        pnlRekapSkor.Location = New Point(274, 0)
        pnlRekapSkor.Name = "pnlRekapSkor"
        pnlRekapSkor.Padding = New Padding(32, 24, 32, 24)
        pnlRekapSkor.Size = New Size(966, 740)
        pnlRekapSkor.TabIndex = 4
        pnlRekapSkor.Visible = False
        ' 
        ' dgvRekapSkor
        ' 
        dgvRekapSkor.ColumnHeadersHeight = 29
        dgvRekapSkor.Columns.AddRange(New DataGridViewColumn() {colRNo, colRNama, colRNip, colRProdi, colRKelas, colRResponden, colRPed, colRProf, colRKep, colRSos, colRFuzzyZ, colRPredikat, colRAksi})
        dgvRekapSkor.Dock = DockStyle.Fill
        dgvRekapSkor.Location = New Point(32, 392)
        dgvRekapSkor.MinimumSize = New Size(560, 220)
        dgvRekapSkor.Name = "dgvRekapSkor"
        dgvRekapSkor.RowHeadersWidth = 51
        dgvRekapSkor.Size = New Size(902, 324)
        dgvRekapSkor.TabIndex = 5
        dgvRekapSkor.Visible = False
        ' 
        ' colRNo
        ' 
        colRNo.FillWeight = 4.5F
        colRNo.HeaderText = "No"
        colRNo.MinimumWidth = 34
        colRNo.Name = "colRNo"
        colRNo.ReadOnly = True
        colRNo.Width = 36
        ' 
        ' colRNama
        ' 
        colRNama.FillWeight = 21.0F
        colRNama.HeaderText = "Nama Dosen"
        colRNama.MinimumWidth = 150
        colRNama.Name = "colRNama"
        colRNama.ReadOnly = True
        colRNama.Width = 175
        ' 
        ' colRNip
        ' 
        colRNip.FillWeight = 14.0F
        colRNip.HeaderText = "NIP"
        colRNip.MinimumWidth = 110
        colRNip.Name = "colRNip"
        colRNip.ReadOnly = True
        colRNip.Width = 118
        ' 
        ' colRProdi
        ' 
        colRProdi.FillWeight = 6.5F
        colRProdi.HeaderText = "Prodi"
        colRProdi.MinimumWidth = 50
        colRProdi.Name = "colRProdi"
        colRProdi.ReadOnly = True
        colRProdi.Width = 56
        ' 
        ' colRKelas
        ' 
        colRKelas.FillWeight = 5.5F
        colRKelas.HeaderText = "Kelas"
        colRKelas.MinimumWidth = 46
        colRKelas.Name = "colRKelas"
        colRKelas.ReadOnly = True
        colRKelas.Width = 48
        ' 
        ' colRResponden
        ' 
        colRResponden.FillWeight = 8.0F
        colRResponden.HeaderText = "Responden"
        colRResponden.MinimumWidth = 68
        colRResponden.Name = "colRResponden"
        colRResponden.ReadOnly = True
        colRResponden.Width = 72
        ' 
        ' colRPed
        ' 
        colRPed.FillWeight = 5.0F
        colRPed.HeaderText = "Ped"
        colRPed.MinimumWidth = 42
        colRPed.Name = "colRPed"
        colRPed.ReadOnly = True
        colRPed.ToolTipText = "Rata-rata Kompetensi Pedagogik (1-5)"
        colRPed.Width = 44
        ' 
        ' colRProf
        ' 
        colRProf.FillWeight = 5.0F
        colRProf.HeaderText = "Prof"
        colRProf.MinimumWidth = 42
        colRProf.Name = "colRProf"
        colRProf.ReadOnly = True
        colRProf.ToolTipText = "Rata-rata Kompetensi Profesional (1-5)"
        colRProf.Width = 44
        ' 
        ' colRKep
        ' 
        colRKep.FillWeight = 5.0F
        colRKep.HeaderText = "Kep"
        colRKep.MinimumWidth = 42
        colRKep.Name = "colRKep"
        colRKep.ReadOnly = True
        colRKep.ToolTipText = "Rata-rata Kompetensi Kepribadian (1-5)"
        colRKep.Width = 44
        ' 
        ' colRSos
        ' 
        colRSos.FillWeight = 5.0F
        colRSos.HeaderText = "Sos"
        colRSos.MinimumWidth = 42
        colRSos.Name = "colRSos"
        colRSos.ReadOnly = True
        colRSos.ToolTipText = "Rata-rata Kompetensi Sosial (1-5)"
        colRSos.Width = 44
        ' 
        ' colRFuzzyZ
        ' 
        colRFuzzyZ.FillWeight = 6.5F
        colRFuzzyZ.HeaderText = "Nilai Z"
        colRFuzzyZ.MinimumWidth = 54
        colRFuzzyZ.Name = "colRFuzzyZ"
        colRFuzzyZ.ReadOnly = True
        colRFuzzyZ.ToolTipText = "Indeks Kinerja Fuzzy Tsukamoto (0-100)"
        colRFuzzyZ.Width = 58
        ' 
        ' colRPredikat
        ' 
        colRPredikat.FillWeight = 9.0F
        colRPredikat.HeaderText = "Predikat"
        colRPredikat.MinimumWidth = 82
        colRPredikat.Name = "colRPredikat"
        colRPredikat.ReadOnly = True
        colRPredikat.Width = 86
        ' 
        ' colRAksi
        ' 
        colRAksi.FillWeight = 8.0F
        colRAksi.HeaderText = "Rincian"
        colRAksi.MinimumWidth = 74
        colRAksi.Name = "colRAksi"
        colRAksi.ReadOnly = True
        colRAksi.Width = 76
        ' 
        ' pnlRekapState
        ' 
        pnlRekapState.BackColor = Color.White
        pnlRekapState.Controls.Add(btnRekapRetry)
        pnlRekapState.Controls.Add(lblRekapState)
        pnlRekapState.Dock = DockStyle.Top
        pnlRekapState.Location = New Point(32, 268)
        pnlRekapState.Name = "pnlRekapState"
        pnlRekapState.Size = New Size(902, 124)
        pnlRekapState.TabIndex = 4
        ' 
        ' btnRekapRetry
        ' 
        btnRekapRetry.BackColor = Color.White
        btnRekapRetry.Cursor = Cursors.Hand
        btnRekapRetry.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRekapRetry.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnRekapRetry.FlatStyle = FlatStyle.Flat
        btnRekapRetry.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnRekapRetry.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRekapRetry.Location = New Point(24, 70)
        btnRekapRetry.Name = "btnRekapRetry"
        btnRekapRetry.Size = New Size(140, 40)
        btnRekapRetry.TabIndex = 1
        btnRekapRetry.Text = "Coba lagi"
        btnRekapRetry.UseVisualStyleBackColor = False
        btnRekapRetry.Visible = False
        ' 
        ' lblRekapState
        ' 
        lblRekapState.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblRekapState.Font = New Font("Segoe UI", 10.0F)
        lblRekapState.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblRekapState.Location = New Point(24, 20)
        lblRekapState.Name = "lblRekapState"
        lblRekapState.Size = New Size(854, 46)
        lblRekapState.TabIndex = 0
        lblRekapState.Text = "Memuat rekap skor dosen..."
        ' 
        ' pnlRekapSpacer
        ' 
        pnlRekapSpacer.BackColor = Color.Transparent
        pnlRekapSpacer.Dock = DockStyle.Top
        pnlRekapSpacer.Location = New Point(32, 254)
        pnlRekapSpacer.Name = "pnlRekapSpacer"
        pnlRekapSpacer.Size = New Size(902, 14)
        pnlRekapSpacer.TabIndex = 3
        ' 
        ' pnlRekapFilter
        ' 
        pnlRekapFilter.BackColor = Color.White
        pnlRekapFilter.Controls.Add(tblRekapFilter)
        pnlRekapFilter.Dock = DockStyle.Top
        pnlRekapFilter.Location = New Point(32, 170)
        pnlRekapFilter.Name = "pnlRekapFilter"
        pnlRekapFilter.Padding = New Padding(16, 12, 16, 12)
        pnlRekapFilter.Size = New Size(902, 84)
        pnlRekapFilter.TabIndex = 2
        ' 
        ' tblRekapFilter
        ' 
        tblRekapFilter.ColumnCount = 4
        tblRekapFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.0F))
        tblRekapFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.0F))
        tblRekapFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.0F))
        tblRekapFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        tblRekapFilter.Controls.Add(lblRekapPeriode, 0, 0)
        tblRekapFilter.Controls.Add(cmbRekapPeriode, 0, 1)
        tblRekapFilter.Controls.Add(lblRekapProdi, 1, 0)
        tblRekapFilter.Controls.Add(cmbRekapProdi, 1, 1)
        tblRekapFilter.Controls.Add(lblRekapPredikat, 2, 0)
        tblRekapFilter.Controls.Add(cmbRekapPredikat, 2, 1)
        tblRekapFilter.Controls.Add(lblRekapCari, 3, 0)
        tblRekapFilter.Controls.Add(txtCariRekapDosen, 3, 1)
        tblRekapFilter.Dock = DockStyle.Fill
        tblRekapFilter.Location = New Point(16, 12)
        tblRekapFilter.Name = "tblRekapFilter"
        tblRekapFilter.RowCount = 2
        tblRekapFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 38.0F))
        tblRekapFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 62.0F))
        tblRekapFilter.Size = New Size(870, 60)
        tblRekapFilter.TabIndex = 0
        ' 
        ' lblRekapPeriode
        ' 
        lblRekapPeriode.AutoSize = True
        lblRekapPeriode.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblRekapPeriode.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRekapPeriode.Location = New Point(0, 0)
        lblRekapPeriode.Margin = New Padding(0, 0, 12, 0)
        lblRekapPeriode.Name = "lblRekapPeriode"
        lblRekapPeriode.Size = New Size(176, 20)
        lblRekapPeriode.TabIndex = 0
        lblRekapPeriode.Text = "Tahun Ajaran / Semester"
        ' 
        ' cmbRekapPeriode
        ' 
        cmbRekapPeriode.Cursor = Cursors.Hand
        cmbRekapPeriode.Dock = DockStyle.Fill
        cmbRekapPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRekapPeriode.Font = New Font("Segoe UI", 10.0F)
        cmbRekapPeriode.FormattingEnabled = True
        cmbRekapPeriode.Location = New Point(0, 24)
        cmbRekapPeriode.Margin = New Padding(0, 2, 14, 0)
        cmbRekapPeriode.Name = "cmbRekapPeriode"
        cmbRekapPeriode.Size = New Size(229, 31)
        cmbRekapPeriode.TabIndex = 1
        ' 
        ' lblRekapProdi
        ' 
        lblRekapProdi.AutoSize = True
        lblRekapProdi.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblRekapProdi.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRekapProdi.Location = New Point(243, 0)
        lblRekapProdi.Margin = New Padding(0, 0, 12, 0)
        lblRekapProdi.Name = "lblRekapProdi"
        lblRekapProdi.Size = New Size(108, 20)
        lblRekapProdi.TabIndex = 2
        lblRekapProdi.Text = "Program Studi"
        ' 
        ' cmbRekapProdi
        ' 
        cmbRekapProdi.Cursor = Cursors.Hand
        cmbRekapProdi.Dock = DockStyle.Fill
        cmbRekapProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRekapProdi.Font = New Font("Segoe UI", 10.0F)
        cmbRekapProdi.FormattingEnabled = True
        cmbRekapProdi.Location = New Point(243, 24)
        cmbRekapProdi.Margin = New Padding(0, 2, 14, 0)
        cmbRekapProdi.Name = "cmbRekapProdi"
        cmbRekapProdi.Size = New Size(125, 31)
        cmbRekapProdi.TabIndex = 3
        ' 
        ' lblRekapPredikat
        ' 
        lblRekapPredikat.AutoSize = True
        lblRekapPredikat.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblRekapPredikat.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRekapPredikat.Location = New Point(382, 0)
        lblRekapPredikat.Margin = New Padding(0, 0, 12, 0)
        lblRekapPredikat.Name = "lblRekapPredikat"
        lblRekapPredikat.Size = New Size(110, 20)
        lblRekapPredikat.TabIndex = 4
        lblRekapPredikat.Text = "Predikat Fuzzy"
        ' 
        ' cmbRekapPredikat
        ' 
        cmbRekapPredikat.Cursor = Cursors.Hand
        cmbRekapPredikat.Dock = DockStyle.Fill
        cmbRekapPredikat.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRekapPredikat.Font = New Font("Segoe UI", 10.0F)
        cmbRekapPredikat.FormattingEnabled = True
        cmbRekapPredikat.Location = New Point(382, 24)
        cmbRekapPredikat.Margin = New Padding(0, 2, 14, 0)
        cmbRekapPredikat.Name = "cmbRekapPredikat"
        cmbRekapPredikat.Size = New Size(177, 31)
        cmbRekapPredikat.TabIndex = 5
        ' 
        ' lblRekapCari
        ' 
        lblRekapCari.AutoSize = True
        lblRekapCari.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblRekapCari.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRekapCari.Location = New Point(573, 0)
        lblRekapCari.Margin = New Padding(0)
        lblRekapCari.Name = "lblRekapCari"
        lblRekapCari.Size = New Size(156, 20)
        lblRekapCari.TabIndex = 6
        lblRekapCari.Text = "Cari Nama / NIP Dosen"
        ' 
        ' txtCariRekapDosen
        ' 
        txtCariRekapDosen.Dock = DockStyle.Fill
        txtCariRekapDosen.Font = New Font("Segoe UI", 10.0F)
        txtCariRekapDosen.Location = New Point(573, 24)
        txtCariRekapDosen.Margin = New Padding(0, 2, 0, 0)
        txtCariRekapDosen.Name = "txtCariRekapDosen"
        txtCariRekapDosen.PlaceholderText = "Ketik nama atau NIP dosen..."
        txtCariRekapDosen.Size = New Size(297, 30)
        txtCariRekapDosen.TabIndex = 7
        ' 
        ' lblRekapHint
        ' 
        lblRekapHint.Dock = DockStyle.Top
        lblRekapHint.Font = New Font("Segoe UI", 9.5F)
        lblRekapHint.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblRekapHint.Location = New Point(32, 134)
        lblRekapHint.Name = "lblRekapHint"
        lblRekapHint.Size = New Size(902, 48)
        lblRekapHint.TabIndex = 1
        lblRekapHint.Text = "Diurutkan dari Indeks Fuzzy Z tertinggi. Klik ""Lihat Butir"" atau klik ganda baris yang sudah dinilai untuk melihat rincian per butir."
        ' 
        ' pnlRekapHeader
        ' 
        pnlRekapHeader.Controls.Add(lblRekapLastUpdated)
        pnlRekapHeader.Controls.Add(btnRekapRefresh)
        pnlRekapHeader.Controls.Add(lblRekapSummary)
        pnlRekapHeader.Controls.Add(lblRekapTitle)
        pnlRekapHeader.Dock = DockStyle.Top
        pnlRekapHeader.Location = New Point(32, 24)
        pnlRekapHeader.Name = "pnlRekapHeader"
        pnlRekapHeader.Size = New Size(902, 110)
        pnlRekapHeader.TabIndex = 0
        ' 
        ' lblRekapLastUpdated
        ' 
        lblRekapLastUpdated.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblRekapLastUpdated.Font = New Font("Segoe UI", 9.0F)
        lblRekapLastUpdated.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblRekapLastUpdated.Location = New Point(692, 58)
        lblRekapLastUpdated.Name = "lblRekapLastUpdated"
        lblRekapLastUpdated.Size = New Size(210, 22)
        lblRekapLastUpdated.TabIndex = 3
        lblRekapLastUpdated.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' btnRekapRefresh
        ' 
        btnRekapRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRekapRefresh.BackColor = Color.White
        btnRekapRefresh.Cursor = Cursors.Hand
        btnRekapRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRekapRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnRekapRefresh.FlatStyle = FlatStyle.Flat
        btnRekapRefresh.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnRekapRefresh.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRekapRefresh.Location = New Point(752, 8)
        btnRekapRefresh.Name = "btnRekapRefresh"
        btnRekapRefresh.Size = New Size(150, 44)
        btnRekapRefresh.TabIndex = 2
        btnRekapRefresh.Text = "Muat ulang"
        btnRekapRefresh.UseVisualStyleBackColor = False
        ' 
        ' lblRekapSummary
        ' 
        lblRekapSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblRekapSummary.AutoEllipsis = True
        lblRekapSummary.Font = New Font("Segoe UI", 10.5F)
        lblRekapSummary.ForeColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        lblRekapSummary.Location = New Point(2, 56)
        lblRekapSummary.Name = "lblRekapSummary"
        lblRekapSummary.Size = New Size(684, 28)
        lblRekapSummary.TabIndex = 1
        lblRekapSummary.Text = "Memuat data..."
        ' 
        ' lblRekapTitle
        ' 
        lblRekapTitle.AutoSize = True
        lblRekapTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblRekapTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRekapTitle.Location = New Point(0, 6)
        lblRekapTitle.Name = "lblRekapTitle"
        lblRekapTitle.Size = New Size(268, 41)
        lblRekapTitle.TabIndex = 0
        lblRekapTitle.Text = "Rekap Skor Dosen"
        ' 
        ' pnlAkun
        ' 
        pnlAkun.AutoScroll = True
        pnlAkun.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlAkun.Controls.Add(pnlAkunCard)
        pnlAkun.Controls.Add(pnlAkunHeader)
        pnlAkun.Dock = DockStyle.Fill
        pnlAkun.Location = New Point(274, 0)
        pnlAkun.Name = "pnlAkun"
        pnlAkun.Padding = New Padding(32, 24, 32, 24)
        pnlAkun.Size = New Size(966, 740)
        pnlAkun.TabIndex = 5
        pnlAkun.Visible = False
        ' 
        ' pnlAkunCard
        ' 
        pnlAkunCard.BackColor = Color.White
        pnlAkunCard.Controls.Add(dgvAkun)
        pnlAkunCard.Controls.Add(pnlAkunSearch)
        pnlAkunCard.Controls.Add(pnlAkunForm)
        pnlAkunCard.Dock = DockStyle.Fill
        pnlAkunCard.Location = New Point(32, 114)
        pnlAkunCard.MinimumSize = New Size(560, 400)
        pnlAkunCard.Name = "pnlAkunCard"
        pnlAkunCard.Padding = New Padding(20)
        pnlAkunCard.Size = New Size(902, 602)
        pnlAkunCard.TabIndex = 1
        ' 
        ' dgvAkun
        ' 
        dgvAkun.ColumnHeadersHeight = 29
        dgvAkun.Columns.AddRange(New DataGridViewColumn() {colAUsername, colANama, colARole, colAKeterangan})
        dgvAkun.Dock = DockStyle.Fill
        dgvAkun.Location = New Point(20, 294)
        dgvAkun.Name = "dgvAkun"
        dgvAkun.RowHeadersWidth = 51
        dgvAkun.Size = New Size(862, 288)
        dgvAkun.TabIndex = 2
        ' 
        ' colAUsername
        ' 
        colAUsername.FillWeight = 22.0F
        colAUsername.HeaderText = "Username / NIM / NIP"
        colAUsername.MinimumWidth = 115
        colAUsername.Name = "colAUsername"
        colAUsername.ReadOnly = True
        colAUsername.Width = 180
        ' 
        ' colANama
        ' 
        colANama.FillWeight = 32.0F
        colANama.HeaderText = "Nama Lengkap"
        colANama.MinimumWidth = 140
        colANama.Name = "colANama"
        colANama.ReadOnly = True
        colANama.Width = 260
        ' 
        ' colARole
        ' 
        colARole.FillWeight = 14.0F
        colARole.HeaderText = "Role"
        colARole.MinimumWidth = 84
        colARole.Name = "colARole"
        colARole.ReadOnly = True
        colARole.Width = 110
        ' 
        ' colAKeterangan
        ' 
        colAKeterangan.FillWeight = 32.0F
        colAKeterangan.HeaderText = "Kelas / Tautan Dosen"
        colAKeterangan.MinimumWidth = 140
        colAKeterangan.Name = "colAKeterangan"
        colAKeterangan.ReadOnly = True
        colAKeterangan.Width = 260
        ' 
        ' pnlAkunSearch
        ' 
        pnlAkunSearch.Controls.Add(txtCariAkun)
        pnlAkunSearch.Controls.Add(pnlAkunSearchGap)
        pnlAkunSearch.Controls.Add(cmbFilterRoleAkun)
        pnlAkunSearch.Controls.Add(lblCariAkunCount)
        pnlAkunSearch.Dock = DockStyle.Top
        pnlAkunSearch.Location = New Point(20, 250)
        pnlAkunSearch.Name = "pnlAkunSearch"
        pnlAkunSearch.Padding = New Padding(0, 6, 0, 8)
        pnlAkunSearch.Size = New Size(862, 44)
        pnlAkunSearch.TabIndex = 1
        ' 
        ' txtCariAkun
        ' 
        txtCariAkun.Dock = DockStyle.Fill
        txtCariAkun.Font = New Font("Segoe UI", 9.5F)
        txtCariAkun.Location = New Point(156, 6)
        txtCariAkun.Name = "txtCariAkun"
        txtCariAkun.PlaceholderText = "Cari username, nama lengkap, kelas, atau dosen..."
        txtCariAkun.Size = New Size(594, 29)
        txtCariAkun.TabIndex = 1
        ' 
        ' pnlAkunSearchGap
        ' 
        pnlAkunSearchGap.Dock = DockStyle.Left
        pnlAkunSearchGap.Location = New Point(148, 6)
        pnlAkunSearchGap.Name = "pnlAkunSearchGap"
        pnlAkunSearchGap.Size = New Size(8, 30)
        pnlAkunSearchGap.TabIndex = 3
        ' 
        ' cmbFilterRoleAkun
        ' 
        cmbFilterRoleAkun.Cursor = Cursors.Hand
        cmbFilterRoleAkun.Dock = DockStyle.Left
        cmbFilterRoleAkun.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterRoleAkun.Font = New Font("Segoe UI", 9.5F)
        cmbFilterRoleAkun.FormattingEnabled = True
        cmbFilterRoleAkun.Location = New Point(0, 6)
        cmbFilterRoleAkun.Name = "cmbFilterRoleAkun"
        cmbFilterRoleAkun.Size = New Size(148, 29)
        cmbFilterRoleAkun.TabIndex = 0
        ' 
        ' lblCariAkunCount
        ' 
        lblCariAkunCount.Dock = DockStyle.Right
        lblCariAkunCount.Font = New Font("Segoe UI", 8.5F)
        lblCariAkunCount.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblCariAkunCount.Location = New Point(750, 6)
        lblCariAkunCount.Name = "lblCariAkunCount"
        lblCariAkunCount.Size = New Size(112, 30)
        lblCariAkunCount.TabIndex = 2
        lblCariAkunCount.Text = "0 akun"
        lblCariAkunCount.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' pnlAkunForm
        ' 
        pnlAkunForm.Controls.Add(flpAkunAksi)
        pnlAkunForm.Controls.Add(lblAkunPesan)
        pnlAkunForm.Controls.Add(tblAkunInput)
        pnlAkunForm.Dock = DockStyle.Top
        pnlAkunForm.Location = New Point(20, 20)
        pnlAkunForm.Name = "pnlAkunForm"
        pnlAkunForm.Size = New Size(862, 230)
        pnlAkunForm.TabIndex = 0
        ' 
        ' flpAkunAksi
        ' 
        flpAkunAksi.AutoSize = True
        flpAkunAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpAkunAksi.Controls.Add(btnAkunTambah)
        flpAkunAksi.Controls.Add(btnAkunSimpan)
        flpAkunAksi.Controls.Add(btnAkunHapus)
        flpAkunAksi.Controls.Add(btnAkunKosongkan)
        flpAkunAksi.Location = New Point(0, 174)
        flpAkunAksi.Margin = New Padding(0)
        flpAkunAksi.Name = "flpAkunAksi"
        flpAkunAksi.Size = New Size(862, 50)
        flpAkunAksi.TabIndex = 2
        ' 
        ' btnAkunKosongkan
        ' 
        btnAkunKosongkan.BackColor = Color.White
        btnAkunKosongkan.Cursor = Cursors.Hand
        btnAkunKosongkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(206), CByte(212), CByte(218))
        btnAkunKosongkan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(239), CByte(232))
        btnAkunKosongkan.FlatStyle = FlatStyle.Flat
        btnAkunKosongkan.Font = New Font("Segoe UI", 9.5F)
        btnAkunKosongkan.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        btnAkunKosongkan.Location = New Point(320, 0)
        btnAkunKosongkan.Margin = New Padding(0, 0, 8, 8)
        btnAkunKosongkan.Name = "btnAkunKosongkan"
        btnAkunKosongkan.Size = New Size(106, 42)
        btnAkunKosongkan.TabIndex = 3
        btnAkunKosongkan.Text = "Kosongkan"
        btnAkunKosongkan.UseVisualStyleBackColor = False
        ' 
        ' btnAkunHapus
        ' 
        btnAkunHapus.BackColor = Color.White
        btnAkunHapus.Cursor = Cursors.Hand
        btnAkunHapus.Enabled = False
        btnAkunHapus.FlatAppearance.BorderColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnAkunHapus.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(235), CByte(236))
        btnAkunHapus.FlatStyle = FlatStyle.Flat
        btnAkunHapus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnAkunHapus.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        btnAkunHapus.Location = New Point(232, 0)
        btnAkunHapus.Margin = New Padding(0, 0, 8, 8)
        btnAkunHapus.Name = "btnAkunHapus"
        btnAkunHapus.Size = New Size(84, 42)
        btnAkunHapus.TabIndex = 2
        btnAkunHapus.Text = "Hapus"
        btnAkunHapus.UseVisualStyleBackColor = False
        ' 
        ' btnAkunSimpan
        ' 
        btnAkunSimpan.BackColor = Color.White
        btnAkunSimpan.Cursor = Cursors.Hand
        btnAkunSimpan.Enabled = False
        btnAkunSimpan.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnAkunSimpan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnAkunSimpan.FlatStyle = FlatStyle.Flat
        btnAkunSimpan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnAkunSimpan.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnAkunSimpan.Location = New Point(134, 0)
        btnAkunSimpan.Margin = New Padding(0, 0, 8, 8)
        btnAkunSimpan.Name = "btnAkunSimpan"
        btnAkunSimpan.Size = New Size(90, 42)
        btnAkunSimpan.TabIndex = 1
        btnAkunSimpan.Text = "Simpan"
        btnAkunSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnAkunTambah
        ' 
        btnAkunTambah.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnAkunTambah.Cursor = Cursors.Hand
        btnAkunTambah.FlatAppearance.BorderSize = 0
        btnAkunTambah.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnAkunTambah.FlatStyle = FlatStyle.Flat
        btnAkunTambah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnAkunTambah.ForeColor = Color.White
        btnAkunTambah.Location = New Point(0, 0)
        btnAkunTambah.Margin = New Padding(0, 0, 8, 8)
        btnAkunTambah.Name = "btnAkunTambah"
        btnAkunTambah.Size = New Size(126, 42)
        btnAkunTambah.TabIndex = 0
        btnAkunTambah.Text = "Tambah akun"
        btnAkunTambah.UseVisualStyleBackColor = False
        ' 
        ' lblAkunPesan
        ' 
        lblAkunPesan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblAkunPesan.Font = New Font("Segoe UI", 9.0F)
        lblAkunPesan.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblAkunPesan.Location = New Point(0, 140)
        lblAkunPesan.Name = "lblAkunPesan"
        lblAkunPesan.Size = New Size(862, 30)
        lblAkunPesan.TabIndex = 1
        ' 
        ' tblAkunInput
        ' 
        tblAkunInput.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tblAkunInput.ColumnCount = 3
        tblAkunInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0F))
        tblAkunInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        tblAkunInput.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
        tblAkunInput.Controls.Add(lblAkunUsername, 0, 0)
        tblAkunInput.Controls.Add(txtAkunUsername, 0, 1)
        tblAkunInput.Controls.Add(lblAkunNama, 1, 0)
        tblAkunInput.Controls.Add(txtAkunNama, 1, 1)
        tblAkunInput.Controls.Add(pnlAkunPwdHeader, 2, 0)
        tblAkunInput.Controls.Add(txtAkunPassword, 2, 1)
        tblAkunInput.Controls.Add(lblAkunRole, 0, 2)
        tblAkunInput.Controls.Add(cmbAkunRole, 0, 3)
        tblAkunInput.Controls.Add(lblAkunKelas, 1, 2)
        tblAkunInput.Controls.Add(cmbAkunKelas, 1, 3)
        tblAkunInput.Controls.Add(lblAkunDosen, 2, 2)
        tblAkunInput.Controls.Add(cmbAkunDosen, 2, 3)
        tblAkunInput.Location = New Point(0, 0)
        tblAkunInput.Name = "tblAkunInput"
        tblAkunInput.RowCount = 4
        tblAkunInput.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        tblAkunInput.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        tblAkunInput.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        tblAkunInput.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        tblAkunInput.Size = New Size(862, 136)
        tblAkunInput.TabIndex = 0
        ' 
        ' lblAkunUsername
        ' 
        lblAkunUsername.AutoSize = True
        lblAkunUsername.Font = New Font("Segoe UI", 9.0F)
        lblAkunUsername.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunUsername.Location = New Point(0, 2)
        lblAkunUsername.Margin = New Padding(0, 2, 12, 0)
        lblAkunUsername.Name = "lblAkunUsername"
        lblAkunUsername.Size = New Size(168, 20)
        lblAkunUsername.TabIndex = 0
        lblAkunUsername.Text = "Username (NIM / NIP / ID)"
        ' 
        ' txtAkunUsername
        ' 
        txtAkunUsername.Dock = DockStyle.Fill
        txtAkunUsername.Font = New Font("Segoe UI", 10.0F)
        txtAkunUsername.Location = New Point(0, 28)
        txtAkunUsername.Margin = New Padding(0, 2, 14, 6)
        txtAkunUsername.MaxLength = 50
        txtAkunUsername.Name = "txtAkunUsername"
        txtAkunUsername.PlaceholderText = "Mis. 2307411099 / NIP"
        txtAkunUsername.Size = New Size(261, 30)
        txtAkunUsername.TabIndex = 1
        ' 
        ' lblAkunNama
        ' 
        lblAkunNama.AutoSize = True
        lblAkunNama.Font = New Font("Segoe UI", 9.0F)
        lblAkunNama.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunNama.Location = New Point(275, 2)
        lblAkunNama.Margin = New Padding(0, 2, 12, 0)
        lblAkunNama.Name = "lblAkunNama"
        lblAkunNama.Size = New Size(106, 20)
        lblAkunNama.TabIndex = 2
        lblAkunNama.Text = "Nama lengkap"
        ' 
        ' txtAkunNama
        ' 
        txtAkunNama.Dock = DockStyle.Fill
        txtAkunNama.Font = New Font("Segoe UI", 10.0F)
        txtAkunNama.Location = New Point(275, 28)
        txtAkunNama.Margin = New Padding(0, 2, 14, 6)
        txtAkunNama.MaxLength = 100
        txtAkunNama.Name = "txtAkunNama"
        txtAkunNama.PlaceholderText = "Nama pengguna..."
        txtAkunNama.Size = New Size(279, 30)
        txtAkunNama.TabIndex = 3
        ' 
        ' pnlAkunPwdHeader
        ' 
        pnlAkunPwdHeader.Controls.Add(lblAkunPassword)
        pnlAkunPwdHeader.Controls.Add(chkAkunShowPwd)
        pnlAkunPwdHeader.Dock = DockStyle.Fill
        pnlAkunPwdHeader.Location = New Point(568, 0)
        pnlAkunPwdHeader.Margin = New Padding(0)
        pnlAkunPwdHeader.Name = "pnlAkunPwdHeader"
        pnlAkunPwdHeader.Size = New Size(294, 26)
        pnlAkunPwdHeader.TabIndex = 4
        ' 
        ' chkAkunShowPwd
        ' 
        chkAkunShowPwd.AutoSize = True
        chkAkunShowPwd.Cursor = Cursors.Hand
        chkAkunShowPwd.Dock = DockStyle.Right
        chkAkunShowPwd.Font = New Font("Segoe UI", 8.5F)
        chkAkunShowPwd.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        chkAkunShowPwd.Location = New Point(236, 0)
        chkAkunShowPwd.Name = "chkAkunShowPwd"
        chkAkunShowPwd.Size = New Size(58, 26)
        chkAkunShowPwd.TabIndex = 1
        chkAkunShowPwd.Text = "Lihat"
        chkAkunShowPwd.UseVisualStyleBackColor = True
        ' 
        ' lblAkunPassword
        ' 
        lblAkunPassword.AutoEllipsis = True
        lblAkunPassword.Dock = DockStyle.Fill
        lblAkunPassword.Font = New Font("Segoe UI", 9.0F)
        lblAkunPassword.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunPassword.Location = New Point(0, 0)
        lblAkunPassword.Name = "lblAkunPassword"
        lblAkunPassword.Size = New Size(236, 26)
        lblAkunPassword.TabIndex = 0
        lblAkunPassword.Text = "Password"
        lblAkunPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtAkunPassword
        ' 
        txtAkunPassword.Dock = DockStyle.Fill
        txtAkunPassword.Font = New Font("Segoe UI", 10.0F)
        txtAkunPassword.Location = New Point(568, 28)
        txtAkunPassword.Margin = New Padding(0, 2, 0, 6)
        txtAkunPassword.MaxLength = 255
        txtAkunPassword.Name = "txtAkunPassword"
        txtAkunPassword.PlaceholderText = "Masukkan password..."
        txtAkunPassword.Size = New Size(294, 30)
        txtAkunPassword.TabIndex = 5
        txtAkunPassword.UseSystemPasswordChar = True
        ' 
        ' lblAkunRole
        ' 
        lblAkunRole.AutoSize = True
        lblAkunRole.Font = New Font("Segoe UI", 9.0F)
        lblAkunRole.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunRole.Location = New Point(0, 70)
        lblAkunRole.Margin = New Padding(0, 2, 12, 0)
        lblAkunRole.Name = "lblAkunRole"
        lblAkunRole.Size = New Size(39, 20)
        lblAkunRole.TabIndex = 6
        lblAkunRole.Text = "Role"
        ' 
        ' cmbAkunRole
        ' 
        cmbAkunRole.Cursor = Cursors.Hand
        cmbAkunRole.Dock = DockStyle.Fill
        cmbAkunRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAkunRole.Font = New Font("Segoe UI", 10.0F)
        cmbAkunRole.FormattingEnabled = True
        cmbAkunRole.Location = New Point(0, 96)
        cmbAkunRole.Margin = New Padding(0, 2, 14, 6)
        cmbAkunRole.Name = "cmbAkunRole"
        cmbAkunRole.Size = New Size(261, 31)
        cmbAkunRole.TabIndex = 7
        ' 
        ' lblAkunKelas
        ' 
        lblAkunKelas.AutoSize = True
        lblAkunKelas.Font = New Font("Segoe UI", 9.0F)
        lblAkunKelas.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunKelas.Location = New Point(275, 70)
        lblAkunKelas.Margin = New Padding(0, 2, 12, 0)
        lblAkunKelas.Name = "lblAkunKelas"
        lblAkunKelas.Size = New Size(156, 20)
        lblAkunKelas.TabIndex = 8
        lblAkunKelas.Text = "Kelas (khusus Mahasiswa)"
        ' 
        ' cmbAkunKelas
        ' 
        cmbAkunKelas.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbAkunKelas.AutoCompleteSource = AutoCompleteSource.ListItems
        cmbAkunKelas.Dock = DockStyle.Fill
        cmbAkunKelas.Font = New Font("Segoe UI", 10.0F)
        cmbAkunKelas.FormattingEnabled = True
        cmbAkunKelas.Location = New Point(275, 96)
        cmbAkunKelas.Margin = New Padding(0, 2, 14, 6)
        cmbAkunKelas.MaxLength = 30
        cmbAkunKelas.Name = "cmbAkunKelas"
        cmbAkunKelas.Size = New Size(279, 31)
        cmbAkunKelas.TabIndex = 9
        ' 
        ' lblAkunDosen
        ' 
        lblAkunDosen.AutoSize = True
        lblAkunDosen.Font = New Font("Segoe UI", 9.0F)
        lblAkunDosen.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblAkunDosen.Location = New Point(568, 70)
        lblAkunDosen.Margin = New Padding(0, 2, 0, 0)
        lblAkunDosen.Name = "lblAkunDosen"
        lblAkunDosen.Size = New Size(176, 20)
        lblAkunDosen.TabIndex = 10
        lblAkunDosen.Text = "Tautan Dosen (khusus Dosen)"
        ' 
        ' cmbAkunDosen
        ' 
        cmbAkunDosen.Cursor = Cursors.Hand
        cmbAkunDosen.Dock = DockStyle.Fill
        cmbAkunDosen.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAkunDosen.Font = New Font("Segoe UI", 10.0F)
        cmbAkunDosen.FormattingEnabled = True
        cmbAkunDosen.Location = New Point(568, 96)
        cmbAkunDosen.Margin = New Padding(0, 2, 0, 6)
        cmbAkunDosen.Name = "cmbAkunDosen"
        cmbAkunDosen.Size = New Size(294, 31)
        cmbAkunDosen.TabIndex = 11
        ' 
        ' pnlAkunHeader
        ' 
        pnlAkunHeader.Controls.Add(btnAkunRefresh)
        pnlAkunHeader.Controls.Add(lblAkunSummary)
        pnlAkunHeader.Controls.Add(lblAkunTitle)
        pnlAkunHeader.Dock = DockStyle.Top
        pnlAkunHeader.Location = New Point(32, 24)
        pnlAkunHeader.Name = "pnlAkunHeader"
        pnlAkunHeader.Size = New Size(902, 90)
        pnlAkunHeader.TabIndex = 0
        ' 
        ' btnAkunRefresh
        ' 
        btnAkunRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnAkunRefresh.BackColor = Color.White
        btnAkunRefresh.Cursor = Cursors.Hand
        btnAkunRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnAkunRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        btnAkunRefresh.FlatStyle = FlatStyle.Flat
        btnAkunRefresh.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnAkunRefresh.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnAkunRefresh.Location = New Point(752, 8)
        btnAkunRefresh.Name = "btnAkunRefresh"
        btnAkunRefresh.Size = New Size(150, 44)
        btnAkunRefresh.TabIndex = 2
        btnAkunRefresh.Text = "Muat ulang"
        btnAkunRefresh.UseVisualStyleBackColor = False
        ' 
        ' lblAkunSummary
        ' 
        lblAkunSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblAkunSummary.AutoEllipsis = True
        lblAkunSummary.Font = New Font("Segoe UI", 10.5F)
        lblAkunSummary.ForeColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        lblAkunSummary.Location = New Point(2, 52)
        lblAkunSummary.Name = "lblAkunSummary"
        lblAkunSummary.Size = New Size(734, 28)
        lblAkunSummary.TabIndex = 1
        lblAkunSummary.Text = "Memuat data akun..."
        ' 
        ' lblAkunTitle
        ' 
        lblAkunTitle.AutoSize = True
        lblAkunTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblAkunTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblAkunTitle.Location = New Point(0, 4)
        lblAkunTitle.Name = "lblAkunTitle"
        lblAkunTitle.Size = New Size(292, 41)
        lblAkunTitle.TabIndex = 0
        lblAkunTitle.Text = "Kelola Akun Pengguna"
        ' 
        ' AdminDashboard
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1240, 740)
        Controls.Add(pnlProgres)
        Controls.Add(pnlRekapSkor)
        Controls.Add(pnlKelola)
        Controls.Add(pnlAkun)
        Controls.Add(pnlPertanyaan)
        Controls.Add(sidebar)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(960, 600)
        Name = "AdminDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM - Dashboard Admin"
        sidebar.ResumeLayout(False)
        sidebar.PerformLayout()
        pnlProgres.ResumeLayout(False)
        CType(dgvProgres, ComponentModel.ISupportInitialize).EndInit()
        pnlProgresState.ResumeLayout(False)
        pnlProgresFilter.ResumeLayout(False)
        tblProgresFilter.ResumeLayout(False)
        tblProgresFilter.PerformLayout()
        pnlProgresHeader.ResumeLayout(False)
        pnlProgresHeader.PerformLayout()
        pnlKelola.ResumeLayout(False)
        tblKelola.ResumeLayout(False)
        pnlDosen.ResumeLayout(False)
        CType(dgvDosen, ComponentModel.ISupportInitialize).EndInit()
        pnlDosenSearch.ResumeLayout(False)
        pnlDosenSearch.PerformLayout()
        flpDosenAksi.ResumeLayout(False)
        pnlDosenForm.ResumeLayout(False)
        pnlDosenForm.PerformLayout()
        pnlMk.ResumeLayout(False)
        CType(dgvMk, ComponentModel.ISupportInitialize).EndInit()
        pnlMkSearch.ResumeLayout(False)
        pnlMkSearch.PerformLayout()
        flpMkAksi.ResumeLayout(False)
        pnlMkForm.ResumeLayout(False)
        pnlMkForm.PerformLayout()
        pnlMkHeaderBar.ResumeLayout(False)
        pnlPertanyaan.ResumeLayout(False)
        pnlPertanyaanCard.ResumeLayout(False)
        CType(dgvPertanyaan, ComponentModel.ISupportInitialize).EndInit()
        pnlPertanyaanForm.ResumeLayout(False)
        pnlPertanyaanForm.PerformLayout()
        pnlRekapSkor.ResumeLayout(False)
        CType(dgvRekapSkor, ComponentModel.ISupportInitialize).EndInit()
        pnlRekapState.ResumeLayout(False)
        pnlRekapFilter.ResumeLayout(False)
        tblRekapFilter.ResumeLayout(False)
        tblRekapFilter.PerformLayout()
        pnlRekapHeader.ResumeLayout(False)
        pnlRekapHeader.PerformLayout()
        pnlAkun.ResumeLayout(False)
        pnlAkunCard.ResumeLayout(False)
        CType(dgvAkun, ComponentModel.ISupportInitialize).EndInit()
        pnlAkunSearch.ResumeLayout(False)
        pnlAkunSearch.PerformLayout()
        flpAkunAksi.ResumeLayout(False)
        pnlAkunForm.ResumeLayout(False)
        pnlAkunForm.PerformLayout()
        tblAkunInput.ResumeLayout(False)
        tblAkunInput.PerformLayout()
        pnlAkunPwdHeader.ResumeLayout(False)
        pnlAkunPwdHeader.PerformLayout()
        pnlAkunHeader.ResumeLayout(False)
        pnlAkunHeader.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents sidebar As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSubtitle As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents btnProgres As Button
    Friend WithEvents btnRekapSkor As Button
    Friend WithEvents btnKelola As Button
    Friend WithEvents btnAkun As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlProgres As Panel
    Friend WithEvents pnlProgresHeader As Panel
    Friend WithEvents lblProgresTitle As Label
    Friend WithEvents lblProgresSummary As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblLastUpdated As Label
    Friend WithEvents lblProgresHint As Label
    Friend WithEvents pnlProgresFilter As Panel
    Friend WithEvents tblProgresFilter As TableLayoutPanel
    Friend WithEvents lblFilterPeriode As Label
    Friend WithEvents cmbFilterPeriode As ComboBox
    Friend WithEvents lblFilterProdi As Label
    Friend WithEvents cmbFilterProdi As ComboBox
    Friend WithEvents lblFilterDosen As Label
    Friend WithEvents txtSearchDosen As TextBox
    Friend WithEvents lblFilterMatkul As Label
    Friend WithEvents txtSearchMatkul As TextBox
    Friend WithEvents pnlProgresSpacer As Panel
    Friend WithEvents dgvProgres As DataGridView
    Friend WithEvents colPMataKuliah As DataGridViewTextBoxColumn
    Friend WithEvents colPKelas As DataGridViewTextBoxColumn
    Friend WithEvents colPDosen As DataGridViewTextBoxColumn
    Friend WithEvents colPProgres As DataGridViewTextBoxColumn
    Friend WithEvents pnlProgresState As Panel
    Friend WithEvents lblProgresState As Label
    Friend WithEvents btnProgresRetry As Button
    Friend WithEvents pnlKelola As Panel
    Friend WithEvents lblKelolaTitle As Label
    Friend WithEvents lblKelolaError As Label
    Friend WithEvents tblKelola As TableLayoutPanel
    Friend WithEvents pnlDosen As Panel
    Friend WithEvents lblDosenTitle As Label
    Friend WithEvents pnlDosenForm As Panel
    Friend WithEvents lblDosenNama As Label
    Friend WithEvents txtDosenNama As TextBox
    Friend WithEvents lblDosenNidn As Label
    Friend WithEvents txtDosenNidn As TextBox
    Friend WithEvents lblDosenError As Label
    Friend WithEvents flpDosenAksi As FlowLayoutPanel
    Friend WithEvents btnDosenTambah As Button
    Friend WithEvents btnDosenSimpan As Button
    Friend WithEvents btnDosenHapus As Button
    Friend WithEvents btnDosenKosongkan As Button
    Friend WithEvents dgvDosen As DataGridView
    Friend WithEvents pnlDosenSearch As Panel
    Friend WithEvents txtCariDosenKelola As TextBox
    Friend WithEvents lblCariDosenCount As Label
    Friend WithEvents colDNama As DataGridViewTextBoxColumn
    Friend WithEvents colDNidn As DataGridViewTextBoxColumn
    Friend WithEvents pnlMk As Panel
    Friend WithEvents pnlMkHeaderBar As Panel
    Friend WithEvents cmbKelolaPeriode As ComboBox
    Friend WithEvents lblMkTitle As Label
    Friend WithEvents pnlMkForm As Panel
    Friend WithEvents lblMkNama As Label
    Friend WithEvents txtMkNama As TextBox
    Friend WithEvents lblMkKelas As Label
    Friend WithEvents cmbMkKelas As ComboBox
    Friend WithEvents lblMkRuang As Label
    Friend WithEvents txtMkRuang As TextBox
    Friend WithEvents lblMkDosen As Label
    Friend WithEvents cmbMkDosen As ComboBox
    Friend WithEvents lblMkError As Label
    Friend WithEvents flpMkAksi As FlowLayoutPanel
    Friend WithEvents btnMkTambah As Button
    Friend WithEvents btnMkSimpan As Button
    Friend WithEvents btnMkHapus As Button
    Friend WithEvents btnMkKosongkan As Button
    Friend WithEvents dgvMk As DataGridView
    Friend WithEvents pnlMkSearch As Panel
    Friend WithEvents cmbCariMkProdi As ComboBox
    Friend WithEvents pnlMkSearchGap As Panel
    Friend WithEvents txtCariMkKelola As TextBox
    Friend WithEvents lblCariMkCount As Label
    Friend WithEvents colMNama As DataGridViewTextBoxColumn
    Friend WithEvents colMDosen As DataGridViewTextBoxColumn
    Friend WithEvents colMRuang As DataGridViewTextBoxColumn
    Friend WithEvents btnPertanyaan As Button
    Friend WithEvents pnlPertanyaan As Panel
    Friend WithEvents lblPertanyaanTitle As Label
    Friend WithEvents lblPertanyaanSummary As Label
    Friend WithEvents lblPertanyaanHint As Label
    Friend WithEvents pnlPertanyaanCard As Panel
    Friend WithEvents pnlPertanyaanForm As Panel
    Friend WithEvents lblPKompetensi As Label
    Friend WithEvents cmbPKompetensi As ComboBox
    Friend WithEvents chkPAktif As CheckBox
    Friend WithEvents lblPTeks As Label
    Friend WithEvents txtPTeks As TextBox
    Friend WithEvents lblPPesan As Label
    Friend WithEvents btnPTambah As Button
    Friend WithEvents btnPSimpan As Button
    Friend WithEvents btnPHapus As Button
    Friend WithEvents btnPKosongkan As Button
    Friend WithEvents dgvPertanyaan As DataGridView
    Friend WithEvents colQNomor As DataGridViewTextBoxColumn
    Friend WithEvents colQKompetensi As DataGridViewTextBoxColumn
    Friend WithEvents colQTeks As DataGridViewTextBoxColumn
    Friend WithEvents colQStatus As DataGridViewTextBoxColumn
    Friend WithEvents colQJawaban As DataGridViewTextBoxColumn
    Friend WithEvents pnlRekapSkor As Panel
    Friend WithEvents pnlRekapHeader As Panel
    Friend WithEvents lblRekapTitle As Label
    Friend WithEvents lblRekapSummary As Label
    Friend WithEvents btnRekapRefresh As Button
    Friend WithEvents lblRekapLastUpdated As Label
    Friend WithEvents lblRekapHint As Label
    Friend WithEvents pnlRekapFilter As Panel
    Friend WithEvents tblRekapFilter As TableLayoutPanel
    Friend WithEvents lblRekapPeriode As Label
    Friend WithEvents cmbRekapPeriode As ComboBox
    Friend WithEvents lblRekapProdi As Label
    Friend WithEvents cmbRekapProdi As ComboBox
    Friend WithEvents lblRekapPredikat As Label
    Friend WithEvents cmbRekapPredikat As ComboBox
    Friend WithEvents lblRekapCari As Label
    Friend WithEvents txtCariRekapDosen As TextBox
    Friend WithEvents pnlRekapSpacer As Panel
    Friend WithEvents pnlRekapState As Panel
    Friend WithEvents lblRekapState As Label
    Friend WithEvents btnRekapRetry As Button
    Friend WithEvents dgvRekapSkor As DataGridView
    Friend WithEvents colRNo As DataGridViewTextBoxColumn
    Friend WithEvents colRNama As DataGridViewTextBoxColumn
    Friend WithEvents colRNip As DataGridViewTextBoxColumn
    Friend WithEvents colRProdi As DataGridViewTextBoxColumn
    Friend WithEvents colRKelas As DataGridViewTextBoxColumn
    Friend WithEvents colRResponden As DataGridViewTextBoxColumn
    Friend WithEvents colRPed As DataGridViewTextBoxColumn
    Friend WithEvents colRProf As DataGridViewTextBoxColumn
    Friend WithEvents colRKep As DataGridViewTextBoxColumn
    Friend WithEvents colRSos As DataGridViewTextBoxColumn
    Friend WithEvents colRFuzzyZ As DataGridViewTextBoxColumn
    Friend WithEvents colRPredikat As DataGridViewTextBoxColumn
    Friend WithEvents colRAksi As DataGridViewTextBoxColumn
    Friend WithEvents pnlAkun As Panel
    Friend WithEvents pnlAkunHeader As Panel
    Friend WithEvents lblAkunTitle As Label
    Friend WithEvents lblAkunSummary As Label
    Friend WithEvents btnAkunRefresh As Button
    Friend WithEvents pnlAkunCard As Panel
    Friend WithEvents pnlAkunForm As Panel
    Friend WithEvents tblAkunInput As TableLayoutPanel
    Friend WithEvents lblAkunUsername As Label
    Friend WithEvents txtAkunUsername As TextBox
    Friend WithEvents lblAkunNama As Label
    Friend WithEvents txtAkunNama As TextBox
    Friend WithEvents pnlAkunPwdHeader As Panel
    Friend WithEvents lblAkunPassword As Label
    Friend WithEvents chkAkunShowPwd As CheckBox
    Friend WithEvents txtAkunPassword As TextBox
    Friend WithEvents lblAkunRole As Label
    Friend WithEvents cmbAkunRole As ComboBox
    Friend WithEvents lblAkunKelas As Label
    Friend WithEvents cmbAkunKelas As ComboBox
    Friend WithEvents lblAkunDosen As Label
    Friend WithEvents cmbAkunDosen As ComboBox
    Friend WithEvents lblAkunPesan As Label
    Friend WithEvents flpAkunAksi As FlowLayoutPanel
    Friend WithEvents btnAkunTambah As Button
    Friend WithEvents btnAkunSimpan As Button
    Friend WithEvents btnAkunHapus As Button
    Friend WithEvents btnAkunKosongkan As Button
    Friend WithEvents pnlAkunSearch As Panel
    Friend WithEvents cmbFilterRoleAkun As ComboBox
    Friend WithEvents pnlAkunSearchGap As Panel
    Friend WithEvents txtCariAkun As TextBox
    Friend WithEvents lblCariAkunCount As Label
    Friend WithEvents dgvAkun As DataGridView
    Friend WithEvents colAUsername As DataGridViewTextBoxColumn
    Friend WithEvents colANama As DataGridViewTextBoxColumn
    Friend WithEvents colARole As DataGridViewTextBoxColumn
    Friend WithEvents colAKeterangan As DataGridViewTextBoxColumn

End Class

