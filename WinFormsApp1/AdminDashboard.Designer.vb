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
        btnKelola = New Button()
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
        pnlDosenForm = New Panel()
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
        pnlMkForm = New Panel()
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
        pnlDosenForm.SuspendLayout()
        pnlMk.SuspendLayout()
        CType(dgvMk, ComponentModel.ISupportInitialize).BeginInit()
        pnlMkForm.SuspendLayout()
        pnlMkHeaderBar.SuspendLayout()
        pnlPertanyaan.SuspendLayout()
        pnlPertanyaanCard.SuspendLayout()
        CType(dgvPertanyaan, ComponentModel.ISupportInitialize).BeginInit()
        pnlPertanyaanForm.SuspendLayout()
        SuspendLayout()
        ' 
        ' sidebar
        ' 
        sidebar.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        sidebar.Controls.Add(lblRole)
        sidebar.Controls.Add(btnPertanyaan)
        sidebar.Controls.Add(btnKelola)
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
        btnPertanyaan.Location = New Point(0, 315)
        btnPertanyaan.Margin = New Padding(3, 4, 3, 4)
        btnPertanyaan.Name = "btnPertanyaan"
        btnPertanyaan.Padding = New Padding(28, 0, 12, 0)
        btnPertanyaan.Size = New Size(274, 54)
        btnPertanyaan.TabIndex = 6
        btnPertanyaan.Text = "Butir Pertanyaan"
        btnPertanyaan.TextAlign = ContentAlignment.MiddleLeft
        btnPertanyaan.UseVisualStyleBackColor = False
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
        btnKelola.Location = New Point(0, 251)
        btnKelola.Margin = New Padding(3, 4, 3, 4)
        btnKelola.Name = "btnKelola"
        btnKelola.Padding = New Padding(28, 0, 12, 0)
        btnKelola.Size = New Size(274, 54)
        btnKelola.TabIndex = 4
        btnKelola.Text = "Dosen && Mata Kuliah"
        btnKelola.TextAlign = ContentAlignment.MiddleLeft
        btnKelola.UseVisualStyleBackColor = False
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
        btnLogout.TabIndex = 5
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
        btnProgres.Location = New Point(0, 187)
        btnProgres.Margin = New Padding(3, 4, 3, 4)
        btnProgres.Name = "btnProgres"
        btnProgres.Padding = New Padding(28, 0, 12, 0)
        btnProgres.Size = New Size(274, 54)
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
        pnlProgresHeader.Size = New Size(902, 110)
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
        lblProgresSummary.AutoSize = True
        lblProgresSummary.Font = New Font("Segoe UI", 11.0F)
        lblProgresSummary.ForeColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        lblProgresSummary.Location = New Point(2, 56)
        lblProgresSummary.Name = "lblProgresSummary"
        lblProgresSummary.Size = New Size(136, 25)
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
        pnlDosenForm.Controls.Add(btnDosenHapus)
        pnlDosenForm.Controls.Add(btnDosenSimpan)
        pnlDosenForm.Controls.Add(btnDosenTambah)
        pnlDosenForm.Controls.Add(lblDosenError)
        pnlDosenForm.Controls.Add(txtDosenNidn)
        pnlDosenForm.Controls.Add(lblDosenNidn)
        pnlDosenForm.Controls.Add(txtDosenNama)
        pnlDosenForm.Controls.Add(lblDosenNama)
        pnlDosenForm.Dock = DockStyle.Top
        pnlDosenForm.Location = New Point(20, 64)
        pnlDosenForm.Name = "pnlDosenForm"
        pnlDosenForm.Size = New Size(353, 210)
        pnlDosenForm.TabIndex = 1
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
        btnDosenHapus.Location = New Point(232, 152)
        btnDosenHapus.Name = "btnDosenHapus"
        btnDosenHapus.Size = New Size(84, 42)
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
        btnDosenSimpan.Location = New Point(128, 152)
        btnDosenSimpan.Name = "btnDosenSimpan"
        btnDosenSimpan.Size = New Size(96, 42)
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
        btnDosenTambah.Location = New Point(0, 152)
        btnDosenTambah.Name = "btnDosenTambah"
        btnDosenTambah.Size = New Size(120, 42)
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
        lblDosenError.Size = New Size(353, 24)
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
        pnlMkForm.Controls.Add(btnMkHapus)
        pnlMkForm.Controls.Add(btnMkSimpan)
        pnlMkForm.Controls.Add(btnMkTambah)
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
        pnlMkForm.Size = New Size(445, 210)
        pnlMkForm.TabIndex = 1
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
        btnMkHapus.Location = New Point(282, 152)
        btnMkHapus.Name = "btnMkHapus"
        btnMkHapus.Size = New Size(84, 42)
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
        btnMkSimpan.Location = New Point(178, 152)
        btnMkSimpan.Name = "btnMkSimpan"
        btnMkSimpan.Size = New Size(96, 42)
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
        btnMkTambah.Location = New Point(0, 152)
        btnMkTambah.Name = "btnMkTambah"
        btnMkTambah.Size = New Size(170, 42)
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
        lblMkError.Size = New Size(445, 24)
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
        colQNomor.Width = 125
        ' 
        ' colQKompetensi
        ' 
        colQKompetensi.FillWeight = 18.0F
        colQKompetensi.HeaderText = "Kompetensi"
        colQKompetensi.MinimumWidth = 6
        colQKompetensi.Name = "colQKompetensi"
        colQKompetensi.ReadOnly = True
        colQKompetensi.Width = 125
        ' 
        ' colQTeks
        ' 
        colQTeks.FillWeight = 56.0F
        colQTeks.HeaderText = "Pertanyaan"
        colQTeks.MinimumWidth = 6
        colQTeks.Name = "colQTeks"
        colQTeks.ReadOnly = True
        colQTeks.Width = 125
        ' 
        ' colQStatus
        ' 
        colQStatus.FillWeight = 10.0F
        colQStatus.HeaderText = "Status"
        colQStatus.MinimumWidth = 6
        colQStatus.Name = "colQStatus"
        colQStatus.ReadOnly = True
        colQStatus.Width = 125
        ' 
        ' colQJawaban
        ' 
        colQJawaban.FillWeight = 10.0F
        colQJawaban.HeaderText = "Dijawab"
        colQJawaban.MinimumWidth = 6
        colQJawaban.Name = "colQJawaban"
        colQJawaban.ReadOnly = True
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
        ' AdminDashboard
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1240, 740)
        Controls.Add(pnlProgres)
        Controls.Add(pnlKelola)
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
        pnlDosenForm.ResumeLayout(False)
        pnlDosenForm.PerformLayout()
        pnlMk.ResumeLayout(False)
        CType(dgvMk, ComponentModel.ISupportInitialize).EndInit()
        pnlMkForm.ResumeLayout(False)
        pnlMkForm.PerformLayout()
        pnlMkHeaderBar.ResumeLayout(False)
        pnlPertanyaan.ResumeLayout(False)
        pnlPertanyaanCard.ResumeLayout(False)
        CType(dgvPertanyaan, ComponentModel.ISupportInitialize).EndInit()
        pnlPertanyaanForm.ResumeLayout(False)
        pnlPertanyaanForm.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents sidebar As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSubtitle As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents btnProgres As Button
    Friend WithEvents btnKelola As Button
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
    Friend WithEvents btnDosenTambah As Button
    Friend WithEvents btnDosenSimpan As Button
    Friend WithEvents btnDosenHapus As Button
    Friend WithEvents dgvDosen As DataGridView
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
    Friend WithEvents btnMkTambah As Button
    Friend WithEvents btnMkSimpan As Button
    Friend WithEvents btnMkHapus As Button
    Friend WithEvents dgvMk As DataGridView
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

End Class

