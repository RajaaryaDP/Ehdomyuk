Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class dashboard_dosen

    Private ReadOnly ActiveMenuColor As Color = Color.FromArgb(114, 142, 109)
    Private ReadOnly InactiveMenuColor As Color = Color.FromArgb(46, 82, 72)
    Private ReadOnly LowProgressColor As Color = Color.FromArgb(176, 42, 55)
    Private ReadOnly BoldGridFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Private ReadOnly MetricToolTip As New ToolTip()

    Public Property Username As String
    Public Property LoginForm As Form1

    Private currentDosen As DosenItem
    Private currentMataKuliahList As New List(Of MataKuliahItem)
    Private loggingOut As Boolean
    Private loadingData As Boolean
    Private reloadPending As Boolean
    Private isFiltering As Boolean
    Private initializingPeriode As Boolean
    Private checkingUpdates As Boolean
    Private kelasAutoSelected As Boolean
    Private lastEdomFingerprint As String = ""
    Private WithEvents tmrAutoRefresh As New Timer()

    Public Sub New()
        InitializeComponent()

        StyleGrid(dgvFeedback)
        dgvFeedback.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        colFSaran.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvFeedback.DefaultCellStyle.Padding = New Padding(10, 9, 8, 9)
        StyleGrid(dgvMataKuliahDiajar)
        colMkRincian.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colMkRincian.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        tmrAutoRefresh.Interval = 5000

        initializingPeriode = True
        For Each p In DatabaseHelper.DaftarPeriodeSemester
            cmbPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
        Next
        If cmbPeriode.Items.Count > 0 Then
            cmbPeriode.SelectedIndex = 0
        End If
        initializingPeriode = False

        PositionAspectScales()

        Const targetTip As String =
            "Akumulasi target pengisian evaluasi dari seluruh mata kuliah/kelas pada cakupan aktif (bukan jumlah kepala mahasiswa unik jika mengajar lebih dari 1 MK di kelas yang sama)."
        MetricToolTip.SetToolTip(cardTotal, targetTip)
        MetricToolTip.SetToolTip(lblTotalTitle, targetTip)
        MetricToolTip.SetToolTip(lblTotalSub, targetTip)

        Const fuzzyTip As String =
            "Indeks Kinerja Dosen dihitung dengan Fuzzy Tsukamoto skala 0-100 (> 75 Baik, 50-75 Cukup, < 50 Kurang)."
        MetricToolTip.SetToolTip(lblScoreCardTitle, fuzzyTip)
        MetricToolTip.SetToolTip(lblPredikatBadge, fuzzyTip)

        Const aspekTip As String =
            "Rata-rata skor kompetensi pada skala 1.00 - 5.00 (>= 4.00 Baik, 3.00-3.99 Cukup, < 3.00 Kurang)."
        MetricToolTip.SetToolTip(pnlAspects, aspekTip)
    End Sub

    Private Sub PositionAspectScales()
        Dim pairs As (Val As Label, Scale As Label)() = {
            (lblPedagogikVal, lblPedagogikScale),
            (lblProfesionalVal, lblProfesionalScale),
            (lblKepribadianVal, lblKepribadianScale),
            (lblSosialVal, lblSosialScale)
        }
        For Each pair In pairs
            pair.Scale.Left = pair.Val.Right - 3
            pair.Scale.Top = Math.Max(0, pair.Val.Bottom - pair.Scale.Height - 4)
        Next
    End Sub

    Private Function SelectedPeriode() As String
        Dim opt = TryCast(cmbPeriode.SelectedItem, PeriodeOption)
        Return If(opt IsNot Nothing, opt.Kode, DatabaseHelper.PeriodeGanjilDefault)
    End Function

    Private Async Sub dashboard_dosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrWhiteSpace(Username) Then
            Username = "198410282019031005"
        End If

        Await LoadDashboardAsync()
    End Sub

    ' ---------- Inisialisasi & Pengambilan Data ----------

    Private Async Function LoadDashboardAsync() As Task
        ShowState("Memuat data profil dosen dan daftar mata kuliah...", showRetry:=False)

        Try
            ' 1. Ambil data profil dosen berdasarkan akun login
            currentDosen = Await Task.Run(Function() DatabaseHelper.GetDosenByUsername(Username))

            If currentDosen Is Nothing Then
                ShowState("Profil dosen tidak ditemukan. Pastikan akun terdaftar di sistem.", showRetry:=True)
                Return
            End If

            lblDosenName.Text = currentDosen.Nama
            lblDosenNidn.Text = If(String.IsNullOrWhiteSpace(currentDosen.Nidn), "NIP: -", $"NIP: {currentDosen.Nidn}")

            ' 2. Ambil daftar mata kuliah yang diajar oleh dosen ini sesuai periode terpilih
            Dim periodeAktif As String = SelectedPeriode()
            currentMataKuliahList = Await Task.Run(Function() DatabaseHelper.GetMataKuliahByDosen(currentDosen.Id, periodeAktif))

            ' 3. Isi dropdown filter Mata Kuliah lalu Kelas
            PopulateFilters()

            ' 4. Ambil statistik hasil pengisian EDOM (default: semua mata kuliah & kelas)
            Await LoadStatistikAsync()
            tmrAutoRefresh.Start()

        Catch ex As Exception
            ShowState(DatabaseHelper.DescribeError(ex), showRetry:=True)
        End Try
    End Function

    ' ---------- Filter: Mata Kuliah -> Kelas ----------

    ' Dropdown Mata Kuliah berisi nama mata kuliah yang diajar (satu nama bisa ada di beberapa kelas).
    Private Sub PopulateFilters(Optional preserveMk As String = Nothing, Optional preserveKelas As String = Nothing)
        isFiltering = True
        cmbMataKuliah.Items.Clear()
        cmbMataKuliah.Items.Add(New FilterOption("", "Semua Mata Kuliah"))

        Dim daftarMk As List(Of String) = currentMataKuliahList _
            .Select(Function(mk) If(mk.Nama, "").Trim()) _
            .Where(Function(n) n.Length > 0) _
            .Distinct(StringComparer.OrdinalIgnoreCase) _
            .OrderBy(Function(n) n, StringComparer.OrdinalIgnoreCase) _
            .ToList()

        Dim targetIndex As Integer = 0
        For Each nama In daftarMk
            Dim idx As Integer = cmbMataKuliah.Items.Add(New FilterOption(nama, nama))
            If String.Equals(nama, preserveMk, StringComparison.OrdinalIgnoreCase) Then targetIndex = idx
        Next

        cmbMataKuliah.SelectedIndex = targetIndex
        PopulateKelas(preserveKelas)
        isFiltering = False
    End Sub

    ' Dropdown Kelas hanya menampilkan kelas tempat mata kuliah terpilih diajar.
    Private Sub PopulateKelas(Optional preserveKelas As String = Nothing)
        Dim sebelumnya As Boolean = isFiltering
        isFiltering = True

        Dim mkTerpilih As String = SelectedMataKuliah()
        cmbKelas.Items.Clear()
        cmbKelas.Items.Add(New FilterOption("", "Semua Kelas"))

        Dim daftarKelas As List(Of String) = currentMataKuliahList _
            .Where(Function(mk) mkTerpilih.Length = 0 OrElse
                                String.Equals(If(mk.Nama, "").Trim(), mkTerpilih, StringComparison.OrdinalIgnoreCase)) _
            .Select(Function(mk) If(mk.Kelas, "").Trim()) _
            .Where(Function(k) k.Length > 0 AndAlso k <> "-") _
            .Distinct(StringComparer.OrdinalIgnoreCase) _
            .OrderBy(Function(k) k, StringComparer.OrdinalIgnoreCase) _
            .ToList()

        Dim targetIndex As Integer = 0
        For Each k In daftarKelas
            Dim idx As Integer = cmbKelas.Items.Add(New FilterOption(k, k))
            If String.Equals(k, preserveKelas, StringComparison.OrdinalIgnoreCase) Then targetIndex = idx
        Next

        ' Kalau mata kuliah hanya diajar di satu kelas, kelasnya langsung dipilih secara otomatis.
        kelasAutoSelected = False
        If targetIndex = 0 AndAlso mkTerpilih.Length > 0 AndAlso daftarKelas.Count = 1 Then
            targetIndex = 1
            kelasAutoSelected = True
        End If

        cmbKelas.SelectedIndex = targetIndex
        cmbKelas.Enabled = daftarKelas.Count > 0
        isFiltering = sebelumnya
    End Sub

    Private Function SelectedMataKuliah() As String
        Dim opt = TryCast(cmbMataKuliah.SelectedItem, FilterOption)
        Return If(opt Is Nothing, "", opt.Value)
    End Function

    Private Function SelectedKelas() As String
        Dim opt = TryCast(cmbKelas.SelectedItem, FilterOption)
        Return If(opt Is Nothing, "", opt.Value)
    End Function

    ' Teks cakupan filter untuk label kartu dan judul jendela rincian butir.
    Private Function DeskripsiCakupan() As String
        Dim mk As String = SelectedMataKuliah()
        Dim kelas As String = SelectedKelas()
        Dim periodeLabel As String = DatabaseHelper.LabelPeriode(SelectedPeriode())

        If mk.Length = 0 AndAlso kelas.Length = 0 Then Return $"Semua mata kuliah ({periodeLabel})"
        If mk.Length = 0 Then Return $"Semua mata kuliah di kelas {kelas} ({periodeLabel})"
        If kelas.Length = 0 Then Return $"{mk} - semua kelas ({periodeLabel})"
        Return $"{mk}, kelas {kelas} ({periodeLabel})"
    End Function

    Private Async Function LoadStatistikAsync() As Task
        If currentDosen Is Nothing Then Return

        ' Filter diganti saat data masih dimuat -> muat ulang sekali lagi setelah selesai.
        If loadingData Then
            reloadPending = True
            Return
        End If

        loadingData = True
        btnRefresh.Enabled = False

        Try
            Do
                reloadPending = False
                Dim mk As String = SelectedMataKuliah()
                Dim kelas As String = SelectedKelas()
                Dim periodeAktif As String = SelectedPeriode()
                Dim dosenId As Integer = currentDosen.Id

                Dim result = Await Task.Run(Function()
                                                Dim s = DatabaseHelper.GetStatistikEdomDosen(dosenId, kelas, mk, periodeAktif)
                                                Dim fp = DatabaseHelper.GetFingerprintEdomDosen(dosenId)
                                                Return (Stats:=s, Fingerprint:=fp)
                                            End Function)

                lastEdomFingerprint = result.Fingerprint
                RenderStatistik(result.Stats, mk.Length > 0 OrElse kelas.Length > 0)
                lblLastUpdated.Text = $"Diperbarui pukul {DateTime.Now:HH.mm.ss}"
                HideState()
            Loop While reloadPending
        Catch ex As Exception
            ShowState(DatabaseHelper.DescribeError(ex), showRetry:=True)
        Finally
            loadingData = False
            reloadPending = False
            btnRefresh.Enabled = True
        End Try
    End Function

    Private Sub RenderStatistik(stats As DosenEdomStatistik, adaFilter As Boolean)
        ' 1. Kartu Ringkasan Metrik Pengisian EDOM
        lblTotalMahasiswa.Text = stats.TotalMahasiswa.ToString()
        If stats.JumlahMahasiswaUnik > 0 AndAlso stats.JumlahMahasiswaUnik <> stats.TotalMahasiswa Then
            lblTotalSub.Text = $"Per MK ({stats.JumlahMahasiswaUnik} mhs unik)"
        Else
            lblTotalSub.Text = If(adaFilter, "Target pengisian sesuai filter", "Target pengisian per MK")
        End If
        lblSudahMengisi.Text = stats.SudahMengisi.ToString()
        lblBelumMengisi.Text = stats.BelumMengisi.ToString()
        lblPersentase.Text = $"{stats.Persentase:0.0}%"

        If stats.TotalMahasiswa > 0 AndAlso stats.Persentase < 50 Then
            lblPersentase.ForeColor = LowProgressColor
            lblPersenSub.Text = "Partisipasi rendah (< 50%)"
        Else
            lblPersentase.ForeColor = Color.FromArgb(46, 82, 72)
            lblPersenSub.Text = "Target partisipasi: >=75%"
        End If

        ' 2. Kartu Indeks Kinerja Dosen (Nilai Crisp & Kategori Fuzzy Tsukamoto dari edom.py)
        lblRataRataSkor.Text = If(stats.NilaiFuzzy > 0, stats.NilaiFuzzy.ToString("0.00"), "0.00")
        lblScoreScale.Left = lblRataRataSkor.Right + 4

        If stats.NilaiFuzzy > 0 Then
            lblPredikatBadge.Text = stats.PredikatFuzzy
            Select Case If(stats.PredikatFuzzy, "").Trim().ToLowerInvariant()
                Case "baik"
                    lblPredikatBadge.BackColor = Color.FromArgb(236, 241, 234)
                    lblPredikatBadge.ForeColor = Color.FromArgb(30, 59, 51)
                Case "cukup"
                    lblPredikatBadge.BackColor = Color.FromArgb(254, 243, 199)
                    lblPredikatBadge.ForeColor = Color.FromArgb(146, 64, 14)
                Case Else
                    lblPredikatBadge.BackColor = Color.FromArgb(254, 226, 226)
                    lblPredikatBadge.ForeColor = LowProgressColor
            End Select
        Else
            lblPredikatBadge.Text = "Belum Ada Nilai"
            lblPredikatBadge.BackColor = Color.FromArgb(241, 239, 232)
            lblPredikatBadge.ForeColor = Color.FromArgb(108, 117, 125)
        End If

        lblPedagogikVal.Text = stats.SkorPedagogik.ToString("0.00")
        lblProfesionalVal.Text = stats.SkorProfesional.ToString("0.00")
        lblKepribadianVal.Text = stats.SkorKepribadian.ToString("0.00")
        lblSosialVal.Text = stats.SkorSosial.ToString("0.00")
        PositionAspectScales()

        ' 2b. Grafik Fuzzy Tsukamoto (Fuzzifikasi Input & Output)
        fuzzyChart.SetData(stats.DetailFuzzy)
        If stats.DetailFuzzy IsNot Nothing AndAlso stats.DetailFuzzy.HasData Then
            lblFuzzySub.Text =
                $"Perhitungan Fuzzy Tsukamoto dari {stats.SudahMengisi} pengisian ({DeskripsiCakupan()})"
            lblFuzzyRulesSummary.Text =
                $"Ringkasan: {stats.DetailFuzzy.AturanAktif.Count}/81 aturan aktif  •  " &
                $"Σα = {stats.DetailFuzzy.TotalAlpha:0.000}  •  " &
                $"Σ(α·z) = {stats.DetailFuzzy.TotalAlphaZ:0.00}  •  " &
                $"Nilai Akhir Z = {stats.DetailFuzzy.NilaiZ:0.00} ({stats.DetailFuzzy.Predikat})"
        Else
            lblFuzzySub.Text = $"Belum ada nilai pengisian EDOM untuk menghitung Fuzzy Tsukamoto ({DeskripsiCakupan()})."
            lblFuzzyRulesSummary.Text = "Grafik akan otomatis menampilkan kurva fuzzifikasi input, output monoton, dan nilai defuzzifikasi Z setelah mahasiswa mengisi EDOM."
        End If

        ' 3. Tabel Detail Respon Pengisian & Feedback Mahasiswa (Kolom Kelas menggantikan Mahasiswa NIM)
        dgvFeedback.Rows.Clear()
        Dim noF As Integer = 1
        For Each item In stats.DaftarFeedback
            Dim rowIndex As Integer = dgvFeedback.Rows.Add(
                noF,
                item.MataKuliah,
                If(String.IsNullOrWhiteSpace(item.Kelas), "-", item.Kelas),
                item.DiisiPada.ToString("dd MMM yyyy, HH:mm"),
                item.NilaiRataRata.ToString("0.00"),
                If(String.IsNullOrWhiteSpace(item.Saran), "-", item.Saran)
            )
            dgvFeedback.Rows(rowIndex).Tag = item
            noF += 1
        Next
        dgvFeedback.ClearSelection()

        ' 4. Tabel Mata Kuliah yang Diajar (disaring sesuai filter Mata Kuliah & Kelas aktif)
        Dim filterMk As String = SelectedMataKuliah()
        Dim filterKelas As String = SelectedKelas()
        Dim mkTampil As List(Of DosenMkStatistik) = stats.PerMataKuliah.Where(
            Function(m) (filterKelas.Length = 0 OrElse String.Equals(m.Kelas, filterKelas, StringComparison.OrdinalIgnoreCase)) AndAlso
                        (filterMk.Length = 0 OrElse String.Equals(If(m.Nama, "").Trim(), filterMk, StringComparison.OrdinalIgnoreCase))
        ).ToList()

        dgvMataKuliahDiajar.Rows.Clear()
        Dim noMk As Integer = 1
        For Each mk In mkTampil
            Dim rowIndex As Integer = dgvMataKuliahDiajar.Rows.Add(
                noMk,
                mk.Nama,
                mk.Kelas,
                mk.TotalMahasiswa,
                mk.Sudah,
                mk.Belum,
                $"{mk.Persentase:0.0}%",
                If(mk.RataRataSkor > 0, mk.RataRataSkor.ToString("0.00"), "-"),
                mk.Status,
                If(mk.Sudah > 0, "Lihat Butir", "-")
            )
            Dim statusCell = dgvMataKuliahDiajar.Rows(rowIndex).Cells(colMkStatus.Index)
            Dim statusLower As String = If(mk.Status, "").Trim().ToLowerInvariant()
            If statusLower.StartsWith("baik") Then
                statusCell.Style.ForeColor = Color.FromArgb(30, 59, 51)
                statusCell.Style.Font = BoldGridFont
            ElseIf statusLower.StartsWith("cukup") Then
                statusCell.Style.ForeColor = Color.FromArgb(146, 64, 14)
                statusCell.Style.Font = BoldGridFont
            ElseIf statusLower.StartsWith("kurang") Then
                statusCell.Style.ForeColor = LowProgressColor
                statusCell.Style.Font = BoldGridFont
            Else
                statusCell.Style.ForeColor = Color.FromArgb(108, 117, 125)
            End If
            dgvMataKuliahDiajar.Rows(rowIndex).Tag = mk
            noMk += 1
        Next
        dgvMataKuliahDiajar.ClearSelection()
        dgvMataKuliahDiajar.Invalidate()

        ' Update status label jika tidak ada data pengisian / belum ada data pada semester terpilih
        If stats.PerMataKuliah.Count = 0 Then
            lblFeedbackSub.Text = $"Belum ada data perkuliahan atau evaluasi EDOM pada {DatabaseHelper.LabelPeriode(SelectedPeriode())}."
        ElseIf stats.DaftarFeedback.Count = 0 Then
            lblFeedbackSub.Text = "Belum ada mahasiswa yang mengisi EDOM untuk filter ini."
        Else
            lblFeedbackSub.Text = $"Menampilkan {stats.DaftarFeedback.Count} respon evaluasi mahasiswa ({DeskripsiCakupan()})."
        End If
    End Sub

    Private Sub dgvMataKuliahDiajar_Paint(sender As Object, e As PaintEventArgs) Handles dgvMataKuliahDiajar.Paint
        If dgvMataKuliahDiajar.Rows.Count > 0 OrElse loadingData Then Return

        Dim emptyMsg As String = If(
            currentMataKuliahList.Count > 0 AndAlso (SelectedMataKuliah().Length > 0 OrElse SelectedKelas().Length > 0),
            "Tidak ada mata kuliah yang sesuai dengan filter terpilih.",
            $"Belum ada data mata kuliah yang diampu pada {DatabaseHelper.LabelPeriode(SelectedPeriode())}.")
        Dim area As New Rectangle(
            16,
            dgvMataKuliahDiajar.ColumnHeadersHeight + 16,
            Math.Max(100, dgvMataKuliahDiajar.ClientSize.Width - 32),
            Math.Max(40, dgvMataKuliahDiajar.ClientSize.Height - dgvMataKuliahDiajar.ColumnHeadersHeight - 32))

        TextRenderer.DrawText(
            e.Graphics,
            emptyMsg,
            dgvMataKuliahDiajar.Font,
            area,
            Color.FromArgb(108, 117, 125),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
    End Sub

    ' ---------- Event Handlers: Dropdown List & Filter ----------

    Private Async Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriode.SelectedIndexChanged
        If initializingPeriode OrElse isFiltering Then Return

        If currentDosen IsNot Nothing Then
            Dim periodeAktif As String = SelectedPeriode()
            Try
                currentMataKuliahList = Await Task.Run(Function() DatabaseHelper.GetMataKuliahByDosen(currentDosen.Id, periodeAktif))
                PopulateFilters()
            Catch
            End Try
        End If

        Await LoadStatistikAsync()
    End Sub

    ' Ganti mata kuliah -> daftar kelas disesuaikan; kelas yang dipilih otomatis untuk MK 1-kelas
    ' tidak mengunci filter saat pengguna kembali ke "Semua Mata Kuliah".
    Private Async Sub cmbMataKuliah_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMataKuliah.SelectedIndexChanged
        If isFiltering Then Return

        Dim preserveKelas As String = If(kelasAutoSelected, Nothing, SelectedKelas())
        PopulateKelas(preserveKelas)
        Await LoadStatistikAsync()
    End Sub

    Private Async Sub cmbKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelas.SelectedIndexChanged
        If isFiltering Then Return
        kelasAutoSelected = False
        Await LoadStatistikAsync()
    End Sub

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If loadingData Then Return

        If currentDosen Is Nothing Then
            Await LoadDashboardAsync()
            Return
        End If

        Dim mkSebelumnya As String = SelectedMataKuliah()
        Dim kelasSebelumnya As String = SelectedKelas()
        Dim periodeAktif As String = SelectedPeriode()

        Try
            currentMataKuliahList = Await Task.Run(Function() DatabaseHelper.GetMataKuliahByDosen(currentDosen.Id, periodeAktif))
            PopulateFilters(mkSebelumnya, kelasSebelumnya)
        Catch
        End Try

        Await LoadStatistikAsync()
    End Sub

    Private Async Sub btnRetry_Click(sender As Object, e As EventArgs) Handles btnRetry.Click
        Await LoadDashboardAsync()
    End Sub

    ' Membuka rata-rata nilai setiap butir instrumen EDOM, mengikuti filter mata kuliah & kelas yang dipilih.
    Private Sub btnRincianButir_Click(sender As Object, e As EventArgs) Handles btnMkRincianButir.Click
        If currentDosen Is Nothing Then Return

        Dim mk As String = SelectedMataKuliah()
        Dim kelas As String = SelectedKelas()
        Dim periodeAktif As String = SelectedPeriode()

        Using dlg As New FormRincianButir(currentDosen, kelas, mk, DeskripsiCakupan(), periodeAktif)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    ' ---------- Navigasi Menu Sidebar ----------

    Private Sub btnMenuStatistik_Click(sender As Object, e As EventArgs) Handles btnMenuStatistik.Click
        SwitchSection(isStatistik:=True)
    End Sub

    Private Sub btnMenuMataKuliah_Click(sender As Object, e As EventArgs) Handles btnMenuMataKuliah.Click
        SwitchSection(isStatistik:=False)
    End Sub

    Private Sub SwitchSection(isStatistik As Boolean)
        btnMenuStatistik.BackColor = If(isStatistik, ActiveMenuColor, InactiveMenuColor)
        btnMenuMataKuliah.BackColor = If(Not isStatistik, ActiveMenuColor, InactiveMenuColor)

        pnlStatistikView.Visible = isStatistik
        pnlMataKuliahView.Visible = Not isStatistik

        If isStatistik Then
            lblHeaderTitle.Text = "Statistik Hasil Evaluasi Dosen (EDOM)"
            lblHeaderSubtitle.Text = "Rekapitulasi partisipasi dan evaluasi pembelajaran oleh mahasiswa semester ini"
        Else
            lblHeaderTitle.Text = "Menu Mata Kuliah yang Diajar"
            lblHeaderSubtitle.Text = "Daftar mata kuliah yang Anda ampu dan status evaluasi EDOM masing-masing kelas"
        End If
    End Sub

    ' Klik baris di tabel mata kuliah -> jika kolom Rincian Butir diklik, langsung buka rincian per butir kelas tersebut;
    ' selain itu filter otomatis diisi mata kuliah & kelas baris tersebut lalu buka tab Statistik.
    Private Async Sub dgvMataKuliahDiajar_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMataKuliahDiajar.CellClick
        If e.RowIndex < 0 OrElse loadingData OrElse currentDosen Is Nothing Then Return

        Dim mk = TryCast(dgvMataKuliahDiajar.Rows(e.RowIndex).Tag, DosenMkStatistik)
        If mk Is Nothing Then Return

        If e.ColumnIndex = colMkRincian.Index AndAlso mk.Sudah > 0 Then
            Dim namaMk As String = If(mk.Nama, "").Trim()
            Dim periodeAktif As String = SelectedPeriode()
            Dim cakupanMk As String = $"{namaMk}, kelas {mk.Kelas} ({DatabaseHelper.LabelPeriode(periodeAktif)})"
            Using dlg As New FormRincianButir(currentDosen, mk.Kelas, namaMk, cakupanMk, periodeAktif)
                dlg.ShowDialog(Me)
            End Using
            Return
        End If

        PopulateFilters(If(mk.Nama, "").Trim(), mk.Kelas)
        SwitchSection(isStatistik:=True)
        Await LoadStatistikAsync()
    End Sub

    Private Sub dgvFeedback_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFeedback.CellClick
        If e.RowIndex < 0 Then Return

        Dim item = TryCast(dgvFeedback.Rows(e.RowIndex).Tag, EdomFeedbackItem)
        If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.Saran) Then Return

        MessageBox.Show(
            $"Mata Kuliah : {item.MataKuliah}{Environment.NewLine}" &
            $"Kelas        : {If(String.IsNullOrWhiteSpace(item.Kelas), "-", item.Kelas)}{Environment.NewLine}" &
            $"Rata-rata    : {item.NilaiRataRata:0.00}{Environment.NewLine}" &
            $"Waktu        : {item.DiisiPada:dd MMM yyyy, HH:mm}{Environment.NewLine}{Environment.NewLine}" &
            $"Masukan Mahasiswa:{Environment.NewLine}{item.Saran}",
            "Detail Masukan Mahasiswa",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    ' ---------- UI States & Styling ----------

    Private Sub ShowState(message As String, showRetry As Boolean)
        lblStateMessage.Text = message
        btnRetry.Visible = showRetry
        pnlStatistikView.Visible = False
        pnlMataKuliahView.Visible = False
        pnlState.Visible = True
    End Sub

    Private Sub HideState()
        pnlState.Visible = False
        pnlStatistikView.Visible = (btnMenuStatistik.BackColor = ActiveMenuColor)
        pnlMataKuliahView.Visible = (btnMenuMataKuliah.BackColor = ActiveMenuColor)
    End Sub

    Friend Shared Sub StyleGrid(grid As DataGridView)
        Dim ink As Color = Color.FromArgb(33, 37, 41)

        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Color.White
        grid.BorderStyle = BorderStyle.None
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.GridColor = Color.FromArgb(230, 228, 222)
        grid.MultiSelect = False
        grid.ReadOnly = True
        grid.RowHeadersVisible = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.RowTemplate.Height = 40

        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.ColumnHeadersHeight = 42
        With grid.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(241, 239, 232)
            .ForeColor = ink
            .SelectionBackColor = Color.FromArgb(241, 239, 232)
            .SelectionForeColor = ink
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .Padding = New Padding(10, 0, 0, 0)
        End With

        With grid.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = ink
            .SelectionBackColor = Color.FromArgb(236, 241, 234)
            .SelectionForeColor = ink
            .Font = New Font("Segoe UI", 9.5F)
            .Padding = New Padding(10, 0, 0, 0)
        End With
    End Sub

    ' ---------- Logout & Window LifeCycle ----------

    Private Async Sub tmrAutoRefresh_Tick(sender As Object, e As EventArgs) Handles tmrAutoRefresh.Tick
        If Not Visible OrElse IsDisposed OrElse loggingOut OrElse currentDosen Is Nothing OrElse loadingData OrElse checkingUpdates OrElse pnlState.Visible Then
            Return
        End If

        checkingUpdates = True
        Try
            Dim dosenId As Integer = currentDosen.Id
            Dim latestFp As String = Await Task.Run(Function() DatabaseHelper.GetFingerprintEdomDosen(dosenId))

            If IsDisposed OrElse loggingOut Then Return
            If Not String.IsNullOrEmpty(latestFp) AndAlso Not String.Equals(latestFp, lastEdomFingerprint, StringComparison.Ordinal) Then
                Dim mkSebelumnya As String = SelectedMataKuliah()
                Dim kelasSebelumnya As String = SelectedKelas()
                Dim periodeAktif As String = SelectedPeriode()
                currentMataKuliahList = Await Task.Run(Function() DatabaseHelper.GetMataKuliahByDosen(dosenId, periodeAktif))
                If Not IsDisposed Then
                    PopulateFilters(mkSebelumnya, kelasSebelumnya)
                    Await LoadStatistikAsync()
                End If
            End If
        Catch
            ' Abaikan error sementara saat pengecekan otomatis di latar belakang.
        Finally
            checkingUpdates = False
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar?",
            "Konfirmasi Keluar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If result <> DialogResult.Yes Then Return

        loggingOut = True

        If LoginForm IsNot Nothing Then
            LoginForm.PrepareForLogout()
            LoginForm.Show()
        End If

        Close()
    End Sub

    Private Sub dashboard_dosen_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        tmrAutoRefresh.Stop()
        tmrAutoRefresh.Dispose()
        MetricToolTip.Dispose()
        BoldGridFont.Dispose()
        If Not loggingOut Then
            Application.Exit()
        End If
    End Sub

End Class

' Item dropdown filter: Value kosong = "Semua".
Public Class FilterOption
    Public ReadOnly Property Value As String
    Public ReadOnly Property DisplayText As String

    Public Sub New(value As String, displayText As String)
        Me.Value = If(value, "")
        Me.DisplayText = displayText
    End Sub

    Public Overrides Function ToString() As String
        Return DisplayText
    End Function
End Class