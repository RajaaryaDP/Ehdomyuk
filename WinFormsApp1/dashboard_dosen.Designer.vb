<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dashboard_dosen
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

    Friend WithEvents sidebar As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSubtitle As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblDosenName As Label
    Friend WithEvents lblDosenNidn As Label
    Friend WithEvents btnMenuStatistik As Button
    Friend WithEvents btnMenuMataKuliah As Button
    Friend WithEvents btnLogout As Button

    Friend WithEvents pnlMainContent As Panel
    Friend WithEvents pnlTopBar As Panel
    Friend WithEvents lblHeaderTitle As Label
    Friend WithEvents lblHeaderSubtitle As Label
    Friend WithEvents pnlFilterCard As Panel
    Friend WithEvents tblDosenFilter As TableLayoutPanel
    Friend WithEvents lblFilterPeriode As Label
    Friend WithEvents cmbPeriode As ComboBox
    Friend WithEvents lblFilterLabel As Label
    Friend WithEvents cmbMataKuliah As ComboBox
    Friend WithEvents lblFilterKelas As Label
    Friend WithEvents cmbKelas As ComboBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblLastUpdated As Label

    Friend WithEvents pnlStatistikView As Panel
    Friend WithEvents tblMetricCards As TableLayoutPanel
    Friend WithEvents cardTotal As Panel
    Friend WithEvents lblTotalTitle As Label
    Friend WithEvents lblTotalMahasiswa As Label
    Friend WithEvents lblTotalSub As Label
    Friend WithEvents cardSudah As Panel
    Friend WithEvents lblSudahTitle As Label
    Friend WithEvents lblSudahMengisi As Label
    Friend WithEvents lblSudahSub As Label
    Friend WithEvents cardBelum As Panel
    Friend WithEvents lblBelumTitle As Label
    Friend WithEvents lblBelumMengisi As Label
    Friend WithEvents lblBelumSub As Label
    Friend WithEvents cardPersen As Panel
    Friend WithEvents lblPersenTitle As Label
    Friend WithEvents lblPersentase As Label
    Friend WithEvents lblPersenSub As Label

    Friend WithEvents pnlScoreCard As Panel
    Friend WithEvents lblScoreCardTitle As Label
    Friend WithEvents lblRataRataSkor As Label
    Friend WithEvents lblScoreScale As Label
    Friend WithEvents lblPredikatBadge As Label
    Friend WithEvents pnlAspects As TableLayoutPanel
    Friend WithEvents lblPedagogikTitle As Label
    Friend WithEvents pnlPedVal As Panel
    Friend WithEvents lblPedagogikVal As Label
    Friend WithEvents lblPedagogikScale As Label
    Friend WithEvents lblProfesionalTitle As Label
    Friend WithEvents pnlProfVal As Panel
    Friend WithEvents lblProfesionalVal As Label
    Friend WithEvents lblProfesionalScale As Label
    Friend WithEvents lblKepribadianTitle As Label
    Friend WithEvents pnlKepVal As Panel
    Friend WithEvents lblKepribadianVal As Label
    Friend WithEvents lblKepribadianScale As Label
    Friend WithEvents lblSosialTitle As Label
    Friend WithEvents pnlSosVal As Panel
    Friend WithEvents lblSosialVal As Label
    Friend WithEvents lblSosialScale As Label

    Friend WithEvents pnlFuzzyChartCard As Panel
    Friend WithEvents lblFuzzyTitle As Label
    Friend WithEvents lblFuzzySub As Label
    Friend WithEvents fuzzyChart As FuzzyTsukamotoChartControl
    Friend WithEvents lblFuzzyRulesSummary As Label
    Friend WithEvents pnlSpacerScore As Panel
    Friend WithEvents pnlSpacerMetrics As Panel
    Friend WithEvents pnlSpacerChart As Panel

    Friend WithEvents pnlFeedbackSection As Panel
    Friend WithEvents lblFeedbackTitle As Label
    Friend WithEvents lblFeedbackSub As Label
    Friend WithEvents dgvFeedback As DataGridView
    Friend WithEvents colFNo As DataGridViewTextBoxColumn
    Friend WithEvents colFMataKuliah As DataGridViewTextBoxColumn
    Friend WithEvents colFMahasiswa As DataGridViewTextBoxColumn
    Friend WithEvents colFWaktu As DataGridViewTextBoxColumn
    Friend WithEvents colFSkor As DataGridViewTextBoxColumn
    Friend WithEvents colFSaran As DataGridViewTextBoxColumn

    Friend WithEvents pnlMataKuliahView As Panel
    Friend WithEvents pnlMkHeader As Panel
    Friend WithEvents btnMkRincianButir As Button
    Friend WithEvents lblMkViewTitle As Label
    Friend WithEvents lblMkViewSub As Label
    Friend WithEvents dgvMataKuliahDiajar As DataGridView
    Friend WithEvents colMkNo As DataGridViewTextBoxColumn
    Friend WithEvents colMkNama As DataGridViewTextBoxColumn
    Friend WithEvents colMkRuang As DataGridViewTextBoxColumn
    Friend WithEvents colMkMahasiswa As DataGridViewTextBoxColumn
    Friend WithEvents colMkSudah As DataGridViewTextBoxColumn
    Friend WithEvents colMkBelum As DataGridViewTextBoxColumn
    Friend WithEvents colMkPersen As DataGridViewTextBoxColumn
    Friend WithEvents colMkSkor As DataGridViewTextBoxColumn
    Friend WithEvents colMkStatus As DataGridViewTextBoxColumn
    Friend WithEvents colMkRincian As DataGridViewLinkColumn

    Friend WithEvents pnlState As Panel
    Friend WithEvents lblStateMessage As Label
    Friend WithEvents btnRetry As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        sidebar = New Panel()
        lblBrand = New Label()
        lblBrandSubtitle = New Label()
        lblRole = New Label()
        lblDosenName = New Label()
        lblDosenNidn = New Label()
        btnMenuStatistik = New Button()
        btnMenuMataKuliah = New Button()
        btnLogout = New Button()
        pnlMainContent = New Panel()
        pnlStatistikView = New Panel()
        pnlFeedbackSection = New Panel()
        dgvFeedback = New DataGridView()
        colFNo = New DataGridViewTextBoxColumn()
        colFMataKuliah = New DataGridViewTextBoxColumn()
        colFMahasiswa = New DataGridViewTextBoxColumn()
        colFWaktu = New DataGridViewTextBoxColumn()
        colFSkor = New DataGridViewTextBoxColumn()
        colFSaran = New DataGridViewTextBoxColumn()
        lblFeedbackSub = New Label()
        lblFeedbackTitle = New Label()
        pnlSpacerChart = New Panel()
        pnlFuzzyChartCard = New Panel()
        lblFuzzyTitle = New Label()
        lblFuzzySub = New Label()
        fuzzyChart = New FuzzyTsukamotoChartControl()
        lblFuzzyRulesSummary = New Label()
        pnlSpacerScore = New Panel()
        pnlSpacerMetrics = New Panel()
        pnlScoreCard = New Panel()
        lblScoreCardTitle = New Label()
        lblRataRataSkor = New Label()
        lblScoreScale = New Label()
        lblPredikatBadge = New Label()
        pnlAspects = New TableLayoutPanel()
        lblPedagogikTitle = New Label()
        pnlPedVal = New Panel()
        lblPedagogikVal = New Label()
        lblPedagogikScale = New Label()
        lblProfesionalTitle = New Label()
        pnlProfVal = New Panel()
        lblProfesionalVal = New Label()
        lblProfesionalScale = New Label()
        lblKepribadianTitle = New Label()
        pnlKepVal = New Panel()
        lblKepribadianVal = New Label()
        lblKepribadianScale = New Label()
        lblSosialTitle = New Label()
        pnlSosVal = New Panel()
        lblSosialVal = New Label()
        lblSosialScale = New Label()
        tblMetricCards = New TableLayoutPanel()
        cardTotal = New Panel()
        lblTotalTitle = New Label()
        lblTotalMahasiswa = New Label()
        lblTotalSub = New Label()
        cardSudah = New Panel()
        lblSudahTitle = New Label()
        lblSudahMengisi = New Label()
        lblSudahSub = New Label()
        cardBelum = New Panel()
        lblBelumTitle = New Label()
        lblBelumMengisi = New Label()
        lblBelumSub = New Label()
        cardPersen = New Panel()
        lblPersenTitle = New Label()
        lblPersentase = New Label()
        lblPersenSub = New Label()
        pnlMataKuliahView = New Panel()
        dgvMataKuliahDiajar = New DataGridView()
        colMkNo = New DataGridViewTextBoxColumn()
        colMkNama = New DataGridViewTextBoxColumn()
        colMkRuang = New DataGridViewTextBoxColumn()
        colMkMahasiswa = New DataGridViewTextBoxColumn()
        colMkSudah = New DataGridViewTextBoxColumn()
        colMkBelum = New DataGridViewTextBoxColumn()
        colMkPersen = New DataGridViewTextBoxColumn()
        colMkSkor = New DataGridViewTextBoxColumn()
        colMkStatus = New DataGridViewTextBoxColumn()
        colMkRincian = New DataGridViewLinkColumn()
        pnlMkHeader = New Panel()
        btnMkRincianButir = New Button()
        lblMkViewTitle = New Label()
        lblMkViewSub = New Label()
        pnlState = New Panel()
        btnRetry = New Button()
        lblStateMessage = New Label()
        pnlFilterCard = New Panel()
        tblDosenFilter = New TableLayoutPanel()
        lblFilterPeriode = New Label()
        lblFilterLabel = New Label()
        lblFilterKelas = New Label()
        cmbPeriode = New ComboBox()
        cmbMataKuliah = New ComboBox()
        cmbKelas = New ComboBox()
        btnRefresh = New Button()
        pnlTopBar = New Panel()
        lblLastUpdated = New Label()
        lblHeaderTitle = New Label()
        lblHeaderSubtitle = New Label()
        sidebar.SuspendLayout()
        pnlMainContent.SuspendLayout()
        pnlStatistikView.SuspendLayout()
        pnlFeedbackSection.SuspendLayout()
        CType(dgvFeedback, ComponentModel.ISupportInitialize).BeginInit()
        pnlFuzzyChartCard.SuspendLayout()
        pnlScoreCard.SuspendLayout()
        pnlAspects.SuspendLayout()
        pnlPedVal.SuspendLayout()
        pnlProfVal.SuspendLayout()
        pnlKepVal.SuspendLayout()
        pnlSosVal.SuspendLayout()
        tblMetricCards.SuspendLayout()
        cardTotal.SuspendLayout()
        cardSudah.SuspendLayout()
        cardBelum.SuspendLayout()
        cardPersen.SuspendLayout()
        pnlMataKuliahView.SuspendLayout()
        CType(dgvMataKuliahDiajar, ComponentModel.ISupportInitialize).BeginInit()
        pnlMkHeader.SuspendLayout()
        pnlState.SuspendLayout()
        pnlFilterCard.SuspendLayout()
        tblDosenFilter.SuspendLayout()
        pnlTopBar.SuspendLayout()
        SuspendLayout()
        ' 
        ' sidebar
        ' 
        sidebar.BackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        sidebar.Controls.Add(lblBrand)
        sidebar.Controls.Add(lblBrandSubtitle)
        sidebar.Controls.Add(lblRole)
        sidebar.Controls.Add(lblDosenName)
        sidebar.Controls.Add(lblDosenNidn)
        sidebar.Controls.Add(btnMenuStatistik)
        sidebar.Controls.Add(btnMenuMataKuliah)
        sidebar.Controls.Add(btnLogout)
        sidebar.Dock = DockStyle.Left
        sidebar.Location = New Point(0, 0)
        sidebar.Margin = New Padding(3, 4, 3, 4)
        sidebar.Name = "sidebar"
        sidebar.Size = New Size(274, 960)
        sidebar.TabIndex = 0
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
        ' lblBrandSubtitle
        ' 
        lblBrandSubtitle.AutoSize = True
        lblBrandSubtitle.Font = New Font("Segoe UI", 8.5F)
        lblBrandSubtitle.ForeColor = Color.FromArgb(CByte(190), CByte(205), CByte(220))
        lblBrandSubtitle.Location = New Point(34, 88)
        lblBrandSubtitle.Name = "lblBrandSubtitle"
        lblBrandSubtitle.Size = New Size(217, 20)
        lblBrandSubtitle.TabIndex = 1
        lblBrandSubtitle.Text = "Evaluasi Dosen oleh Mahasiswa"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblRole.ForeColor = Color.FromArgb(CByte(214), CByte(226), CByte(206))
        lblRole.Location = New Point(34, 120)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(120, 20)
        lblRole.TabIndex = 2
        lblRole.Text = "PORTAL DOSEN"
        ' 
        ' lblDosenName
        ' 
        lblDosenName.AutoEllipsis = True
        lblDosenName.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblDosenName.ForeColor = Color.White
        lblDosenName.Location = New Point(34, 144)
        lblDosenName.Name = "lblDosenName"
        lblDosenName.Size = New Size(220, 48)
        lblDosenName.TabIndex = 3
        lblDosenName.Text = "Nama Dosen"
        ' 
        ' lblDosenNidn
        ' 
        lblDosenNidn.AutoSize = True
        lblDosenNidn.Font = New Font("Segoe UI", 8.5F)
        lblDosenNidn.ForeColor = Color.FromArgb(CByte(190), CByte(205), CByte(220))
        lblDosenNidn.Location = New Point(34, 194)
        lblDosenNidn.Name = "lblDosenNidn"
        lblDosenNidn.Size = New Size(45, 20)
        lblDosenNidn.TabIndex = 4
        lblDosenNidn.Text = "NIP: -"
        ' 
        ' btnMenuStatistik
        ' 
        btnMenuStatistik.BackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnMenuStatistik.Cursor = Cursors.Hand
        btnMenuStatistik.FlatAppearance.BorderSize = 0
        btnMenuStatistik.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnMenuStatistik.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnMenuStatistik.FlatStyle = FlatStyle.Flat
        btnMenuStatistik.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnMenuStatistik.ForeColor = Color.White
        btnMenuStatistik.Location = New Point(0, 240)
        btnMenuStatistik.Margin = New Padding(3, 4, 3, 4)
        btnMenuStatistik.Name = "btnMenuStatistik"
        btnMenuStatistik.Padding = New Padding(28, 0, 12, 0)
        btnMenuStatistik.Size = New Size(274, 54)
        btnMenuStatistik.TabIndex = 5
        btnMenuStatistik.Text = "Statistik Hasil EDOM"
        btnMenuStatistik.TextAlign = ContentAlignment.MiddleLeft
        btnMenuStatistik.UseVisualStyleBackColor = False
        ' 
        ' btnMenuMataKuliah
        ' 
        btnMenuMataKuliah.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnMenuMataKuliah.Cursor = Cursors.Hand
        btnMenuMataKuliah.FlatAppearance.BorderSize = 0
        btnMenuMataKuliah.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(114), CByte(142), CByte(109))
        btnMenuMataKuliah.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(88), CByte(118), CByte(84))
        btnMenuMataKuliah.FlatStyle = FlatStyle.Flat
        btnMenuMataKuliah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnMenuMataKuliah.ForeColor = Color.White
        btnMenuMataKuliah.Location = New Point(0, 302)
        btnMenuMataKuliah.Margin = New Padding(3, 4, 3, 4)
        btnMenuMataKuliah.Name = "btnMenuMataKuliah"
        btnMenuMataKuliah.Padding = New Padding(28, 0, 12, 0)
        btnMenuMataKuliah.Size = New Size(274, 54)
        btnMenuMataKuliah.TabIndex = 6
        btnMenuMataKuliah.Text = "Mata Kuliah Diajar"
        btnMenuMataKuliah.TextAlign = ContentAlignment.MiddleLeft
        btnMenuMataKuliah.UseVisualStyleBackColor = False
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
        btnLogout.Location = New Point(28, 879)
        btnLogout.Margin = New Padding(3, 4, 3, 4)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(217, 56)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' pnlMainContent
        ' 
        pnlMainContent.AutoScroll = False
        pnlMainContent.BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        pnlMainContent.Controls.Add(pnlStatistikView)
        pnlMainContent.Controls.Add(pnlMataKuliahView)
        pnlMainContent.Controls.Add(pnlState)
        pnlMainContent.Controls.Add(pnlFilterCard)
        pnlMainContent.Controls.Add(pnlTopBar)
        pnlMainContent.Dock = DockStyle.Fill
        pnlMainContent.Location = New Point(274, 0)
        pnlMainContent.Margin = New Padding(3, 4, 3, 4)
        pnlMainContent.Name = "pnlMainContent"
        pnlMainContent.Padding = New Padding(32, 24, 32, 24)
        pnlMainContent.Size = New Size(1193, 960)
        pnlMainContent.TabIndex = 1
        ' 
        ' pnlStatistikView
        ' 
        pnlStatistikView.AutoScroll = True
        pnlStatistikView.Controls.Add(pnlFeedbackSection)
        pnlStatistikView.Controls.Add(pnlSpacerChart)
        pnlStatistikView.Controls.Add(pnlFuzzyChartCard)
        pnlStatistikView.Controls.Add(pnlSpacerScore)
        pnlStatistikView.Controls.Add(pnlScoreCard)
        pnlStatistikView.Controls.Add(pnlSpacerMetrics)
        pnlStatistikView.Controls.Add(tblMetricCards)
        pnlStatistikView.Dock = DockStyle.Fill
        pnlStatistikView.Location = New Point(32, 174)
        pnlStatistikView.Name = "pnlStatistikView"
        pnlStatistikView.Padding = New Padding(0, 16, 0, 16)
        pnlStatistikView.Size = New Size(1129, 762)
        pnlStatistikView.TabIndex = 2
        ' 
        ' pnlFeedbackSection
        ' 
        pnlFeedbackSection.BackColor = Color.White
        pnlFeedbackSection.Controls.Add(dgvFeedback)
        pnlFeedbackSection.Controls.Add(lblFeedbackSub)
        pnlFeedbackSection.Controls.Add(lblFeedbackTitle)
        pnlFeedbackSection.Dock = DockStyle.Top
        pnlFeedbackSection.Location = New Point(0, 942)
        pnlFeedbackSection.Margin = New Padding(0, 16, 0, 0)
        pnlFeedbackSection.Name = "pnlFeedbackSection"
        pnlFeedbackSection.Padding = New Padding(20, 16, 20, 16)
        pnlFeedbackSection.Size = New Size(1108, 420)
        pnlFeedbackSection.TabIndex = 2
        ' 
        ' dgvFeedback
        ' 
        dgvFeedback.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvFeedback.Columns.AddRange(New DataGridViewColumn() {colFNo, colFMataKuliah, colFMahasiswa, colFWaktu, colFSkor, colFSaran})
        dgvFeedback.Cursor = Cursors.Hand
        dgvFeedback.Location = New Point(20, 74)
        dgvFeedback.Name = "dgvFeedback"
        dgvFeedback.RowHeadersWidth = 51
        dgvFeedback.Size = New Size(1068, 326)
        dgvFeedback.TabIndex = 2
        ' 
        ' colFNo
        ' 
        colFNo.FillWeight = 35.0F
        colFNo.HeaderText = "No"
        colFNo.MinimumWidth = 40
        colFNo.Name = "colFNo"
        colFNo.ReadOnly = True
        colFNo.Width = 125
        ' 
        ' colFMataKuliah
        ' 
        colFMataKuliah.FillWeight = 110.0F
        colFMataKuliah.HeaderText = "Mata Kuliah"
        colFMataKuliah.MinimumWidth = 140
        colFMataKuliah.Name = "colFMataKuliah"
        colFMataKuliah.ReadOnly = True
        colFMataKuliah.Width = 140
        ' 
        ' colFMahasiswa
        ' 
        colFMahasiswa.FillWeight = 85.0F
        colFMahasiswa.HeaderText = "Kelas"
        colFMahasiswa.MinimumWidth = 100
        colFMahasiswa.Name = "colFMahasiswa"
        colFMahasiswa.ReadOnly = True
        colFMahasiswa.Width = 125
        ' 
        ' colFWaktu
        ' 
        colFWaktu.FillWeight = 95.0F
        colFWaktu.HeaderText = "Waktu Pengisian"
        colFWaktu.MinimumWidth = 110
        colFWaktu.Name = "colFWaktu"
        colFWaktu.ReadOnly = True
        colFWaktu.Width = 125
        ' 
        ' colFSkor
        ' 
        colFSkor.FillWeight = 80.0F
        colFSkor.HeaderText = "Skor (1-5)"
        colFSkor.MinimumWidth = 90
        colFSkor.Name = "colFSkor"
        colFSkor.ReadOnly = True
        colFSkor.Width = 125
        ' 
        ' colFSaran
        ' 
        colFSaran.FillWeight = 200.0F
        colFSaran.HeaderText = "Kritik & Saran / Masukan Mahasiswa"
        colFSaran.MinimumWidth = 180
        colFSaran.Name = "colFSaran"
        colFSaran.ReadOnly = True
        colFSaran.Width = 180
        ' 
        ' lblFeedbackSub
        ' 
        lblFeedbackSub.AutoSize = True
        lblFeedbackSub.Font = New Font("Segoe UI", 9.0F)
        lblFeedbackSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblFeedbackSub.Location = New Point(22, 44)
        lblFeedbackSub.Name = "lblFeedbackSub"
        lblFeedbackSub.Size = New Size(575, 20)
        lblFeedbackSub.TabIndex = 1
        lblFeedbackSub.Text = "Daftar hasil pengisian evaluasi mahasiswa (skor per responden serta saran konstruktif)"
        ' 
        ' lblFeedbackTitle
        ' 
        lblFeedbackTitle.AutoSize = True
        lblFeedbackTitle.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblFeedbackTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFeedbackTitle.Location = New Point(20, 16)
        lblFeedbackTitle.Name = "lblFeedbackTitle"
        lblFeedbackTitle.Size = New Size(415, 25)
        lblFeedbackTitle.TabIndex = 0
        lblFeedbackTitle.Text = "Rincian Respon Pengisian & Masukan Mahasiswa"
        lblFeedbackTitle.UseMnemonic = False
        ' 
        ' pnlSpacerChart
        ' 
        pnlSpacerChart.BackColor = Color.Transparent
        pnlSpacerChart.Dock = DockStyle.Top
        pnlSpacerChart.Location = New Point(0, 928)
        pnlSpacerChart.Name = "pnlSpacerChart"
        pnlSpacerChart.Size = New Size(1108, 14)
        pnlSpacerChart.TabIndex = 5
        ' 
        ' pnlFuzzyChartCard
        ' 
        pnlFuzzyChartCard.BackColor = Color.White
        pnlFuzzyChartCard.Controls.Add(lblFuzzyTitle)
        pnlFuzzyChartCard.Controls.Add(lblFuzzySub)
        pnlFuzzyChartCard.Controls.Add(fuzzyChart)
        pnlFuzzyChartCard.Controls.Add(lblFuzzyRulesSummary)
        pnlFuzzyChartCard.Dock = DockStyle.Top
        pnlFuzzyChartCard.Location = New Point(0, 280)
        pnlFuzzyChartCard.Name = "pnlFuzzyChartCard"
        pnlFuzzyChartCard.Padding = New Padding(20, 16, 20, 16)
        pnlFuzzyChartCard.Size = New Size(1108, 648)
        pnlFuzzyChartCard.TabIndex = 4
        ' 
        ' lblFuzzyTitle
        ' 
        lblFuzzyTitle.AutoSize = True
        lblFuzzyTitle.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblFuzzyTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblFuzzyTitle.Location = New Point(20, 14)
        lblFuzzyTitle.Name = "lblFuzzyTitle"
        lblFuzzyTitle.Size = New Size(445, 25)
        lblFuzzyTitle.TabIndex = 0
        lblFuzzyTitle.Text = "Grafik Fuzzy Tsukamoto (Fuzzifikasi Input & Output)"
        lblFuzzyTitle.UseMnemonic = False
        ' 
        ' lblFuzzySub
        ' 
        lblFuzzySub.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblFuzzySub.AutoEllipsis = True
        lblFuzzySub.Font = New Font("Segoe UI", 9.0F)
        lblFuzzySub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblFuzzySub.Location = New Point(22, 42)
        lblFuzzySub.Name = "lblFuzzySub"
        lblFuzzySub.Size = New Size(1066, 22)
        lblFuzzySub.TabIndex = 1
        lblFuzzySub.Text = "Pemetaan skor 4 kompetensi (1-5) ke kurva input dan kurva output monoton hingga nilai defuzzifikasi Z (0-100)"
        ' 
        ' fuzzyChart
        ' 
        fuzzyChart.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        fuzzyChart.BackColor = Color.White
        fuzzyChart.Font = New Font("Segoe UI", 8.5F)
        fuzzyChart.Location = New Point(20, 72)
        fuzzyChart.Name = "fuzzyChart"
        fuzzyChart.Size = New Size(1068, 528)
        fuzzyChart.TabIndex = 2
        ' 
        ' lblFuzzyRulesSummary
        ' 
        lblFuzzyRulesSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblFuzzyRulesSummary.AutoEllipsis = True
        lblFuzzyRulesSummary.Font = New Font("Segoe UI", 8.5F)
        lblFuzzyRulesSummary.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblFuzzyRulesSummary.Location = New Point(22, 608)
        lblFuzzyRulesSummary.Name = "lblFuzzyRulesSummary"
        lblFuzzyRulesSummary.Size = New Size(1066, 24)
        lblFuzzyRulesSummary.TabIndex = 3
        lblFuzzyRulesSummary.Text = "Menunggu data pengisian EDOM..."
        ' 
        ' pnlSpacerScore
        ' 
        pnlSpacerScore.BackColor = Color.Transparent
        pnlSpacerScore.Dock = DockStyle.Top
        pnlSpacerScore.Location = New Point(0, 266)
        pnlSpacerScore.Name = "pnlSpacerScore"
        pnlSpacerScore.Size = New Size(1108, 14)
        pnlSpacerScore.TabIndex = 3
        ' 
        ' pnlSpacerMetrics
        ' 
        pnlSpacerMetrics.BackColor = Color.Transparent
        pnlSpacerMetrics.Dock = DockStyle.Top
        pnlSpacerMetrics.Location = New Point(0, 126)
        pnlSpacerMetrics.Name = "pnlSpacerMetrics"
        pnlSpacerMetrics.Size = New Size(1108, 14)
        pnlSpacerMetrics.TabIndex = 4
        ' 
        ' pnlScoreCard
        ' 
        pnlScoreCard.BackColor = Color.White
        pnlScoreCard.Controls.Add(lblScoreCardTitle)
        pnlScoreCard.Controls.Add(lblRataRataSkor)
        pnlScoreCard.Controls.Add(lblScoreScale)
        pnlScoreCard.Controls.Add(lblPredikatBadge)
        pnlScoreCard.Controls.Add(pnlAspects)
        pnlScoreCard.Dock = DockStyle.Top
        pnlScoreCard.Location = New Point(0, 140)
        pnlScoreCard.Margin = New Padding(0)
        pnlScoreCard.Name = "pnlScoreCard"
        pnlScoreCard.Padding = New Padding(20, 16, 20, 16)
        pnlScoreCard.Size = New Size(1108, 140)
        pnlScoreCard.TabIndex = 1
        ' 
        ' lblScoreCardTitle
        ' 
        lblScoreCardTitle.AutoSize = True
        lblScoreCardTitle.Font = New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold)
        lblScoreCardTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblScoreCardTitle.Location = New Point(20, 16)
        lblScoreCardTitle.Name = "lblScoreCardTitle"
        lblScoreCardTitle.Size = New Size(187, 25)
        lblScoreCardTitle.TabIndex = 0
        lblScoreCardTitle.Text = "Indeks Kinerja Dosen"
        ' 
        ' lblRataRataSkor
        ' 
        lblRataRataSkor.AutoSize = True
        lblRataRataSkor.Font = New Font("Segoe UI", 28.0F, FontStyle.Bold)
        lblRataRataSkor.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblRataRataSkor.Location = New Point(16, 44)
        lblRataRataSkor.Name = "lblRataRataSkor"
        lblRataRataSkor.Size = New Size(121, 62)
        lblRataRataSkor.TabIndex = 1
        lblRataRataSkor.Text = "0.00"
        ' 
        ' lblScoreScale
        ' 
        lblScoreScale.AutoSize = True
        lblScoreScale.Font = New Font("Segoe UI", 10.0F)
        lblScoreScale.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblScoreScale.Location = New Point(145, 74)
        lblScoreScale.Name = "lblScoreScale"
        lblScoreScale.Size = New Size(49, 23)
        lblScoreScale.TabIndex = 2
        lblScoreScale.Text = "/ 100"
        ' 
        ' lblPredikatBadge
        ' 
        lblPredikatBadge.BackColor = Color.FromArgb(CByte(236), CByte(241), CByte(234))
        lblPredikatBadge.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblPredikatBadge.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblPredikatBadge.Location = New Point(20, 106)
        lblPredikatBadge.Name = "lblPredikatBadge"
        lblPredikatBadge.Size = New Size(150, 24)
        lblPredikatBadge.TabIndex = 3
        lblPredikatBadge.Text = "Belum Ada Nilai"
        lblPredikatBadge.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlAspects
        ' 
        pnlAspects.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlAspects.ColumnCount = 4
        pnlAspects.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        pnlAspects.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        pnlAspects.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        pnlAspects.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        pnlAspects.Controls.Add(lblPedagogikTitle, 0, 0)
        pnlAspects.Controls.Add(pnlPedVal, 0, 1)
        pnlAspects.Controls.Add(lblProfesionalTitle, 1, 0)
        pnlAspects.Controls.Add(pnlProfVal, 1, 1)
        pnlAspects.Controls.Add(lblKepribadianTitle, 2, 0)
        pnlAspects.Controls.Add(pnlKepVal, 2, 1)
        pnlAspects.Controls.Add(lblSosialTitle, 3, 0)
        pnlAspects.Controls.Add(pnlSosVal, 3, 1)
        pnlAspects.Location = New Point(270, 14)
        pnlAspects.Name = "pnlAspects"
        pnlAspects.RowCount = 2
        pnlAspects.RowStyles.Add(New RowStyle(SizeType.Absolute, 50.0F))
        pnlAspects.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0F))
        pnlAspects.Size = New Size(818, 96)
        pnlAspects.TabIndex = 4
        ' 
        ' lblPedagogikTitle
        ' 
        lblPedagogikTitle.Dock = DockStyle.Fill
        lblPedagogikTitle.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblPedagogikTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblPedagogikTitle.Location = New Point(3, 0)
        lblPedagogikTitle.Margin = New Padding(3, 0, 8, 2)
        lblPedagogikTitle.Name = "lblPedagogikTitle"
        lblPedagogikTitle.Size = New Size(204, 38)
        lblPedagogikTitle.TabIndex = 0
        lblPedagogikTitle.Text = "Kompetensi Pedagogik"
        lblPedagogikTitle.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlPedVal
        ' 
        pnlPedVal.Controls.Add(lblPedagogikScale)
        pnlPedVal.Controls.Add(lblPedagogikVal)
        pnlPedVal.Dock = DockStyle.Fill
        pnlPedVal.Location = New Point(3, 40)
        pnlPedVal.Margin = New Padding(3, 0, 4, 0)
        pnlPedVal.Name = "pnlPedVal"
        pnlPedVal.Size = New Size(197, 44)
        pnlPedVal.TabIndex = 1
        ' 
        ' lblPedagogikVal
        ' 
        lblPedagogikVal.AutoSize = True
        lblPedagogikVal.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblPedagogikVal.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblPedagogikVal.Location = New Point(0, 2)
        lblPedagogikVal.Name = "lblPedagogikVal"
        lblPedagogikVal.Size = New Size(72, 37)
        lblPedagogikVal.TabIndex = 0
        lblPedagogikVal.Text = "0.00"
        ' 
        ' lblPedagogikScale
        ' 
        lblPedagogikScale.AutoSize = True
        lblPedagogikScale.Font = New Font("Segoe UI", 9.0F)
        lblPedagogikScale.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblPedagogikScale.Location = New Point(74, 15)
        lblPedagogikScale.Name = "lblPedagogikScale"
        lblPedagogikScale.Size = New Size(46, 20)
        lblPedagogikScale.TabIndex = 1
        lblPedagogikScale.Text = "/ 5.00"
        ' 
        ' lblProfesionalTitle
        ' 
        lblProfesionalTitle.Dock = DockStyle.Fill
        lblProfesionalTitle.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblProfesionalTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblProfesionalTitle.Location = New Point(218, 0)
        lblProfesionalTitle.Margin = New Padding(3, 0, 8, 2)
        lblProfesionalTitle.Name = "lblProfesionalTitle"
        lblProfesionalTitle.Size = New Size(204, 38)
        lblProfesionalTitle.TabIndex = 2
        lblProfesionalTitle.Text = "Kompetensi Profesional"
        lblProfesionalTitle.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlProfVal
        ' 
        pnlProfVal.Controls.Add(lblProfesionalScale)
        pnlProfVal.Controls.Add(lblProfesionalVal)
        pnlProfVal.Dock = DockStyle.Fill
        pnlProfVal.Location = New Point(207, 40)
        pnlProfVal.Margin = New Padding(3, 0, 4, 0)
        pnlProfVal.Name = "pnlProfVal"
        pnlProfVal.Size = New Size(197, 44)
        pnlProfVal.TabIndex = 3
        ' 
        ' lblProfesionalVal
        ' 
        lblProfesionalVal.AutoSize = True
        lblProfesionalVal.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblProfesionalVal.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblProfesionalVal.Location = New Point(0, 2)
        lblProfesionalVal.Name = "lblProfesionalVal"
        lblProfesionalVal.Size = New Size(72, 37)
        lblProfesionalVal.TabIndex = 0
        lblProfesionalVal.Text = "0.00"
        ' 
        ' lblProfesionalScale
        ' 
        lblProfesionalScale.AutoSize = True
        lblProfesionalScale.Font = New Font("Segoe UI", 9.0F)
        lblProfesionalScale.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblProfesionalScale.Location = New Point(74, 15)
        lblProfesionalScale.Name = "lblProfesionalScale"
        lblProfesionalScale.Size = New Size(46, 20)
        lblProfesionalScale.TabIndex = 1
        lblProfesionalScale.Text = "/ 5.00"
        ' 
        ' lblKepribadianTitle
        ' 
        lblKepribadianTitle.Dock = DockStyle.Fill
        lblKepribadianTitle.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblKepribadianTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblKepribadianTitle.Location = New Point(433, 0)
        lblKepribadianTitle.Margin = New Padding(3, 0, 8, 2)
        lblKepribadianTitle.Name = "lblKepribadianTitle"
        lblKepribadianTitle.Size = New Size(204, 38)
        lblKepribadianTitle.TabIndex = 4
        lblKepribadianTitle.Text = "Kompetensi Kepribadian"
        lblKepribadianTitle.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlKepVal
        ' 
        pnlKepVal.Controls.Add(lblKepribadianScale)
        pnlKepVal.Controls.Add(lblKepribadianVal)
        pnlKepVal.Dock = DockStyle.Fill
        pnlKepVal.Location = New Point(411, 40)
        pnlKepVal.Margin = New Padding(3, 0, 4, 0)
        pnlKepVal.Name = "pnlKepVal"
        pnlKepVal.Size = New Size(197, 44)
        pnlKepVal.TabIndex = 5
        ' 
        ' lblKepribadianVal
        ' 
        lblKepribadianVal.AutoSize = True
        lblKepribadianVal.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblKepribadianVal.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblKepribadianVal.Location = New Point(0, 2)
        lblKepribadianVal.Name = "lblKepribadianVal"
        lblKepribadianVal.Size = New Size(72, 37)
        lblKepribadianVal.TabIndex = 0
        lblKepribadianVal.Text = "0.00"
        ' 
        ' lblKepribadianScale
        ' 
        lblKepribadianScale.AutoSize = True
        lblKepribadianScale.Font = New Font("Segoe UI", 9.0F)
        lblKepribadianScale.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblKepribadianScale.Location = New Point(74, 15)
        lblKepribadianScale.Name = "lblKepribadianScale"
        lblKepribadianScale.Size = New Size(46, 20)
        lblKepribadianScale.TabIndex = 1
        lblKepribadianScale.Text = "/ 5.00"
        ' 
        ' lblSosialTitle
        ' 
        lblSosialTitle.Dock = DockStyle.Fill
        lblSosialTitle.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        lblSosialTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblSosialTitle.Location = New Point(648, 0)
        lblSosialTitle.Margin = New Padding(3, 0, 4, 2)
        lblSosialTitle.Name = "lblSosialTitle"
        lblSosialTitle.Size = New Size(208, 38)
        lblSosialTitle.TabIndex = 6
        lblSosialTitle.Text = "Kompetensi Sosial"
        lblSosialTitle.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' pnlSosVal
        ' 
        pnlSosVal.Controls.Add(lblSosialScale)
        pnlSosVal.Controls.Add(lblSosialVal)
        pnlSosVal.Dock = DockStyle.Fill
        pnlSosVal.Location = New Point(615, 40)
        pnlSosVal.Margin = New Padding(3, 0, 4, 0)
        pnlSosVal.Name = "pnlSosVal"
        pnlSosVal.Size = New Size(200, 44)
        pnlSosVal.TabIndex = 7
        ' 
        ' lblSosialVal
        ' 
        lblSosialVal.AutoSize = True
        lblSosialVal.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblSosialVal.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblSosialVal.Location = New Point(0, 2)
        lblSosialVal.Name = "lblSosialVal"
        lblSosialVal.Size = New Size(72, 37)
        lblSosialVal.TabIndex = 0
        lblSosialVal.Text = "0.00"
        ' 
        ' lblSosialScale
        ' 
        lblSosialScale.AutoSize = True
        lblSosialScale.Font = New Font("Segoe UI", 9.0F)
        lblSosialScale.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblSosialScale.Location = New Point(74, 15)
        lblSosialScale.Name = "lblSosialScale"
        lblSosialScale.Size = New Size(46, 20)
        lblSosialScale.TabIndex = 1
        lblSosialScale.Text = "/ 5.00"
        ' 
        ' tblMetricCards
        ' 
        tblMetricCards.ColumnCount = 4
        tblMetricCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tblMetricCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tblMetricCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tblMetricCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tblMetricCards.Controls.Add(cardTotal, 0, 0)
        tblMetricCards.Controls.Add(cardSudah, 1, 0)
        tblMetricCards.Controls.Add(cardBelum, 2, 0)
        tblMetricCards.Controls.Add(cardPersen, 3, 0)
        tblMetricCards.Dock = DockStyle.Top
        tblMetricCards.Location = New Point(0, 16)
        tblMetricCards.Name = "tblMetricCards"
        tblMetricCards.RowCount = 1
        tblMetricCards.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblMetricCards.Size = New Size(1108, 110)
        tblMetricCards.TabIndex = 0
        ' 
        ' cardTotal
        ' 
        cardTotal.BackColor = Color.White
        cardTotal.Controls.Add(lblTotalTitle)
        cardTotal.Controls.Add(lblTotalMahasiswa)
        cardTotal.Controls.Add(lblTotalSub)
        cardTotal.Dock = DockStyle.Fill
        cardTotal.Location = New Point(0, 0)
        cardTotal.Margin = New Padding(0, 0, 10, 0)
        cardTotal.Name = "cardTotal"
        cardTotal.Padding = New Padding(16, 12, 16, 12)
        cardTotal.Size = New Size(267, 110)
        cardTotal.TabIndex = 0
        ' 
        ' lblTotalTitle
        ' 
        lblTotalTitle.AutoSize = True
        lblTotalTitle.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblTotalTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblTotalTitle.Location = New Point(16, 12)
        lblTotalTitle.Name = "lblTotalTitle"
        lblTotalTitle.Size = New Size(134, 20)
        lblTotalTitle.TabIndex = 0
        lblTotalTitle.Text = "TARGET EVALUASI"
        ' 
        ' lblTotalMahasiswa
        ' 
        lblTotalMahasiswa.AutoSize = True
        lblTotalMahasiswa.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblTotalMahasiswa.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblTotalMahasiswa.Location = New Point(14, 34)
        lblTotalMahasiswa.Name = "lblTotalMahasiswa"
        lblTotalMahasiswa.Size = New Size(40, 46)
        lblTotalMahasiswa.TabIndex = 1
        lblTotalMahasiswa.Text = "0"
        ' 
        ' lblTotalSub
        ' 
        lblTotalSub.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblTotalSub.AutoEllipsis = True
        lblTotalSub.Font = New Font("Segoe UI", 8.0F)
        lblTotalSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblTotalSub.Location = New Point(16, 80)
        lblTotalSub.Name = "lblTotalSub"
        lblTotalSub.Size = New Size(235, 19)
        lblTotalSub.TabIndex = 2
        lblTotalSub.Text = "Target pengisian per MK"
        ' 
        ' cardSudah
        ' 
        cardSudah.BackColor = Color.White
        cardSudah.Controls.Add(lblSudahTitle)
        cardSudah.Controls.Add(lblSudahMengisi)
        cardSudah.Controls.Add(lblSudahSub)
        cardSudah.Dock = DockStyle.Fill
        cardSudah.Location = New Point(287, 0)
        cardSudah.Margin = New Padding(10, 0, 10, 0)
        cardSudah.Name = "cardSudah"
        cardSudah.Padding = New Padding(16, 12, 16, 12)
        cardSudah.Size = New Size(257, 110)
        cardSudah.TabIndex = 1
        ' 
        ' lblSudahTitle
        ' 
        lblSudahTitle.AutoSize = True
        lblSudahTitle.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblSudahTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblSudahTitle.Location = New Point(16, 12)
        lblSudahTitle.Name = "lblSudahTitle"
        lblSudahTitle.Size = New Size(172, 20)
        lblSudahTitle.TabIndex = 0
        lblSudahTitle.Text = "SUDAH MENGISI EDOM"
        ' 
        ' lblSudahMengisi
        ' 
        lblSudahMengisi.AutoSize = True
        lblSudahMengisi.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblSudahMengisi.ForeColor = Color.FromArgb(CByte(25), CByte(135), CByte(84))
        lblSudahMengisi.Location = New Point(14, 34)
        lblSudahMengisi.Name = "lblSudahMengisi"
        lblSudahMengisi.Size = New Size(40, 46)
        lblSudahMengisi.TabIndex = 1
        lblSudahMengisi.Text = "0"
        ' 
        ' lblSudahSub
        ' 
        lblSudahSub.AutoSize = True
        lblSudahSub.Font = New Font("Segoe UI", 8.0F)
        lblSudahSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblSudahSub.Location = New Point(16, 80)
        lblSudahSub.Name = "lblSudahSub"
        lblSudahSub.Size = New Size(145, 19)
        lblSudahSub.TabIndex = 2
        lblSudahSub.Text = "Evaluasi telah diterima"
        ' 
        ' cardBelum
        ' 
        cardBelum.BackColor = Color.White
        cardBelum.Controls.Add(lblBelumTitle)
        cardBelum.Controls.Add(lblBelumMengisi)
        cardBelum.Controls.Add(lblBelumSub)
        cardBelum.Dock = DockStyle.Fill
        cardBelum.Location = New Point(564, 0)
        cardBelum.Margin = New Padding(10, 0, 10, 0)
        cardBelum.Name = "cardBelum"
        cardBelum.Padding = New Padding(16, 12, 16, 12)
        cardBelum.Size = New Size(257, 110)
        cardBelum.TabIndex = 2
        ' 
        ' lblBelumTitle
        ' 
        lblBelumTitle.AutoSize = True
        lblBelumTitle.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblBelumTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblBelumTitle.Location = New Point(16, 12)
        lblBelumTitle.Name = "lblBelumTitle"
        lblBelumTitle.Size = New Size(122, 20)
        lblBelumTitle.TabIndex = 0
        lblBelumTitle.Text = "BELUM MENGISI"
        ' 
        ' lblBelumMengisi
        ' 
        lblBelumMengisi.AutoSize = True
        lblBelumMengisi.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblBelumMengisi.ForeColor = Color.FromArgb(CByte(176), CByte(42), CByte(55))
        lblBelumMengisi.Location = New Point(14, 34)
        lblBelumMengisi.Name = "lblBelumMengisi"
        lblBelumMengisi.Size = New Size(40, 46)
        lblBelumMengisi.TabIndex = 1
        lblBelumMengisi.Text = "0"
        ' 
        ' lblBelumSub
        ' 
        lblBelumSub.AutoSize = True
        lblBelumSub.Font = New Font("Segoe UI", 8.0F)
        lblBelumSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblBelumSub.Location = New Point(16, 80)
        lblBelumSub.Name = "lblBelumSub"
        lblBelumSub.Size = New Size(193, 19)
        lblBelumSub.TabIndex = 2
        lblBelumSub.Text = "Menunggu respon evaluasi"
        ' 
        ' cardPersen
        ' 
        cardPersen.BackColor = Color.White
        cardPersen.Controls.Add(lblPersenTitle)
        cardPersen.Controls.Add(lblPersentase)
        cardPersen.Controls.Add(lblPersenSub)
        cardPersen.Dock = DockStyle.Fill
        cardPersen.Location = New Point(841, 0)
        cardPersen.Margin = New Padding(10, 0, 0, 0)
        cardPersen.Name = "cardPersen"
        cardPersen.Padding = New Padding(16, 12, 16, 12)
        cardPersen.Size = New Size(267, 110)
        cardPersen.TabIndex = 3
        ' 
        ' lblPersenTitle
        ' 
        lblPersenTitle.AutoSize = True
        lblPersenTitle.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblPersenTitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblPersenTitle.Location = New Point(16, 12)
        lblPersenTitle.Name = "lblPersenTitle"
        lblPersenTitle.Size = New Size(154, 20)
        lblPersenTitle.TabIndex = 0
        lblPersenTitle.Text = "TINGKAT PARTISIPASI"
        ' 
        ' lblPersentase
        ' 
        lblPersentase.AutoSize = True
        lblPersentase.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblPersentase.ForeColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        lblPersentase.Location = New Point(14, 34)
        lblPersentase.Name = "lblPersentase"
        lblPersentase.Size = New Size(98, 46)
        lblPersentase.TabIndex = 1
        lblPersentase.Text = "0.0%"
        ' 
        ' lblPersenSub
        ' 
        lblPersenSub.AutoSize = True
        lblPersenSub.Font = New Font("Segoe UI", 8.0F)
        lblPersenSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblPersenSub.Location = New Point(16, 80)
        lblPersenSub.Name = "lblPersenSub"
        lblPersenSub.Size = New Size(165, 19)
        lblPersenSub.TabIndex = 2
        lblPersenSub.Text = "Target partisipasi: >=75%"
        ' 
        ' pnlMataKuliahView
        ' 
        pnlMataKuliahView.Controls.Add(dgvMataKuliahDiajar)
        pnlMataKuliahView.Controls.Add(pnlMkHeader)
        pnlMataKuliahView.Dock = DockStyle.Fill
        pnlMataKuliahView.Location = New Point(32, 174)
        pnlMataKuliahView.Name = "pnlMataKuliahView"
        pnlMataKuliahView.Padding = New Padding(0, 16, 0, 16)
        pnlMataKuliahView.Size = New Size(1129, 762)
        pnlMataKuliahView.TabIndex = 3
        pnlMataKuliahView.Visible = False
        ' 
        ' dgvMataKuliahDiajar
        ' 
        dgvMataKuliahDiajar.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvMataKuliahDiajar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMataKuliahDiajar.Columns.AddRange(New DataGridViewColumn() {colMkNo, colMkNama, colMkRuang, colMkMahasiswa, colMkSudah, colMkBelum, colMkPersen, colMkSkor, colMkStatus, colMkRincian})
        dgvMataKuliahDiajar.Cursor = Cursors.Hand
        dgvMataKuliahDiajar.Location = New Point(0, 110)
        dgvMataKuliahDiajar.Name = "dgvMataKuliahDiajar"
        dgvMataKuliahDiajar.RowHeadersWidth = 51
        dgvMataKuliahDiajar.Size = New Size(1129, 636)
        dgvMataKuliahDiajar.TabIndex = 1
        ' 
        ' colMkNo
        ' 
        colMkNo.FillWeight = 40.0F
        colMkNo.HeaderText = "No"
        colMkNo.MinimumWidth = 40
        colMkNo.Name = "colMkNo"
        colMkNo.ReadOnly = True
        colMkNo.Width = 125
        ' 
        ' colMkNama
        ' 
        colMkNama.FillWeight = 160.0F
        colMkNama.HeaderText = "Nama Mata Kuliah"
        colMkNama.MinimumWidth = 150
        colMkNama.Name = "colMkNama"
        colMkNama.ReadOnly = True
        colMkNama.Width = 150
        ' 
        ' colMkRuang
        ' 
        colMkRuang.FillWeight = 85.0F
        colMkRuang.HeaderText = "Kelas"
        colMkRuang.MinimumWidth = 85
        colMkRuang.Name = "colMkRuang"
        colMkRuang.ReadOnly = True
        colMkRuang.Width = 125
        ' 
        ' colMkMahasiswa
        ' 
        colMkMahasiswa.FillWeight = 80.0F
        colMkMahasiswa.HeaderText = "Mahasiswa"
        colMkMahasiswa.MinimumWidth = 80
        colMkMahasiswa.Name = "colMkMahasiswa"
        colMkMahasiswa.ReadOnly = True
        colMkMahasiswa.Width = 125
        ' 
        ' colMkSudah
        ' 
        colMkSudah.FillWeight = 85.0F
        colMkSudah.HeaderText = "Sudah Mengisi"
        colMkSudah.MinimumWidth = 85
        colMkSudah.Name = "colMkSudah"
        colMkSudah.ReadOnly = True
        colMkSudah.Width = 125
        ' 
        ' colMkBelum
        ' 
        colMkBelum.FillWeight = 85.0F
        colMkBelum.HeaderText = "Belum Mengisi"
        colMkBelum.MinimumWidth = 85
        colMkBelum.Name = "colMkBelum"
        colMkBelum.ReadOnly = True
        colMkBelum.Width = 125
        ' 
        ' colMkPersen
        ' 
        colMkPersen.FillWeight = 85.0F
        colMkPersen.HeaderText = "Partisipasi (%)"
        colMkPersen.MinimumWidth = 85
        colMkPersen.Name = "colMkPersen"
        colMkPersen.ReadOnly = True
        colMkPersen.Width = 125
        ' 
        ' colMkSkor
        ' 
        colMkSkor.FillWeight = 85.0F
        colMkSkor.HeaderText = "Skor (1-5)"
        colMkSkor.MinimumWidth = 85
        colMkSkor.Name = "colMkSkor"
        colMkSkor.ReadOnly = True
        colMkSkor.Width = 125
        ' 
        ' colMkStatus
        ' 
        colMkStatus.FillWeight = 155.0F
        colMkStatus.HeaderText = "Status Evaluasi"
        colMkStatus.MinimumWidth = 155
        colMkStatus.Name = "colMkStatus"
        colMkStatus.ReadOnly = True
        colMkStatus.Width = 160
        ' 
        ' colMkRincian
        ' 
        colMkRincian.ActiveLinkColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        colMkRincian.FillWeight = 90.0F
        colMkRincian.HeaderText = "Rincian Butir"
        colMkRincian.LinkBehavior = LinkBehavior.HoverUnderline
        colMkRincian.LinkColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        colMkRincian.MinimumWidth = 95
        colMkRincian.Name = "colMkRincian"
        colMkRincian.ReadOnly = True
        colMkRincian.TrackVisitedState = False
        colMkRincian.VisitedLinkColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        colMkRincian.Width = 110
        ' 
        ' pnlMkHeader
        ' 
        pnlMkHeader.BackColor = Color.White
        pnlMkHeader.Controls.Add(btnMkRincianButir)
        pnlMkHeader.Controls.Add(lblMkViewTitle)
        pnlMkHeader.Controls.Add(lblMkViewSub)
        pnlMkHeader.Dock = DockStyle.Top
        pnlMkHeader.Location = New Point(0, 16)
        pnlMkHeader.Name = "pnlMkHeader"
        pnlMkHeader.Padding = New Padding(20, 16, 20, 16)
        pnlMkHeader.Size = New Size(1129, 80)
        pnlMkHeader.TabIndex = 0
        ' 
        ' btnMkRincianButir
        ' 
        btnMkRincianButir.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMkRincianButir.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnMkRincianButir.Cursor = Cursors.Hand
        btnMkRincianButir.FlatAppearance.BorderSize = 0
        btnMkRincianButir.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnMkRincianButir.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(64), CByte(105), CByte(93))
        btnMkRincianButir.FlatStyle = FlatStyle.Flat
        btnMkRincianButir.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnMkRincianButir.ForeColor = Color.White
        btnMkRincianButir.Location = New Point(909, 21)
        btnMkRincianButir.Name = "btnMkRincianButir"
        btnMkRincianButir.Size = New Size(200, 38)
        btnMkRincianButir.TabIndex = 2
        btnMkRincianButir.Text = "Rincian Nilai per Butir"
        btnMkRincianButir.UseVisualStyleBackColor = False
        ' 
        ' lblMkViewTitle
        ' 
        lblMkViewTitle.AutoSize = True
        lblMkViewTitle.Font = New Font("Segoe UI Semibold", 11.5F, FontStyle.Bold)
        lblMkViewTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblMkViewTitle.Location = New Point(20, 16)
        lblMkViewTitle.Name = "lblMkViewTitle"
        lblMkViewTitle.Size = New Size(444, 28)
        lblMkViewTitle.TabIndex = 0
        lblMkViewTitle.Text = "Daftar Mata Kuliah yang Anda Ajar Semester Ini"
        ' 
        ' lblMkViewSub
        ' 
        lblMkViewSub.AutoSize = True
        lblMkViewSub.Font = New Font("Segoe UI", 9.0F)
        lblMkViewSub.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblMkViewSub.Location = New Point(22, 46)
        lblMkViewSub.Name = "lblMkViewSub"
        lblMkViewSub.Size = New Size(665, 20)
        lblMkViewSub.TabIndex = 1
        lblMkViewSub.Text = "Klik baris mata kuliah untuk melihat statistik detail, atau klik Lihat Butir untuk rincian per pertanyaan"
        ' 
        ' pnlState
        ' 
        pnlState.BackColor = Color.White
        pnlState.Controls.Add(btnRetry)
        pnlState.Controls.Add(lblStateMessage)
        pnlState.Dock = DockStyle.Fill
        pnlState.Location = New Point(32, 174)
        pnlState.Name = "pnlState"
        pnlState.Padding = New Padding(40)
        pnlState.Size = New Size(1129, 762)
        pnlState.TabIndex = 4
        pnlState.Visible = False
        ' 
        ' btnRetry
        ' 
        btnRetry.Anchor = AnchorStyles.Top
        btnRetry.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnRetry.Cursor = Cursors.Hand
        btnRetry.FlatAppearance.BorderSize = 0
        btnRetry.FlatStyle = FlatStyle.Flat
        btnRetry.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        btnRetry.ForeColor = Color.White
        btnRetry.Location = New Point(489, 220)
        btnRetry.Name = "btnRetry"
        btnRetry.Size = New Size(150, 44)
        btnRetry.TabIndex = 1
        btnRetry.Text = "Coba Lagi"
        btnRetry.UseVisualStyleBackColor = False
        btnRetry.Visible = False
        ' 
        ' lblStateMessage
        ' 
        lblStateMessage.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblStateMessage.Font = New Font("Segoe UI", 11.0F)
        lblStateMessage.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblStateMessage.Location = New Point(40, 120)
        lblStateMessage.Name = "lblStateMessage"
        lblStateMessage.Size = New Size(1049, 80)
        lblStateMessage.TabIndex = 0
        lblStateMessage.Text = "Memuat data statistik..."
        lblStateMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlFilterCard
        ' 
        pnlFilterCard.BackColor = Color.White
        pnlFilterCard.Controls.Add(tblDosenFilter)
        pnlFilterCard.Dock = DockStyle.Top
        pnlFilterCard.Location = New Point(32, 88)
        pnlFilterCard.Name = "pnlFilterCard"
        pnlFilterCard.Padding = New Padding(18, 12, 18, 12)
        pnlFilterCard.Size = New Size(1129, 86)
        pnlFilterCard.TabIndex = 1
        ' 
        ' tblDosenFilter
        ' 
        tblDosenFilter.ColumnCount = 4
        tblDosenFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.0F))
        tblDosenFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F))
        tblDosenFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        tblDosenFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.0F))
        tblDosenFilter.Controls.Add(lblFilterPeriode, 0, 0)
        tblDosenFilter.Controls.Add(lblFilterLabel, 1, 0)
        tblDosenFilter.Controls.Add(lblFilterKelas, 2, 0)
        tblDosenFilter.Controls.Add(cmbPeriode, 0, 1)
        tblDosenFilter.Controls.Add(cmbMataKuliah, 1, 1)
        tblDosenFilter.Controls.Add(cmbKelas, 2, 1)
        tblDosenFilter.Controls.Add(btnRefresh, 3, 1)
        tblDosenFilter.Dock = DockStyle.Fill
        tblDosenFilter.Location = New Point(18, 12)
        tblDosenFilter.Margin = New Padding(0)
        tblDosenFilter.Name = "tblDosenFilter"
        tblDosenFilter.RowCount = 2
        tblDosenFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 38.0F))
        tblDosenFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 62.0F))
        tblDosenFilter.Size = New Size(1093, 62)
        tblDosenFilter.TabIndex = 0
        ' 
        ' lblFilterPeriode
        ' 
        lblFilterPeriode.Dock = DockStyle.Fill
        lblFilterPeriode.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblFilterPeriode.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblFilterPeriode.Location = New Point(2, 0)
        lblFilterPeriode.Margin = New Padding(2, 0, 14, 2)
        lblFilterPeriode.Name = "lblFilterPeriode"
        lblFilterPeriode.Size = New Size(290, 21)
        lblFilterPeriode.TabIndex = 0
        lblFilterPeriode.Text = "Tahun Ajaran / Semester"
        lblFilterPeriode.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblFilterLabel
        ' 
        lblFilterLabel.Dock = DockStyle.Fill
        lblFilterLabel.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblFilterLabel.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblFilterLabel.Location = New Point(308, 0)
        lblFilterLabel.Margin = New Padding(2, 0, 14, 2)
        lblFilterLabel.Name = "lblFilterLabel"
        lblFilterLabel.Size = New Size(399, 21)
        lblFilterLabel.TabIndex = 2
        lblFilterLabel.Text = "Mata Kuliah"
        lblFilterLabel.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblFilterKelas
        ' 
        lblFilterKelas.Dock = DockStyle.Fill
        lblFilterKelas.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblFilterKelas.ForeColor = Color.FromArgb(CByte(73), CByte(80), CByte(87))
        lblFilterKelas.Location = New Point(723, 0)
        lblFilterKelas.Margin = New Padding(2, 0, 14, 2)
        lblFilterKelas.Name = "lblFilterKelas"
        lblFilterKelas.Size = New Size(202, 21)
        lblFilterKelas.TabIndex = 4
        lblFilterKelas.Text = "Kelas"
        lblFilterKelas.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' cmbPeriode
        ' 
        cmbPeriode.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbPeriode.Cursor = Cursors.Hand
        cmbPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriode.Font = New Font("Segoe UI", 10.0F)
        cmbPeriode.FormattingEnabled = True
        cmbPeriode.Location = New Point(0, 28)
        cmbPeriode.Margin = New Padding(0, 2, 14, 0)
        cmbPeriode.Name = "cmbPeriode"
        cmbPeriode.Size = New Size(292, 31)
        cmbPeriode.TabIndex = 1
        ' 
        ' cmbMataKuliah
        ' 
        cmbMataKuliah.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbMataKuliah.Cursor = Cursors.Hand
        cmbMataKuliah.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMataKuliah.Font = New Font("Segoe UI", 10.0F)
        cmbMataKuliah.FormattingEnabled = True
        cmbMataKuliah.Location = New Point(306, 28)
        cmbMataKuliah.Margin = New Padding(0, 2, 14, 0)
        cmbMataKuliah.Name = "cmbMataKuliah"
        cmbMataKuliah.Size = New Size(401, 31)
        cmbMataKuliah.TabIndex = 3
        ' 
        ' cmbKelas
        ' 
        cmbKelas.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKelas.Cursor = Cursors.Hand
        cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKelas.Font = New Font("Segoe UI", 10.0F)
        cmbKelas.FormattingEnabled = True
        cmbKelas.Location = New Point(721, 28)
        cmbKelas.Margin = New Padding(0, 2, 14, 0)
        cmbKelas.Name = "cmbKelas"
        cmbKelas.Size = New Size(204, 31)
        cmbKelas.TabIndex = 5
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        btnRefresh.BackColor = Color.FromArgb(CByte(46), CByte(82), CByte(72))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(64), CByte(105), CByte(93))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(939, 26)
        btnRefresh.Margin = New Padding(0, 1, 0, 1)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(154, 33)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "Muat ulang"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' pnlTopBar
        ' 
        pnlTopBar.Controls.Add(lblLastUpdated)
        pnlTopBar.Controls.Add(lblHeaderTitle)
        pnlTopBar.Controls.Add(lblHeaderSubtitle)
        pnlTopBar.Dock = DockStyle.Top
        pnlTopBar.Location = New Point(32, 24)
        pnlTopBar.Name = "pnlTopBar"
        pnlTopBar.Size = New Size(1129, 64)
        pnlTopBar.TabIndex = 0
        ' 
        ' lblLastUpdated
        ' 
        lblLastUpdated.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblLastUpdated.Font = New Font("Segoe UI", 8.5F)
        lblLastUpdated.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblLastUpdated.Location = New Point(869, 8)
        lblLastUpdated.Name = "lblLastUpdated"
        lblLastUpdated.Size = New Size(260, 24)
        lblLastUpdated.TabIndex = 2
        lblLastUpdated.Text = "Diperbarui: -"
        lblLastUpdated.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblHeaderTitle
        ' 
        lblHeaderTitle.AutoSize = True
        lblHeaderTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblHeaderTitle.ForeColor = Color.FromArgb(CByte(30), CByte(59), CByte(51))
        lblHeaderTitle.Location = New Point(0, 0)
        lblHeaderTitle.Name = "lblHeaderTitle"
        lblHeaderTitle.Size = New Size(497, 37)
        lblHeaderTitle.TabIndex = 0
        lblHeaderTitle.Text = "Statistik Hasil Evaluasi Dosen (EDOM)"
        ' 
        ' lblHeaderSubtitle
        ' 
        lblHeaderSubtitle.AutoSize = True
        lblHeaderSubtitle.Font = New Font("Segoe UI", 9.5F)
        lblHeaderSubtitle.ForeColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        lblHeaderSubtitle.Location = New Point(2, 38)
        lblHeaderSubtitle.Name = "lblHeaderSubtitle"
        lblHeaderSubtitle.Size = New Size(561, 21)
        lblHeaderSubtitle.TabIndex = 1
        lblHeaderSubtitle.Text = "Rekapitulasi partisipasi dan evaluasi pembelajaran oleh mahasiswa semester ini"
        ' 
        ' dashboard_dosen
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(248), CByte(243))
        ClientSize = New Size(1467, 960)
        Controls.Add(pnlMainContent)
        Controls.Add(sidebar)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1100, 750)
        Name = "dashboard_dosen"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EDOM - Dashboard Dosen"
        sidebar.ResumeLayout(False)
        sidebar.PerformLayout()
        pnlMainContent.ResumeLayout(False)
        pnlStatistikView.ResumeLayout(False)
        pnlFeedbackSection.ResumeLayout(False)
        pnlFeedbackSection.PerformLayout()
        CType(dgvFeedback, ComponentModel.ISupportInitialize).EndInit()
        pnlFuzzyChartCard.ResumeLayout(False)
        pnlFuzzyChartCard.PerformLayout()
        pnlScoreCard.ResumeLayout(False)
        pnlScoreCard.PerformLayout()
        pnlAspects.ResumeLayout(False)
        pnlAspects.PerformLayout()
        pnlPedVal.ResumeLayout(False)
        pnlPedVal.PerformLayout()
        pnlProfVal.ResumeLayout(False)
        pnlProfVal.PerformLayout()
        pnlKepVal.ResumeLayout(False)
        pnlKepVal.PerformLayout()
        pnlSosVal.ResumeLayout(False)
        pnlSosVal.PerformLayout()
        tblMetricCards.ResumeLayout(False)
        cardTotal.ResumeLayout(False)
        cardTotal.PerformLayout()
        cardSudah.ResumeLayout(False)
        cardSudah.PerformLayout()
        cardBelum.ResumeLayout(False)
        cardBelum.PerformLayout()
        cardPersen.ResumeLayout(False)
        cardPersen.PerformLayout()
        pnlMataKuliahView.ResumeLayout(False)
        CType(dgvMataKuliahDiajar, ComponentModel.ISupportInitialize).EndInit()
        pnlMkHeader.ResumeLayout(False)
        pnlMkHeader.PerformLayout()
        pnlState.ResumeLayout(False)
        pnlFilterCard.ResumeLayout(False)
        tblDosenFilter.ResumeLayout(False)
        pnlTopBar.ResumeLayout(False)
        pnlTopBar.PerformLayout()
        ResumeLayout(False)

    End Sub

End Class
