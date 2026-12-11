Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class AdminDashboard

    Private ReadOnly ActiveMenuColor As Color = Color.FromArgb(114, 142, 109)
    Private ReadOnly InactiveMenuColor As Color = Color.FromArgb(46, 82, 72)
    Private ReadOnly LowProgressColor As Color = Color.FromArgb(176, 42, 55)

    Public Property Username As String
    Public Property LoginForm As Form1

    Private loggingOut As Boolean
    Private loadingProgres As Boolean
    Private loadingRekap As Boolean
    Private loadingAkun As Boolean
    Private initializingProgresFilter As Boolean
    Private currentRingkasanProgres As RingkasanProgres
    Private currentRekapSkor As New List(Of RekapSkorDosenItem)
    Private allAkunList As New List(Of AkunAdminItem)
    Private populatingGrids As Boolean
    Private updatingKelolaLayout As Boolean
    Private updatingAkunForm As Boolean
    Private sanitizingPertanyaanText As Boolean
    Private selectedDosenId As Integer?
    Private selectedMkId As Integer?
    Private selectedAkun As AkunAdminItem
    Private selectedPertanyaan As PertanyaanAdminItem
    Private allKelolaDosen As New List(Of DosenItem)
    Private allKelolaMk As New List(Of MataKuliahItem)
    Private ReadOnly MutedColor As Color = Color.FromArgb(108, 117, 125)
    Private ReadOnly SuccessColor As Color = Color.FromArgb(25, 135, 84)
    Private ReadOnly WarningPredikatColor As Color = Color.FromArgb(146, 64, 14)
    Private ReadOnly PrimaryButtonColor As Color = Color.FromArgb(30, 59, 51)
    Private ReadOnly DisabledButtonColor As Color = Color.FromArgb(172, 184, 178)
    Private ReadOnly BoldGridFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Private ReadOnly LinkGridFont As New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Underline)
    Private ReadOnly KelasHintToolTip As New ToolTip()

    Public Sub New()
        InitializeComponent()

        StyleGrid(dgvProgres)
        StyleGrid(dgvRekapSkor)
        StyleGrid(dgvDosen)
        StyleGrid(dgvMk)
        StyleGrid(dgvAkun)
        StyleGrid(dgvPertanyaan)

        colARole.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colARole.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        For Each col As DataGridViewColumn In dgvRekapSkor.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        For Each col As DataGridViewColumn In New DataGridViewColumn() {
            colRNo, colRProdi, colRKelas, colRResponden,
            colRPed, colRProf, colRKep, colRSos, colRFuzzyZ, colRPredikat, colRAksi
        }
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.DefaultCellStyle.Padding = New Padding(4, 0, 4, 0)
            col.HeaderCell.Style.Padding = New Padding(4, 0, 4, 0)
        Next
        dgvRekapSkor.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)

        ' Teks pertanyaan bisa panjang, jadi baris tabel dibuat menyesuaikan tinggi teks.
        ' Sorting kolom dinonaktifkan agar urutan nomor instrumen (1..N aktif diikuti nonaktif) selalu konsisten.
        For Each col As DataGridViewColumn In dgvPertanyaan.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        colQTeks.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvPertanyaan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvPertanyaan.DefaultCellStyle.Padding = New Padding(10, 8, 6, 8)

        initializingProgresFilter = True
        For Each p In DatabaseHelper.DaftarPeriodeSemester
            cmbFilterPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
            cmbKelolaPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
            cmbRekapPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
        Next
        If cmbFilterPeriode.Items.Count > 0 Then
            cmbFilterPeriode.SelectedIndex = 0
            cmbKelolaPeriode.SelectedIndex = 0
            cmbRekapPeriode.SelectedIndex = 0
        End If

        cmbFilterProdi.Items.Add("Semua Prodi")
        cmbCariMkProdi.Items.Add("Semua Prodi")
        cmbRekapProdi.Items.Add("Semua Prodi")
        For Each prodi As String In DatabaseHelper.DaftarProdi
            cmbFilterProdi.Items.Add(prodi)
            cmbCariMkProdi.Items.Add(prodi)
            cmbRekapProdi.Items.Add(prodi)
        Next
        cmbFilterProdi.SelectedIndex = 0
        cmbCariMkProdi.SelectedIndex = 0
        cmbRekapProdi.SelectedIndex = 0

        cmbRekapPredikat.Items.AddRange(New Object() {
            "Semua Predikat",
            "Baik",
            "Cukup",
            "Kurang",
            "Belum Ada Nilai"
        })
        cmbRekapPredikat.SelectedIndex = 0

        cmbFilterRoleAkun.Items.AddRange(New Object() {
            New RoleOption("", "Semua Role"),
            New RoleOption(DatabaseHelper.RoleAdmin, "Admin"),
            New RoleOption(DatabaseHelper.RoleDosen, "Dosen"),
            New RoleOption(DatabaseHelper.RoleMahasiswa, "Mahasiswa")
        })
        cmbFilterRoleAkun.SelectedIndex = 0

        cmbAkunRole.Items.AddRange(New Object() {
            New RoleOption(DatabaseHelper.RoleMahasiswa, "Mahasiswa"),
            New RoleOption(DatabaseHelper.RoleDosen, "Dosen"),
            New RoleOption(DatabaseHelper.RoleAdmin, "Admin")
        })
        cmbAkunRole.SelectedIndex = 0
        initializingProgresFilter = False

        For Each kode As String In DatabaseHelper.DaftarKompetensi
            cmbPKompetensi.Items.Add(New KompetensiOption(kode))
        Next

        Const kelasHint As String =
            "Pilih dari daftar atau ketik dengan awalan prodi (TI, TMD, TMJ, RKS), mis. TI 3C, TMD 1A, atau TI-CCIT 1A."
        KelasHintToolTip.SetToolTip(cmbMkKelas, kelasHint)
        KelasHintToolTip.SetToolTip(cmbAkunKelas, kelasHint)
    End Sub

    Private Function SelectedPeriode() As String
        Dim opt = TryCast(cmbFilterPeriode.SelectedItem, PeriodeOption)
        Return If(opt IsNot Nothing, opt.Kode, DatabaseHelper.PeriodeGanjilDefault)
    End Function

    Private Sub SyncPeriodeDropdowns(source As ComboBox)
        Dim chosen = TryCast(source.SelectedItem, PeriodeOption)
        If chosen Is Nothing Then Return

        Dim targets As ComboBox() = {cmbFilterPeriode, cmbKelolaPeriode, cmbRekapPeriode}
        initializingProgresFilter = True
        For Each target As ComboBox In targets
            If target Is source Then Continue For
            For i As Integer = 0 To target.Items.Count - 1
                Dim opt = TryCast(target.Items(i), PeriodeOption)
                If opt IsNot Nothing AndAlso String.Equals(opt.Kode, chosen.Kode, StringComparison.OrdinalIgnoreCase) Then
                    target.SelectedIndex = i
                    Exit For
                End If
            Next
        Next
        initializingProgresFilter = False
    End Sub

    Private Async Sub AdminDashboard_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Dim wa As Rectangle = Screen.FromControl(Me).WorkingArea
        Dim targetW As Integer = Math.Min(Width, wa.Width - 16)
        Dim targetH As Integer = Math.Min(Height, wa.Height - 16)
        If targetW > 0 AndAlso targetH > 0 AndAlso (targetW < Width OrElse targetH < Height) Then
            Size = New Size(targetW, targetH)
            Location = New Point(
                wa.Left + Math.Max(0, (wa.Width - Width) \ 2),
                wa.Top + Math.Max(0, (wa.Height - Height) \ 2))
        End If

        lblRole.Text = If(String.IsNullOrWhiteSpace(Username), "Admin", $"Admin: {Username}")

        ' Kontrol Dock = Fill di dalam Panel AutoScroll tidak memicu scrollbar horizontal saat lebih
        ' lebar dari layar (960x600). Lepas Dock pada tblKelola dan atur ukurannya mengikuti panel.
        tblKelola.Dock = DockStyle.None
        tblKelola.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        UpdateKelolaLayout()

        Await ShowSectionAsync(btnProgres)
    End Sub

    Private Sub pnlKelola_ClientSizeChanged(sender As Object, e As EventArgs) Handles pnlKelola.ClientSizeChanged
        UpdateKelolaLayout()
    End Sub

    Private Sub UpdateKelolaLayout()
        If updatingKelolaLayout OrElse IsDisposed Then Return

        updatingKelolaLayout = True
        Try
            Dim baseTop As Integer = pnlKelola.Padding.Top + lblKelolaTitle.Height + lblKelolaError.Height
            Dim availW As Integer = Math.Max(0, pnlKelola.ClientSize.Width - pnlKelola.Padding.Horizontal)
            Dim availH As Integer = Math.Max(0, pnlKelola.ClientSize.Height - baseTop - pnlKelola.Padding.Bottom)
            Dim targetSize As New Size(
                Math.Max(tblKelola.MinimumSize.Width, availW),
                Math.Max(tblKelola.MinimumSize.Height, availH))
            Dim targetLoc As New Point(
                pnlKelola.Padding.Left + pnlKelola.AutoScrollPosition.X,
                baseTop + pnlKelola.AutoScrollPosition.Y)

            If tblKelola.Location <> targetLoc Then tblKelola.Location = targetLoc
            If tblKelola.Size <> targetSize Then tblKelola.Size = targetSize

            SyncKelolaFormHeights()
        Finally
            updatingKelolaLayout = False
        End Try
    End Sub

    Private Sub SyncKelolaFormHeights()
        If pnlDosenForm.ClientSize.Width > 0 Then
            flpDosenAksi.MaximumSize = New Size(pnlDosenForm.ClientSize.Width, 0)
        End If
        If pnlMkForm.ClientSize.Width > 0 Then
            flpMkAksi.MaximumSize = New Size(pnlMkForm.ClientSize.Width, 0)
        End If

        flpDosenAksi.PerformLayout()
        flpMkAksi.PerformLayout()

        Dim targetH As Integer = Math.Max(flpDosenAksi.Bottom, flpMkAksi.Bottom) + 10
        If targetH > 0 Then
            If pnlDosenForm.Height <> targetH Then pnlDosenForm.Height = targetH
            If pnlMkForm.Height <> targetH Then pnlMkForm.Height = targetH
        End If
    End Sub

    Private Sub pnlAkunCard_ClientSizeChanged(sender As Object, e As EventArgs) Handles pnlAkunCard.ClientSizeChanged
        SyncAkunFormHeight()
    End Sub

    Private Sub SyncAkunFormHeight()
        If IsDisposed OrElse pnlAkunForm.ClientSize.Width <= 0 Then Return
        flpAkunAksi.MaximumSize = New Size(pnlAkunForm.ClientSize.Width, 0)
        flpAkunAksi.PerformLayout()
        Dim targetH As Integer = flpAkunAksi.Bottom + 8
        If targetH > 0 AndAlso pnlAkunForm.Height <> targetH Then
            pnlAkunForm.Height = targetH
        End If
    End Sub

    ' ---------- Navigation ----------

    Private Async Sub SidebarMenu_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnProgres.Click, btnRekapSkor.Click, btnKelola.Click, btnAkun.Click, btnPertanyaan.Click

        Await ShowSectionAsync(DirectCast(sender, Button))
    End Sub

    Private Async Function ShowSectionAsync(menu As Button) As Task
        btnProgres.BackColor = If(menu Is btnProgres, ActiveMenuColor, InactiveMenuColor)
        btnRekapSkor.BackColor = If(menu Is btnRekapSkor, ActiveMenuColor, InactiveMenuColor)
        btnKelola.BackColor = If(menu Is btnKelola, ActiveMenuColor, InactiveMenuColor)
        btnAkun.BackColor = If(menu Is btnAkun, ActiveMenuColor, InactiveMenuColor)
        btnPertanyaan.BackColor = If(menu Is btnPertanyaan, ActiveMenuColor, InactiveMenuColor)

        pnlProgres.Visible = menu Is btnProgres
        pnlRekapSkor.Visible = menu Is btnRekapSkor
        pnlKelola.Visible = menu Is btnKelola
        pnlAkun.Visible = menu Is btnAkun
        pnlPertanyaan.Visible = menu Is btnPertanyaan

        If menu Is btnProgres Then
            Await LoadProgresAsync()
        ElseIf menu Is btnRekapSkor Then
            Await LoadRekapSkorAsync()
        ElseIf menu Is btnKelola Then
            UpdateKelolaLayout()
            Await LoadKelolaAsync()
        ElseIf menu Is btnAkun Then
            SyncAkunFormHeight()
            Await LoadAkunAsync()
        Else
            Await LoadPertanyaanAsync()
        End If
    End Function

    ' ---------- Progres EDOM ----------

    Private Async Function LoadProgresAsync() As Task
        If loadingProgres Then Return
        loadingProgres = True
        btnRefresh.Enabled = False

        lblProgresSummary.Text = "Memuat data..."
        ShowProgresState("Memuat progres EDOM...", showRetry:=False)

        Try
            Dim periodeAktif As String = SelectedPeriode()
            currentRingkasanProgres = Await Task.Run(Function() DatabaseHelper.GetRingkasanProgres(periodeAktif))
            RenderProgres()
            lblLastUpdated.Text = $"Diperbarui pukul {DateTime.Now:HH.mm.ss}"
        Catch ex As Exception
            lblProgresSummary.Text = "Progres belum bisa ditampilkan."
            ShowProgresState(DatabaseHelper.DescribeError(ex), showRetry:=True)
        Finally
            loadingProgres = False
            btnRefresh.Enabled = True
        End Try
    End Function

    Private Async Sub PeriodeFilter_Changed(
        sender As Object,
        e As EventArgs
    ) Handles cmbFilterPeriode.SelectedIndexChanged, cmbKelolaPeriode.SelectedIndexChanged, cmbRekapPeriode.SelectedIndexChanged

        If initializingProgresFilter Then Return
        SyncPeriodeDropdowns(DirectCast(sender, ComboBox))

        If pnlProgres.Visible Then
            Await LoadProgresAsync()
        ElseIf pnlRekapSkor.Visible Then
            Await LoadRekapSkorAsync()
        ElseIf pnlKelola.Visible Then
            Await LoadKelolaAsync()
        End If
    End Sub

    Private Sub ProgresFilter_Changed(
        sender As Object,
        e As EventArgs
    ) Handles cmbFilterProdi.SelectedIndexChanged, txtSearchDosen.TextChanged, txtSearchMatkul.TextChanged

        If initializingProgresFilter OrElse loadingProgres OrElse currentRingkasanProgres Is Nothing Then Return
        RenderProgres()
    End Sub

    Private Sub RenderProgres()
        Dim ringkasan As RingkasanProgres = currentRingkasanProgres
        Dim labelPeriodeAktif As String = DatabaseHelper.LabelPeriode(SelectedPeriode())
        dgvProgres.Rows.Clear()

        If ringkasan Is Nothing OrElse ringkasan.PerMataKuliah.Count = 0 Then
            lblProgresSummary.Text = $"Belum ada data perkuliahan pada {labelPeriodeAktif}."
            ShowProgresState(
                $"Belum ada data mata kuliah atau evaluasi EDOM pada {labelPeriodeAktif}.",
                showRetry:=False)
            Return
        End If

        Dim selectedProdi As String = If(cmbFilterProdi.SelectedItem?.ToString(), "Semua Prodi")
        Dim filterByProdi As Boolean = Not String.IsNullOrWhiteSpace(selectedProdi) AndAlso
            Not String.Equals(selectedProdi, "Semua Prodi", StringComparison.OrdinalIgnoreCase)

        Dim total As Integer
        Dim selesai As Integer
        If filterByProdi Then
            Dim prodiSummary As ProgresProdiSummary = Nothing
            If ringkasan.PerProdi IsNot Nothing AndAlso ringkasan.PerProdi.TryGetValue(selectedProdi, prodiSummary) Then
                total = prodiSummary.TotalMahasiswa
                selesai = prodiSummary.MahasiswaSelesai
            Else
                total = 0
                selesai = 0
            End If

            If total = 0 Then
                lblProgresSummary.Text = $"Belum ada akun mahasiswa pada Prodi {selectedProdi}."
            Else
                lblProgresSummary.Text =
                    $"{selesai} dari {total} mahasiswa Prodi {selectedProdi} sudah menyelesaikan semua evaluasi di kelasnya."
            End If
        Else
            total = ringkasan.TotalMahasiswa
            selesai = ringkasan.MahasiswaSelesai

            If total = 0 Then
                lblProgresSummary.Text = "Belum ada akun mahasiswa, jadi persentase belum bisa dihitung."
            Else
                lblProgresSummary.Text =
                    $"{selesai} dari {total} mahasiswa sudah menyelesaikan semua evaluasi di kelasnya."
            End If
        End If

        Dim dosenQuery As String = txtSearchDosen.Text.Trim()
        Dim matkulQuery As String = txtSearchMatkul.Text.Trim()

        Dim filtered As List(Of ProgresMataKuliah) = ringkasan.PerMataKuliah.Where(
            Function(item)
                If filterByProdi AndAlso Not String.Equals(item.Prodi, selectedProdi, StringComparison.OrdinalIgnoreCase) Then
                    Return False
                End If
                If dosenQuery.Length > 0 AndAlso item.Dosen.IndexOf(dosenQuery, StringComparison.OrdinalIgnoreCase) < 0 Then
                    Return False
                End If
                If matkulQuery.Length > 0 AndAlso item.Nama.IndexOf(matkulQuery, StringComparison.OrdinalIgnoreCase) < 0 Then
                    Return False
                End If
                Return True
            End Function).ToList()

        Dim isFiltered As Boolean = filterByProdi OrElse dosenQuery.Length > 0 OrElse matkulQuery.Length > 0
        If isFiltered Then
            lblProgresHint.Text = $"Menampilkan {filtered.Count} dari {ringkasan.PerMataKuliah.Count} kelas mata kuliah sesuai filter."
        Else
            lblProgresHint.Text = "Kelas dengan mahasiswa terdaftar ditampilkan lebih dulu mulai dari progres pengisian paling rendah."
        End If

        If filtered.Count = 0 Then
            ShowProgresState("Tidak ada data mata kuliah atau dosen yang cocok dengan filter pencarian.", showRetry:=False)
            Return
        End If

        dgvProgres.SuspendLayout()
        For Each item As ProgresMataKuliah In filtered
            Dim targetKelas As Integer = item.TotalMahasiswaKelas
            Dim progresText As String
            Dim persen As Double = 0

            If targetKelas > 0 Then
                persen = (CDbl(item.Sudah) / targetKelas) * 100.0
                progresText = $"{item.Sudah} / {targetKelas} ({persen:0}%)"
            ElseIf item.Sudah > 0 Then
                progresText = $"{item.Sudah} mengisi"
            Else
                progresText = "0 / 0 (0%)"
            End If

            ' Urutan kolom: Matkul - Kelas - Dosen Pengampu - Progress Pengisian
            Dim rowIndex As Integer = dgvProgres.Rows.Add(item.Nama, item.Kelas, item.Dosen, progresText)
            Dim cell As DataGridViewCell = dgvProgres.Rows(rowIndex).Cells(colPProgres.Index)

            If targetKelas = 0 AndAlso item.Sudah = 0 Then
                cell.Style.ForeColor = MutedColor
                cell.Style.SelectionForeColor = MutedColor
            ElseIf targetKelas > 0 AndAlso persen < 50 Then
                cell.Style.ForeColor = LowProgressColor
                cell.Style.SelectionForeColor = LowProgressColor
                cell.Style.Font = New Font(dgvProgres.Font, FontStyle.Bold)
            ElseIf targetKelas > 0 AndAlso item.Sudah >= targetKelas Then
                cell.Style.ForeColor = SuccessColor
                cell.Style.SelectionForeColor = SuccessColor
                cell.Style.Font = New Font(dgvProgres.Font, FontStyle.Bold)
            End If
        Next
        dgvProgres.ResumeLayout()

        pnlProgresState.Visible = False
        dgvProgres.Visible = True
        dgvProgres.ClearSelection()
    End Sub

    Private Sub ShowProgresState(message As String, showRetry As Boolean)
        lblProgresState.Text = message
        btnProgresRetry.Visible = showRetry
        dgvProgres.Visible = False
        pnlProgresState.Visible = True
    End Sub

    Private Async Sub ProgresReload_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRefresh.Click, btnProgresRetry.Click

        Await LoadProgresAsync()
    End Sub

    ' ---------- Rekap Skor Dosen ----------

    Private Async Function LoadRekapSkorAsync() As Task
        If loadingRekap Then Return
        loadingRekap = True
        btnRekapRefresh.Enabled = False

        lblRekapSummary.Text = "Memuat data..."
        ShowRekapState("Memuat rekap skor dosen...", showRetry:=False)

        Try
            Dim periodeAktif As String = SelectedPeriode()
            Dim prodiAktif As String = If(cmbRekapProdi.SelectedItem?.ToString(), "Semua Prodi")
            currentRekapSkor = Await Task.Run(Function() DatabaseHelper.GetRekapSkorDosen(periodeAktif, prodiAktif))
            RenderRekapSkor()
            lblRekapLastUpdated.Text = $"Diperbarui pukul {DateTime.Now:HH.mm.ss}"
        Catch ex As Exception
            lblRekapSummary.Text = "Rekap skor belum bisa ditampilkan."
            ShowRekapState(DatabaseHelper.DescribeError(ex), showRetry:=True)
        Finally
            loadingRekap = False
            btnRekapRefresh.Enabled = True
        End Try
    End Function

    Private Async Sub cmbRekapProdi_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbRekapProdi.SelectedIndexChanged

        If initializingProgresFilter OrElse Not pnlRekapSkor.Visible Then Return
        Await LoadRekapSkorAsync()
    End Sub

    Private Sub RekapLocalFilter_Changed(
        sender As Object,
        e As EventArgs
    ) Handles cmbRekapPredikat.SelectedIndexChanged, txtCariRekapDosen.TextChanged

        If initializingProgresFilter OrElse loadingRekap OrElse currentRekapSkor Is Nothing Then Return
        RenderRekapSkor()
    End Sub

    Private Async Sub RekapReload_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRekapRefresh.Click, btnRekapRetry.Click

        Await LoadRekapSkorAsync()
    End Sub

    Private Sub RenderRekapSkor()
        Dim labelPeriodeAktif As String = DatabaseHelper.LabelPeriode(SelectedPeriode())
        Dim selectedProdi As String = If(cmbRekapProdi.SelectedItem?.ToString(), "Semua Prodi")
        Dim prodiInfo As String = If(String.Equals(selectedProdi, "Semua Prodi", StringComparison.OrdinalIgnoreCase), "", $" ({selectedProdi})")

        dgvRekapSkor.Rows.Clear()

        If currentRekapSkor Is Nothing OrElse currentRekapSkor.Count = 0 Then
            lblRekapSummary.Text = $"Belum ada data dosen pengampu pada {labelPeriodeAktif}{prodiInfo}."
            ShowRekapState(
                $"Belum ada data perkuliahan atau evaluasi EDOM pada {labelPeriodeAktif}{prodiInfo}.",
                showRetry:=False)
            Return
        End If

        Dim sudahDinilai = currentRekapSkor.Where(Function(r) r.SudahMengisi > 0 AndAlso r.NilaiFuzzy > 0).ToList()
        If sudahDinilai.Count > 0 Then
            Dim rataZ As Double = Math.Round(sudahDinilai.Average(Function(r) r.NilaiFuzzy), 2)
            lblRekapSummary.Text =
                $"{currentRekapSkor.Count} dosen pengampu{prodiInfo}  ·  {sudahDinilai.Count} sudah dinilai  ·  Rata-rata Indeks Z: {rataZ:0.00}"
        Else
            lblRekapSummary.Text =
                $"{currentRekapSkor.Count} dosen pengampu{prodiInfo}  ·  Belum ada pengisian EDOM pada periode ini."
        End If

        Dim selectedPredikat As String = If(cmbRekapPredikat.SelectedItem?.ToString(), "Semua Predikat")
        Dim filterByPredikat As Boolean = Not String.IsNullOrWhiteSpace(selectedPredikat) AndAlso
            Not String.Equals(selectedPredikat, "Semua Predikat", StringComparison.OrdinalIgnoreCase)
        Dim query As String = txtCariRekapDosen.Text.Trim()

        Dim filtered As List(Of RekapSkorDosenItem) = currentRekapSkor.Where(
            Function(item)
                If filterByPredikat AndAlso Not String.Equals(item.PredikatFuzzy, selectedPredikat, StringComparison.OrdinalIgnoreCase) Then
                    Return False
                End If
                If query.Length > 0 AndAlso
                   If(item.DosenNama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0 AndAlso
                   If(item.DosenNidn, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0 Then
                    Return False
                End If
                Return True
            End Function).ToList()

        Dim isFiltered As Boolean = filterByPredikat OrElse query.Length > 0
        If isFiltered Then
            lblRekapHint.Text = $"Menampilkan {filtered.Count} dari {currentRekapSkor.Count} dosen sesuai filter. Klik ""Lihat Butir"" pada dosen yang sudah dinilai."
        Else
            lblRekapHint.Text = "Diurutkan dari Indeks Fuzzy Z tertinggi. Klik ""Lihat Butir"" atau klik ganda baris yang sudah dinilai untuk melihat rincian per butir."
        End If

        If filtered.Count = 0 Then
            ShowRekapState("Tidak ada dosen yang cocok dengan filter predikat atau pencarian.", showRetry:=False)
            Return
        End If

        dgvRekapSkor.SuspendLayout()
        Dim nomor As Integer = 1
        For Each item As RekapSkorDosenItem In filtered
            Dim adaNilai As Boolean = item.SudahMengisi > 0 AndAlso item.NilaiFuzzy > 0
            Dim respondenText As String = If(item.TotalMahasiswa > 0, $"{item.SudahMengisi}/{item.TotalMahasiswa}", item.SudahMengisi.ToString())
            Dim predikatShort As String = If(adaNilai, item.PredikatFuzzy, "Belum Ada")

            Dim rowIndex As Integer = dgvRekapSkor.Rows.Add(
                nomor,
                item.DosenNama,
                If(String.IsNullOrWhiteSpace(item.DosenNidn), "-", item.DosenNidn),
                If(String.IsNullOrWhiteSpace(item.ProdiList), "-", item.ProdiList),
                item.JumlahKelas,
                respondenText,
                If(adaNilai, item.SkorPedagogik.ToString("0.00"), "-"),
                If(adaNilai, item.SkorProfesional.ToString("0.00"), "-"),
                If(adaNilai, item.SkorKepribadian.ToString("0.00"), "-"),
                If(adaNilai, item.SkorSosial.ToString("0.00"), "-"),
                If(adaNilai, item.NilaiFuzzy.ToString("0.00"), "-"),
                predikatShort,
                If(item.SudahMengisi > 0, "Lihat Butir", "-"))

            Dim row As DataGridViewRow = dgvRekapSkor.Rows(rowIndex)
            row.Tag = item
            row.Cells(colRNama.Index).ToolTipText =
                If(String.IsNullOrWhiteSpace(item.DosenNidn), item.DosenNama, $"{item.DosenNama} (NIP: {item.DosenNidn})")

            Dim zCell As DataGridViewCell = row.Cells(colRFuzzyZ.Index)
            Dim predCell As DataGridViewCell = row.Cells(colRPredikat.Index)
            Dim aksiCell As DataGridViewCell = row.Cells(colRAksi.Index)

            If adaNilai Then
                zCell.Style.Font = BoldGridFont
                Dim warnaPredikat As Color = MutedColor
                If String.Equals(item.PredikatFuzzy, "Baik", StringComparison.OrdinalIgnoreCase) Then
                    warnaPredikat = SuccessColor
                ElseIf String.Equals(item.PredikatFuzzy, "Cukup", StringComparison.OrdinalIgnoreCase) Then
                    warnaPredikat = WarningPredikatColor
                ElseIf String.Equals(item.PredikatFuzzy, "Kurang", StringComparison.OrdinalIgnoreCase) Then
                    warnaPredikat = LowProgressColor
                End If
                predCell.Style.ForeColor = warnaPredikat
                predCell.Style.SelectionForeColor = warnaPredikat
                predCell.Style.Font = BoldGridFont
            Else
                zCell.Style.ForeColor = MutedColor
                zCell.Style.SelectionForeColor = MutedColor
                predCell.Style.ForeColor = MutedColor
                predCell.Style.SelectionForeColor = MutedColor
            End If

            If item.SudahMengisi > 0 Then
                aksiCell.Style.ForeColor = PrimaryButtonColor
                aksiCell.Style.SelectionForeColor = PrimaryButtonColor
                aksiCell.Style.Font = LinkGridFont
            Else
                aksiCell.Style.ForeColor = MutedColor
                aksiCell.Style.SelectionForeColor = MutedColor
            End If

            nomor += 1
        Next
        dgvRekapSkor.ResumeLayout()

        pnlRekapState.Visible = False
        dgvRekapSkor.Visible = True
        dgvRekapSkor.ClearSelection()
    End Sub

    Private Sub ShowRekapState(message As String, showRetry As Boolean)
        lblRekapState.Text = message
        btnRekapRetry.Visible = showRetry
        dgvRekapSkor.Visible = False
        pnlRekapState.Visible = True
    End Sub

    Private Sub dgvRekapSkor_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRekapSkor.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex <> colRAksi.Index Then Return
        Dim item = TryCast(dgvRekapSkor.Rows(e.RowIndex).Tag, RekapSkorDosenItem)
        OpenRincianButirFromRekap(item)
    End Sub

    Private Sub dgvRekapSkor_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRekapSkor.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim item = TryCast(dgvRekapSkor.Rows(e.RowIndex).Tag, RekapSkorDosenItem)
        OpenRincianButirFromRekap(item)
    End Sub

    Private Sub dgvRekapSkor_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvRekapSkor.CellMouseMove
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = colRAksi.Index Then
            Dim item = TryCast(dgvRekapSkor.Rows(e.RowIndex).Tag, RekapSkorDosenItem)
            dgvRekapSkor.Cursor = If(item IsNot Nothing AndAlso item.SudahMengisi > 0, Cursors.Hand, Cursors.Default)
        Else
            dgvRekapSkor.Cursor = Cursors.Default
        End If
    End Sub

    Private Sub dgvRekapSkor_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRekapSkor.CellMouseLeave
        dgvRekapSkor.Cursor = Cursors.Default
    End Sub

    Private Sub OpenRincianButirFromRekap(item As RekapSkorDosenItem)
        If item Is Nothing OrElse item.SudahMengisi <= 0 Then Return

        Dim dosen As New DosenItem With {
            .Id = item.DosenId,
            .Nama = item.DosenNama,
            .Nidn = item.DosenNidn
        }
        Dim periodeAktif As String = SelectedPeriode()
        Dim cakupan As String = $"Seluruh mata kuliah · {DatabaseHelper.LabelPeriode(periodeAktif)}"
        Using dlg As New FormRincianButir(dosen, Nothing, Nothing, cakupan, periodeAktif)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    ' ---------- Dosen & Mata Kuliah ----------

    Private Async Function LoadKelolaAsync() As Task
        lblKelolaError.Visible = False
        pnlDosenForm.Enabled = False
        pnlMkForm.Enabled = False

        Try
            Dim periodeAktif As String = SelectedPeriode()
            Dim dosen As List(Of DosenItem) = Await Task.Run(AddressOf DatabaseHelper.GetDosen)
            Dim mataKuliah As List(Of MataKuliahItem) = Await Task.Run(Function() DatabaseHelper.GetMataKuliah(Nothing, periodeAktif))
            Dim daftarKelas As List(Of String) = Await Task.Run(AddressOf DatabaseHelper.GetDaftarKelas)

            RenderKelola(dosen, mataKuliah, daftarKelas)
            pnlDosenForm.Enabled = True
            pnlMkForm.Enabled = True
            dgvMk.Invalidate()
        Catch ex As Exception
            lblKelolaError.Text = DatabaseHelper.DescribeError(ex)
            lblKelolaError.Visible = True
        End Try
    End Function

    Private Sub RenderKelola(dosen As List(Of DosenItem), mataKuliah As List(Of MataKuliahItem), daftarKelas As List(Of String))
        allKelolaDosen = If(dosen, New List(Of DosenItem))
        allKelolaMk = If(mataKuliah, New List(Of MataKuliahItem))

        populatingGrids = True

        cmbMkKelas.Items.Clear()
        If daftarKelas IsNot Nothing AndAlso daftarKelas.Count > 0 Then
            cmbMkKelas.Items.AddRange(daftarKelas.Cast(Of Object)().ToArray())
        End If

        cmbMkDosen.Items.Clear()
        cmbMkDosen.Items.AddRange(allKelolaDosen.ToArray())

        populatingGrids = False

        ClearDosenForm()
        ClearMkForm()
        ApplyKelolaDosenFilter(preserveSelection:=False)
        ApplyKelolaMkFilter(preserveSelection:=False)
    End Sub

    Private Sub txtCariDosenKelola_TextChanged(sender As Object, e As EventArgs) Handles txtCariDosenKelola.TextChanged
        If initializingProgresFilter Then Return
        ApplyKelolaDosenFilter(preserveSelection:=True)
    End Sub

    Private Sub KelolaMkFilter_Changed(
        sender As Object,
        e As EventArgs
    ) Handles txtCariMkKelola.TextChanged, cmbCariMkProdi.SelectedIndexChanged
        If initializingProgresFilter Then Return
        ApplyKelolaMkFilter(preserveSelection:=True)
    End Sub

    Private Sub ApplyKelolaDosenFilter(preserveSelection As Boolean)
        Dim query As String = txtCariDosenKelola.Text.Trim()
        Dim filtered As List(Of DosenItem) = allKelolaDosen.Where(
            Function(d)
                If query.Length = 0 Then Return True
                Return If(d.Nama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(d.Nidn, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
            End Function).ToList()

        Dim prevId As Integer? = If(preserveSelection, selectedDosenId, Nothing)
        Dim foundPrev As Boolean = False

        populatingGrids = True
        dgvDosen.SuspendLayout()
        dgvDosen.Rows.Clear()
        For Each item As DosenItem In filtered
            Dim rowIndex As Integer = dgvDosen.Rows.Add(item.Nama, item.Nidn)
            dgvDosen.Rows(rowIndex).Tag = item
            If prevId.HasValue AndAlso item.Id = prevId.Value Then
                dgvDosen.Rows(rowIndex).Selected = True
                foundPrev = True
            End If
        Next
        If Not foundPrev Then
            dgvDosen.ClearSelection()
        End If
        dgvDosen.ResumeLayout()
        populatingGrids = False

        If prevId.HasValue AndAlso Not foundPrev Then
            ClearDosenForm()
        End If

        lblCariDosenCount.Text = If(query.Length > 0, $"{filtered.Count} / {allKelolaDosen.Count}", $"{allKelolaDosen.Count} dosen")
        dgvDosen.Invalidate()
    End Sub

    Private Sub ApplyKelolaMkFilter(preserveSelection As Boolean)
        Dim query As String = txtCariMkKelola.Text.Trim()
        Dim selectedProdi As String = If(cmbCariMkProdi.SelectedItem?.ToString(), "Semua Prodi")
        Dim filterByProdi As Boolean = Not String.IsNullOrWhiteSpace(selectedProdi) AndAlso
            Not String.Equals(selectedProdi, "Semua Prodi", StringComparison.OrdinalIgnoreCase)

        Dim filtered As List(Of MataKuliahItem) = allKelolaMk.Where(
            Function(mk)
                If filterByProdi AndAlso Not String.Equals(If(mk.Prodi, ""), selectedProdi, StringComparison.OrdinalIgnoreCase) Then
                    Return False
                End If
                If query.Length = 0 Then Return True
                Return If(mk.Nama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(mk.Kelas, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(mk.DosenNama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
            End Function).ToList()

        Dim prevId As Integer? = If(preserveSelection, selectedMkId, Nothing)
        Dim foundPrev As Boolean = False

        populatingGrids = True
        dgvMk.SuspendLayout()
        dgvMk.Rows.Clear()
        For Each item As MataKuliahItem In filtered
            Dim rowIndex As Integer = dgvMk.Rows.Add(item.Nama, item.DosenNama, item.Kelas)
            dgvMk.Rows(rowIndex).Tag = item
            If prevId.HasValue AndAlso item.Id = prevId.Value Then
                dgvMk.Rows(rowIndex).Selected = True
                foundPrev = True
            End If
        Next
        If Not foundPrev Then
            dgvMk.ClearSelection()
        End If
        dgvMk.ResumeLayout()
        populatingGrids = False

        If prevId.HasValue AndAlso Not foundPrev Then
            ClearMkForm()
        End If

        Dim isFiltered As Boolean = filterByProdi OrElse query.Length > 0
        lblCariMkCount.Text = If(isFiltered, $"{filtered.Count} / {allKelolaMk.Count}", $"{allKelolaMk.Count} MK")
        dgvMk.Invalidate()
    End Sub

    ' Empty grids explain what to do instead of showing a blank box.
    Private Sub Grid_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles dgvDosen.Paint, dgvMk.Paint

        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        If grid.Rows.Count > 0 OrElse Not pnlDosenForm.Enabled Then Return

        Dim message As String
        If grid Is dgvDosen Then
            message = If(allKelolaDosen.Count > 0 AndAlso txtCariDosenKelola.Text.Trim().Length > 0,
                         "Tidak ada dosen yang cocok dengan pencarian.",
                         "Belum ada dosen. Isi nama di atas, lalu klik Tambah dosen.")
        Else
            Dim hasMkFilter As Boolean = txtCariMkKelola.Text.Trim().Length > 0 OrElse
                (cmbCariMkProdi.SelectedIndex > 0)
            message = If(allKelolaMk.Count > 0 AndAlso hasMkFilter,
                         "Tidak ada mata kuliah yang cocok dengan filter pencarian.",
                         $"Belum ada data mata kuliah pada {DatabaseHelper.LabelPeriode(SelectedPeriode())}.")
        End If

        Dim area As New Rectangle(16, grid.ColumnHeadersHeight + 16, grid.Width - 32, 60)
        TextRenderer.DrawText(
            e.Graphics, message, grid.Font, area,
            Color.FromArgb(108, 117, 125),
            TextFormatFlags.WordBreak Or TextFormatFlags.Left)
    End Sub

    ' ----- Dosen -----

    Private Sub dgvDosen_SelectionChanged(
        sender As Object,
        e As EventArgs
    ) Handles dgvDosen.SelectionChanged

        If populatingGrids Then Return

        Dim item As DosenItem = Nothing
        If dgvDosen.SelectedRows.Count > 0 Then
            item = TryCast(dgvDosen.SelectedRows(0).Tag, DosenItem)
        End If

        If item Is Nothing Then
            ClearDosenForm()
            Return
        End If

        selectedDosenId = item.Id
        txtDosenNama.Text = item.Nama
        txtDosenNidn.Text = item.Nidn
        lblDosenError.Text = ""
        SetDosenEditMode(isEditing:=True)
    End Sub

    Private Async Sub btnDosenTambah_Click(sender As Object, e As EventArgs) Handles btnDosenTambah.Click
        If selectedDosenId.HasValue OrElse Not ValidateDosen() Then Return

        Dim nama As String = txtDosenNama.Text.Trim()
        Dim nidn As String = txtDosenNidn.Text.Trim()

        Await RunDosenActionAsync(
            Sub() DatabaseHelper.AddDosen(nama, nidn),
            $"Dosen ""{nama}"" berhasil ditambahkan.")
    End Sub

    Private Async Sub btnDosenSimpan_Click(sender As Object, e As EventArgs) Handles btnDosenSimpan.Click
        If Not selectedDosenId.HasValue OrElse Not ValidateDosen() Then Return

        Dim id As Integer = selectedDosenId.Value
        Dim nama As String = txtDosenNama.Text.Trim()
        Dim nidn As String = txtDosenNidn.Text.Trim()

        Await RunDosenActionAsync(
            Sub() DatabaseHelper.UpdateDosen(id, nama, nidn),
            $"Perubahan data dosen ""{nama}"" berhasil disimpan.")
    End Sub

    Private Async Sub btnDosenHapus_Click(sender As Object, e As EventArgs) Handles btnDosenHapus.Click
        If Not selectedDosenId.HasValue Then Return

        Dim namaDosen As String = txtDosenNama.Text.Trim()
        Dim confirm As DialogResult = MessageBox.Show(
            $"Hapus dosen {namaDosen}? Seluruh mata kuliah yang diampu dan data pengisian EDOM terkait juga akan ikut terhapus.",
            "Konfirmasi Hapus Dosen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Dim id As Integer = selectedDosenId.Value
        Await RunDosenActionAsync(
            Sub() DatabaseHelper.DeleteDosen(id),
            $"Dosen ""{namaDosen}"" berhasil dihapus.")
    End Sub

    Private Sub btnDosenKosongkan_Click(sender As Object, e As EventArgs) Handles btnDosenKosongkan.Click
        populatingGrids = True
        dgvDosen.ClearSelection()
        populatingGrids = False
        ClearDosenForm()
        txtDosenNama.Focus()
    End Sub

    Private Function ValidateDosen() As Boolean
        If txtDosenNama.Text.Trim().Length = 0 Then
            lblDosenError.Text = "Nama dosen belum diisi."
            txtDosenNama.Focus()
            Return False
        End If

        lblDosenError.Text = ""
        Return True
    End Function

    Private Async Function RunDosenActionAsync(action As Action, pesanSukses As String) As Task
        pnlDosenForm.Enabled = False
        lblDosenError.Text = ""

        Try
            Await Task.Run(action)
            Await LoadKelolaAsync()
            MessageBox.Show(pesanSukses, "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ArgumentException
            lblDosenError.Text = ex.Message
        Catch ex As InvalidOperationException
            lblDosenError.Text = ex.Message
        Catch ex As Exception
            Dim sqlEx As MySqlException = TryCast(ex, MySqlException)
            If sqlEx Is Nothing AndAlso ex.InnerException IsNot Nothing Then
                sqlEx = TryCast(ex.InnerException, MySqlException)
            End If

            If sqlEx IsNot Nothing Then
                If sqlEx.Number = 1451 OrElse sqlEx.Number = 1217 Then
                    lblDosenError.Text = "Dosen ini masih terhubung dengan data lain di sistem."
                ElseIf sqlEx.Number = 1062 Then
                    lblDosenError.Text = "NIP ini sudah dipakai dosen lain."
                Else
                    lblDosenError.Text = DatabaseHelper.DescribeError(ex)
                End If
            Else
                lblDosenError.Text = DatabaseHelper.DescribeError(ex)
            End If
        Finally
            pnlDosenForm.Enabled = True
        End Try
    End Function

    Private Sub SetDosenEditMode(isEditing As Boolean)
        btnDosenTambah.Enabled = Not isEditing
        btnDosenTambah.BackColor = If(isEditing, DisabledButtonColor, PrimaryButtonColor)
        btnDosenSimpan.Enabled = isEditing
        btnDosenHapus.Enabled = isEditing
    End Sub

    Private Sub ClearDosenForm()
        selectedDosenId = Nothing
        txtDosenNama.Clear()
        txtDosenNidn.Clear()
        lblDosenError.Text = ""
        SetDosenEditMode(isEditing:=False)
    End Sub

    ' ----- Mata kuliah -----

    Private Sub dgvMk_SelectionChanged(
        sender As Object,
        e As EventArgs
    ) Handles dgvMk.SelectionChanged

        If populatingGrids Then Return

        Dim item As MataKuliahItem = Nothing
        If dgvMk.SelectedRows.Count > 0 Then
            item = TryCast(dgvMk.SelectedRows(0).Tag, MataKuliahItem)
        End If

        If item Is Nothing Then
            ClearMkForm()
            Return
        End If

        selectedMkId = item.Id
        txtMkNama.Text = item.Nama
        cmbMkKelas.Text = If(String.Equals(item.Kelas, "-", StringComparison.Ordinal), "", item.Kelas)
        txtMkRuang.Text = item.Ruang
        cmbMkDosen.SelectedItem =
            cmbMkDosen.Items.Cast(Of DosenItem)().FirstOrDefault(Function(d) d.Id = item.DosenId)
        lblMkError.Text = ""
        SetMkEditMode(isEditing:=True)
    End Sub

    Private Async Sub btnMkTambah_Click(sender As Object, e As EventArgs) Handles btnMkTambah.Click
        If selectedMkId.HasValue OrElse Not ValidateMk() Then Return

        Dim nama As String = txtMkNama.Text.Trim()
        Dim kelas As String = cmbMkKelas.Text.Trim()
        Dim dosenId As Integer = DirectCast(cmbMkDosen.SelectedItem, DosenItem).Id
        Dim periodeAktif As String = SelectedPeriode()

        Await RunMkActionAsync(
            Sub() DatabaseHelper.AddMataKuliah(nama, kelas, "", dosenId, periodeAktif),
            $"Mata kuliah ""{nama}"" ({kelas}) berhasil ditambahkan.")
    End Sub

    Private Async Sub btnMkSimpan_Click(sender As Object, e As EventArgs) Handles btnMkSimpan.Click
        If Not selectedMkId.HasValue OrElse Not ValidateMk() Then Return

        Dim id As Integer = selectedMkId.Value
        Dim nama As String = txtMkNama.Text.Trim()
        Dim kelas As String = cmbMkKelas.Text.Trim()
        Dim dosenId As Integer = DirectCast(cmbMkDosen.SelectedItem, DosenItem).Id
        Dim periodeAktif As String = SelectedPeriode()

        Await RunMkActionAsync(
            Sub() DatabaseHelper.UpdateMataKuliah(id, nama, kelas, "", dosenId, periodeAktif),
            $"Perubahan mata kuliah ""{nama}"" ({kelas}) berhasil disimpan.")
    End Sub

    Private Async Sub btnMkHapus_Click(sender As Object, e As EventArgs) Handles btnMkHapus.Click
        If Not selectedMkId.HasValue Then Return

        Dim namaMk As String = txtMkNama.Text.Trim()
        Dim confirm As DialogResult = MessageBox.Show(
            $"Hapus mata kuliah {namaMk}? Data pengisian EDOM untuk mata kuliah ini ikut terhapus.",
            "Hapus Mata Kuliah",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Dim id As Integer = selectedMkId.Value
        Await RunMkActionAsync(
            Sub() DatabaseHelper.DeleteMataKuliah(id),
            $"Mata kuliah ""{namaMk}"" berhasil dihapus.")
    End Sub

    Private Sub btnMkKosongkan_Click(sender As Object, e As EventArgs) Handles btnMkKosongkan.Click
        populatingGrids = True
        dgvMk.ClearSelection()
        populatingGrids = False
        ClearMkForm()
        txtMkNama.Focus()
    End Sub

    Private Function ValidateMk() As Boolean
        If txtMkNama.Text.Trim().Length = 0 Then
            lblMkError.Text = "Nama mata kuliah belum diisi."
            txtMkNama.Focus()
            Return False
        End If

        Try
            Dim infoKelas = DatabaseHelper.NormalisasiDanValidasiKelas(cmbMkKelas.Text)
            If Not String.Equals(cmbMkKelas.Text, infoKelas.Kelas, StringComparison.Ordinal) Then
                cmbMkKelas.Text = infoKelas.Kelas
            End If
        Catch ex As ArgumentException
            lblMkError.Text = ex.Message
            cmbMkKelas.Focus()
            Return False
        End Try

        If cmbMkDosen.SelectedItem Is Nothing Then
            lblMkError.Text =
                If(cmbMkDosen.Items.Count = 0,
                   "Belum ada dosen. Tambahkan dosen di sebelah kiri dulu.",
                   "Pilih dosen pengampu.")
            cmbMkDosen.Focus()
            Return False
        End If

        lblMkError.Text = ""
        Return True
    End Function

    Private Async Function RunMkActionAsync(action As Action, pesanSukses As String) As Task
        pnlMkForm.Enabled = False
        lblMkError.Text = ""

        Try
            Await Task.Run(action)
            Await LoadKelolaAsync()
            MessageBox.Show(pesanSukses, "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ArgumentException
            lblMkError.Text = ex.Message
        Catch ex As InvalidOperationException
            lblMkError.Text = ex.Message
        Catch ex As Exception
            lblMkError.Text = DatabaseHelper.DescribeError(ex)
        Finally
            pnlMkForm.Enabled = True
        End Try
    End Function

    Private Sub SetMkEditMode(isEditing As Boolean)
        btnMkTambah.Enabled = Not isEditing
        btnMkTambah.BackColor = If(isEditing, DisabledButtonColor, PrimaryButtonColor)
        btnMkSimpan.Enabled = isEditing
        btnMkHapus.Enabled = isEditing
    End Sub

    Private Sub ClearMkForm()
        selectedMkId = Nothing
        txtMkNama.Clear()
        cmbMkKelas.SelectedIndex = -1
        cmbMkKelas.Text = ""
        txtMkRuang.Clear()
        cmbMkDosen.SelectedIndex = -1
        lblMkError.Text = ""
        SetMkEditMode(isEditing:=False)
    End Sub

    ' ---------- Kelola Akun Pengguna ----------

    Private Async Function LoadAkunAsync() As Task
        If loadingAkun Then Return
        loadingAkun = True
        btnAkunRefresh.Enabled = False
        pnlAkunForm.Enabled = False
        lblAkunSummary.ForeColor = Color.FromArgb(52, 58, 64)
        lblAkunSummary.Text = "Memuat data akun..."

        Try
            Dim akun As List(Of AkunAdminItem) = Await Task.Run(AddressOf DatabaseHelper.GetSemuaAkun)
            Dim dosen As List(Of DosenItem) = Await Task.Run(AddressOf DatabaseHelper.GetDosen)
            Dim daftarKelas As List(Of String) = Await Task.Run(AddressOf DatabaseHelper.GetDaftarKelas)

            RenderAkun(akun, dosen, daftarKelas)
            pnlAkunForm.Enabled = True
            SyncAkunFormHeight()
        Catch ex As Exception
            allAkunList = New List(Of AkunAdminItem)
            dgvAkun.Rows.Clear()
            lblAkunSummary.ForeColor = LowProgressColor
            lblAkunSummary.Text = DatabaseHelper.DescribeError(ex)
        Finally
            loadingAkun = False
            btnAkunRefresh.Enabled = True
        End Try
    End Function

    Private Sub RenderAkun(akun As List(Of AkunAdminItem), dosen As List(Of DosenItem), daftarKelas As List(Of String))
        allAkunList = If(akun, New List(Of AkunAdminItem))

        updatingAkunForm = True
        cmbAkunKelas.Items.Clear()
        If daftarKelas IsNot Nothing AndAlso daftarKelas.Count > 0 Then
            cmbAkunKelas.Items.AddRange(daftarKelas.Cast(Of Object)().ToArray())
        End If

        cmbAkunDosen.Items.Clear()
        If dosen IsNot Nothing AndAlso dosen.Count > 0 Then
            cmbAkunDosen.Items.AddRange(dosen.Cast(Of Object)().ToArray())
        End If
        updatingAkunForm = False

        Dim nAdmin As Integer = allAkunList.Where(Function(a) a.Role = DatabaseHelper.RoleAdmin).Count()
        Dim nDosen As Integer = allAkunList.Where(Function(a) a.Role = DatabaseHelper.RoleDosen).Count()
        Dim nMhs As Integer = allAkunList.Where(Function(a) a.Role = DatabaseHelper.RoleMahasiswa).Count()
        lblAkunSummary.ForeColor = Color.FromArgb(52, 58, 64)
        lblAkunSummary.Text = $"{allAkunList.Count} akun terdaftar  ·  {nAdmin} admin, {nDosen} dosen, {nMhs} mahasiswa"

        ClearAkunForm()
        ApplyAkunFilter(preserveSelection:=False)
    End Sub

    Private Async Sub btnAkunRefresh_Click(sender As Object, e As EventArgs) Handles btnAkunRefresh.Click
        Await LoadAkunAsync()
    End Sub

    Private Sub AkunFilter_Changed(
        sender As Object,
        e As EventArgs
    ) Handles cmbFilterRoleAkun.SelectedIndexChanged, txtCariAkun.TextChanged

        If initializingProgresFilter OrElse loadingAkun Then Return
        ApplyAkunFilter(preserveSelection:=True)
    End Sub

    Private Sub ApplyAkunFilter(preserveSelection As Boolean)
        Dim roleOpt = TryCast(cmbFilterRoleAkun.SelectedItem, RoleOption)
        Dim roleFilter As String = If(roleOpt IsNot Nothing, roleOpt.Kode, "")
        Dim query As String = txtCariAkun.Text.Trim()

        Dim filtered As List(Of AkunAdminItem) = allAkunList.Where(
            Function(a)
                If roleFilter.Length > 0 AndAlso Not String.Equals(a.Role, roleFilter, StringComparison.OrdinalIgnoreCase) Then
                    Return False
                End If
                If query.Length = 0 Then Return True
                Return If(a.Username, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(a.Nama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(a.Kelas, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       If(a.DosenNama, "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
            End Function).ToList()

        Dim prevId As Integer? = If(preserveSelection AndAlso selectedAkun IsNot Nothing, selectedAkun.Id, CType(Nothing, Integer?))
        Dim foundPrev As Boolean = False

        populatingGrids = True
        dgvAkun.SuspendLayout()
        dgvAkun.Rows.Clear()
        For Each item As AkunAdminItem In filtered
            Dim roleText As String = FormatRoleLabel(item.Role)
            Dim keterangan As String
            If item.Role = DatabaseHelper.RoleAdmin Then
                keterangan = If(IsCurrentAdminAccount(item.Username), "Administrator (Sedang login)", "Administrator")
            ElseIf item.Role = DatabaseHelper.RoleDosen Then
                keterangan = If(String.IsNullOrWhiteSpace(item.DosenNama), "(Belum ditautkan)", item.DosenNama)
            Else
                keterangan = If(String.IsNullOrWhiteSpace(item.Kelas), "-", item.Kelas)
            End If

            Dim rowIndex As Integer = dgvAkun.Rows.Add(
                item.Username,
                If(String.IsNullOrWhiteSpace(item.Nama), "-", item.Nama),
                roleText,
                keterangan)
            Dim row As DataGridViewRow = dgvAkun.Rows(rowIndex)
            row.Tag = item

            Dim roleCell As DataGridViewCell = row.Cells(colARole.Index)
            If item.Role = DatabaseHelper.RoleAdmin Then
                roleCell.Style.ForeColor = PrimaryButtonColor
                roleCell.Style.SelectionForeColor = PrimaryButtonColor
                roleCell.Style.Font = BoldGridFont
            ElseIf item.Role = DatabaseHelper.RoleDosen Then
                roleCell.Style.ForeColor = WarningPredikatColor
                roleCell.Style.SelectionForeColor = WarningPredikatColor
                roleCell.Style.Font = BoldGridFont
            Else
                roleCell.Style.ForeColor = MutedColor
                roleCell.Style.SelectionForeColor = MutedColor
            End If

            If prevId.HasValue AndAlso item.Id = prevId.Value Then
                row.Selected = True
                foundPrev = True
            End If
        Next
        If Not foundPrev Then
            dgvAkun.ClearSelection()
        End If
        dgvAkun.ResumeLayout()
        populatingGrids = False

        If prevId.HasValue AndAlso Not foundPrev Then
            ClearAkunForm()
        End If

        Dim isFiltered As Boolean = roleFilter.Length > 0 OrElse query.Length > 0
        lblCariAkunCount.Text = If(isFiltered, $"{filtered.Count} / {allAkunList.Count}", $"{allAkunList.Count} akun")
        dgvAkun.Invalidate()
    End Sub

    Private Sub dgvAkun_Paint(sender As Object, e As PaintEventArgs) Handles dgvAkun.Paint
        If dgvAkun.Rows.Count > 0 OrElse loadingAkun Then Return

        Dim roleOpt = TryCast(cmbFilterRoleAkun.SelectedItem, RoleOption)
        Dim hasFilter As Boolean = (roleOpt IsNot Nothing AndAlso roleOpt.Kode.Length > 0) OrElse
            txtCariAkun.Text.Trim().Length > 0
        Dim message As String = If(
            allAkunList.Count > 0 AndAlso hasFilter,
            "Tidak ada akun yang cocok dengan filter role atau pencarian.",
            "Belum ada akun pengguna terdaftar.")

        Dim area As New Rectangle(16, dgvAkun.ColumnHeadersHeight + 16, Math.Max(100, dgvAkun.Width - 32), 60)
        TextRenderer.DrawText(
            e.Graphics, message, dgvAkun.Font, area,
            MutedColor,
            TextFormatFlags.WordBreak Or TextFormatFlags.Left)
    End Sub

    Private Sub dgvAkun_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAkun.SelectionChanged
        If populatingGrids Then Return

        Dim item As AkunAdminItem = Nothing
        If dgvAkun.SelectedRows.Count > 0 Then
            item = TryCast(dgvAkun.SelectedRows(0).Tag, AkunAdminItem)
        End If

        If item Is Nothing Then
            ClearAkunForm()
            Return
        End If

        selectedAkun = item
        updatingAkunForm = True
        txtAkunUsername.Text = item.Username
        txtAkunNama.Text = item.Nama
        txtAkunPassword.Clear()

        Dim roleMatch = cmbAkunRole.Items.Cast(Of RoleOption)().FirstOrDefault(
            Function(r) String.Equals(r.Kode, item.Role, StringComparison.OrdinalIgnoreCase))
        If roleMatch IsNot Nothing Then
            cmbAkunRole.SelectedItem = roleMatch
        End If

        UpdateAkunRoleFields()

        If item.Role = DatabaseHelper.RoleMahasiswa Then
            cmbAkunKelas.Text = item.Kelas
        ElseIf item.Role = DatabaseHelper.RoleDosen AndAlso item.DosenId.HasValue Then
            cmbAkunDosen.SelectedItem = cmbAkunDosen.Items.Cast(Of DosenItem)().FirstOrDefault(
                Function(d) d.Id = item.DosenId.Value)
        End If
        updatingAkunForm = False

        Dim isSelf As Boolean = IsCurrentAdminAccount(item.Username)
        SetAkunEditMode(isEditing:=True, isCurrentAdmin:=isSelf)
        If isSelf Then
            SetPesanAkun("Akun admin yang sedang login tidak dapat dihapus atau diubah rolenya.", MutedColor)
        Else
            SetPesanAkun("", LowProgressColor)
        End If
    End Sub

    Private Sub cmbAkunRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAkunRole.SelectedIndexChanged
        If initializingProgresFilter OrElse updatingAkunForm Then Return
        UpdateAkunRoleFields()
    End Sub

    Private Sub cmbAkunDosen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAkunDosen.SelectedIndexChanged
        If initializingProgresFilter OrElse updatingAkunForm OrElse selectedAkun IsNot Nothing Then Return
        Dim chosen = TryCast(cmbAkunDosen.SelectedItem, DosenItem)
        If chosen Is Nothing Then Return

        If txtAkunUsername.Text.Trim().Length = 0 AndAlso Not String.IsNullOrWhiteSpace(chosen.Nidn) Then
            txtAkunUsername.Text = chosen.Nidn.Trim()
        End If
        If txtAkunNama.Text.Trim().Length = 0 Then
            txtAkunNama.Text = chosen.Nama.Trim()
        End If
    End Sub

    Private Sub chkAkunShowPwd_CheckedChanged(sender As Object, e As EventArgs) Handles chkAkunShowPwd.CheckedChanged
        txtAkunPassword.UseSystemPasswordChar = Not chkAkunShowPwd.Checked
    End Sub

    Private Sub UpdateAkunRoleFields()
        Dim roleKode As String = SelectedAkunRole()
        Dim isMhs As Boolean = roleKode = DatabaseHelper.RoleMahasiswa
        Dim isDosen As Boolean = roleKode = DatabaseHelper.RoleDosen

        cmbAkunKelas.Enabled = isMhs
        If Not isMhs Then
            cmbAkunKelas.SelectedIndex = -1
            cmbAkunKelas.Text = ""
        End If

        cmbAkunDosen.Enabled = isDosen
        If Not isDosen Then
            cmbAkunDosen.SelectedIndex = -1
        End If
    End Sub

    Private Function SelectedAkunRole() As String
        Dim opt = TryCast(cmbAkunRole.SelectedItem, RoleOption)
        Return If(opt IsNot Nothing, opt.Kode, DatabaseHelper.RoleMahasiswa)
    End Function

    Private Function IsCurrentAdminAccount(accountUsername As String) As Boolean
        Dim current As String = If(Username, "").Trim()
        Return current.Length > 0 AndAlso
               String.Equals(If(accountUsername, "").Trim(), current, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function FormatRoleLabel(role As String) As String
        Select Case If(role, "").Trim().ToLowerInvariant()
            Case DatabaseHelper.RoleAdmin
                Return "Admin"
            Case DatabaseHelper.RoleDosen
                Return "Dosen"
            Case Else
                Return "Mahasiswa"
        End Select
    End Function

    Private Function ValidateAkunForm(requirePassword As Boolean) As Boolean
        Dim u As String = txtAkunUsername.Text.Trim()
        If u.Length = 0 Then
            SetPesanAkun("Username (NIM / NIP / ID) belum diisi.", LowProgressColor)
            txtAkunUsername.Focus()
            Return False
        End If
        If u.Any(Function(c) Char.IsWhiteSpace(c)) Then
            SetPesanAkun("Username tidak boleh mengandung spasi.", LowProgressColor)
            txtAkunUsername.Focus()
            Return False
        End If

        If txtAkunNama.Text.Trim().Length = 0 Then
            SetPesanAkun("Nama lengkap belum diisi.", LowProgressColor)
            txtAkunNama.Focus()
            Return False
        End If

        Dim pwd As String = txtAkunPassword.Text
        If requirePassword AndAlso String.IsNullOrWhiteSpace(pwd) Then
            SetPesanAkun("Password belum diisi.", LowProgressColor)
            txtAkunPassword.Focus()
            Return False
        End If
        If Not requirePassword AndAlso pwd.Length > 0 AndAlso String.IsNullOrWhiteSpace(pwd) Then
            SetPesanAkun("Password baru tidak boleh hanya berisi spasi.", LowProgressColor)
            txtAkunPassword.Focus()
            Return False
        End If

        Dim roleKode As String = SelectedAkunRole()
        If roleKode = DatabaseHelper.RoleMahasiswa Then
            Try
                Dim infoKelas = DatabaseHelper.NormalisasiDanValidasiKelas(cmbAkunKelas.Text)
                If Not String.Equals(cmbAkunKelas.Text, infoKelas.Kelas, StringComparison.Ordinal) Then
                    cmbAkunKelas.Text = infoKelas.Kelas
                End If
            Catch ex As ArgumentException
                SetPesanAkun(ex.Message, LowProgressColor)
                cmbAkunKelas.Focus()
                Return False
            End Try
        End If
        If roleKode = DatabaseHelper.RoleDosen AndAlso cmbAkunDosen.SelectedItem Is Nothing Then
            SetPesanAkun("Pilih data dosen yang ditautkan untuk akun dosen ini.", LowProgressColor)
            cmbAkunDosen.Focus()
            Return False
        End If

        SetPesanAkun("", LowProgressColor)
        Return True
    End Function

    Private Async Sub btnAkunTambah_Click(sender As Object, e As EventArgs) Handles btnAkunTambah.Click
        If selectedAkun IsNot Nothing OrElse Not ValidateAkunForm(requirePassword:=True) Then Return

        Dim u As String = txtAkunUsername.Text.Trim()
        Dim nama As String = txtAkunNama.Text.Trim()
        Dim pwd As String = txtAkunPassword.Text
        Dim roleKode As String = SelectedAkunRole()
        Dim kelas As String = If(roleKode = DatabaseHelper.RoleMahasiswa, cmbAkunKelas.Text.Trim(), Nothing)
        Dim dosenOpt = TryCast(cmbAkunDosen.SelectedItem, DosenItem)
        Dim dosenId As Integer? = If(roleKode = DatabaseHelper.RoleDosen AndAlso dosenOpt IsNot Nothing, dosenOpt.Id, CType(Nothing, Integer?))

        Await RunAkunActionAsync(
            Sub() DatabaseHelper.AddAkun(u, nama, pwd, roleKode, kelas, dosenId),
            $"Akun ""{u}"" ({FormatRoleLabel(roleKode)}) berhasil ditambahkan.")
    End Sub

    Private Async Sub btnAkunSimpan_Click(sender As Object, e As EventArgs) Handles btnAkunSimpan.Click
        If selectedAkun Is Nothing OrElse Not ValidateAkunForm(requirePassword:=False) Then Return

        Dim id As Integer = selectedAkun.Id
        Dim oldUsername As String = selectedAkun.Username
        Dim u As String = txtAkunUsername.Text.Trim()
        Dim nama As String = txtAkunNama.Text.Trim()
        Dim newPwd As String = txtAkunPassword.Text
        Dim roleKode As String = SelectedAkunRole()
        Dim kelas As String = If(roleKode = DatabaseHelper.RoleMahasiswa, cmbAkunKelas.Text.Trim(), Nothing)
        Dim dosenOpt = TryCast(cmbAkunDosen.SelectedItem, DosenItem)
        Dim dosenId As Integer? = If(roleKode = DatabaseHelper.RoleDosen AndAlso dosenOpt IsNot Nothing, dosenOpt.Id, CType(Nothing, Integer?))
        Dim currentAdmin As String = Username
        Dim editedSelf As Boolean = IsCurrentAdminAccount(oldUsername)

        Dim pesanSukses As String = If(
            String.IsNullOrEmpty(newPwd),
            $"Perubahan akun ""{u}"" berhasil disimpan.",
            $"Perubahan akun ""{u}"" berhasil disimpan (password ikut diperbarui).")

        Await RunAkunActionAsync(
            Sub() DatabaseHelper.UpdateAkun(id, u, nama, newPwd, roleKode, kelas, dosenId, currentAdmin),
            pesanSukses,
            onSuccess:=Sub()
                           If editedSelf Then
                               Username = u
                               lblRole.Text = $"Admin: {Username}"
                           End If
                       End Sub)
    End Sub

    Private Async Sub btnAkunHapus_Click(sender As Object, e As EventArgs) Handles btnAkunHapus.Click
        If selectedAkun Is Nothing Then Return

        If IsCurrentAdminAccount(selectedAkun.Username) Then
            SetPesanAkun("Akun admin yang sedang login tidak dapat dihapus.", LowProgressColor)
            Return
        End If

        Dim id As Integer = selectedAkun.Id
        Dim u As String = selectedAkun.Username
        Dim namaLabel As String = If(String.IsNullOrWhiteSpace(selectedAkun.Nama), u, $"{u} ({selectedAkun.Nama})")
        Dim detailWarning As String
        If selectedAkun.Role = DatabaseHelper.RoleMahasiswa Then
            detailWarning = $"Hapus akun mahasiswa {namaLabel}? Data pengisian EDOM milik akun ini juga akan ikut terhapus."
        ElseIf selectedAkun.Role = DatabaseHelper.RoleDosen Then
            detailWarning = $"Hapus akun login dosen {namaLabel}? Data master dosen, mata kuliah, dan nilai EDOM tetap aman."
        Else
            detailWarning = $"Hapus akun admin {namaLabel}?"
        End If

        Dim confirm As DialogResult = MessageBox.Show(
            detailWarning,
            "Konfirmasi Hapus Akun",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Dim currentAdmin As String = Username
        Await RunAkunActionAsync(
            Sub() DatabaseHelper.DeleteAkun(id, currentAdmin),
            $"Akun ""{u}"" berhasil dihapus.")
    End Sub

    Private Sub btnAkunKosongkan_Click(sender As Object, e As EventArgs) Handles btnAkunKosongkan.Click
        populatingGrids = True
        dgvAkun.ClearSelection()
        populatingGrids = False
        ClearAkunForm()
        txtAkunUsername.Focus()
    End Sub

    Private Async Function RunAkunActionAsync(action As Action, pesanSukses As String, Optional onSuccess As Action = Nothing) As Task
        pnlAkunForm.Enabled = False
        SetPesanAkun("", LowProgressColor)

        Try
            Await Task.Run(action)
            onSuccess?.Invoke()
            Await LoadAkunAsync()
            MessageBox.Show(pesanSukses, "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As ArgumentException
            SetPesanAkun(ex.Message, LowProgressColor)
        Catch ex As InvalidOperationException
            SetPesanAkun(ex.Message, LowProgressColor)
        Catch ex As Exception
            SetPesanAkun(DatabaseHelper.DescribeError(ex), LowProgressColor)
        Finally
            pnlAkunForm.Enabled = True
        End Try
    End Function

    Private Sub SetAkunEditMode(isEditing As Boolean, Optional isCurrentAdmin As Boolean = False)
        btnAkunTambah.Enabled = Not isEditing
        btnAkunTambah.BackColor = If(isEditing, DisabledButtonColor, PrimaryButtonColor)
        btnAkunSimpan.Enabled = isEditing
        btnAkunHapus.Enabled = isEditing AndAlso Not isCurrentAdmin
        cmbAkunRole.Enabled = Not isCurrentAdmin

        If isEditing Then
            lblAkunPassword.Text = "Password (opsional)"
            txtAkunPassword.PlaceholderText = "Kosongkan jika tetap"
        Else
            lblAkunPassword.Text = "Password"
            txtAkunPassword.PlaceholderText = "Masukkan password..."
        End If
    End Sub

    Private Sub ClearAkunForm()
        selectedAkun = Nothing
        updatingAkunForm = True
        txtAkunUsername.Clear()
        txtAkunNama.Clear()
        txtAkunPassword.Clear()
        chkAkunShowPwd.Checked = False
        txtAkunPassword.UseSystemPasswordChar = True
        If cmbAkunRole.Items.Count > 0 Then
            cmbAkunRole.SelectedIndex = 0
        End If
        cmbAkunKelas.SelectedIndex = -1
        cmbAkunKelas.Text = ""
        cmbAkunDosen.SelectedIndex = -1
        UpdateAkunRoleFields()
        updatingAkunForm = False

        SetPesanAkun("", LowProgressColor)
        SetAkunEditMode(isEditing:=False, isCurrentAdmin:=False)
    End Sub

    Private Sub SetPesanAkun(pesan As String, warna As Color)
        lblAkunPesan.ForeColor = warna
        lblAkunPesan.Text = pesan
    End Sub

    Private Class RoleOption
        Public ReadOnly Property Kode As String
        Public ReadOnly Property Label As String

        Public Sub New(kode As String, label As String)
            Me.Kode = kode
            Me.Label = label
        End Sub

        Public Overrides Function ToString() As String
            Return Label
        End Function
    End Class

    ' ---------- Butir Pertanyaan EDOM ----------

    Private Async Function LoadPertanyaanAsync() As Task
        pnlPertanyaanForm.Enabled = False
        lblPertanyaanSummary.ForeColor = Color.FromArgb(52, 58, 64)
        lblPertanyaanSummary.Text = "Memuat butir pertanyaan..."

        Try
            Dim items As List(Of PertanyaanAdminItem) = Await Task.Run(AddressOf DatabaseHelper.GetSemuaPertanyaanEdom)
            RenderPertanyaan(items)
            pnlPertanyaanForm.Enabled = True
        Catch ex As Exception
            dgvPertanyaan.Rows.Clear()
            lblPertanyaanSummary.ForeColor = LowProgressColor
            lblPertanyaanSummary.Text = DatabaseHelper.DescribeError(ex)
        End Try
    End Function

    Private Sub RenderPertanyaan(items As List(Of PertanyaanAdminItem))
        populatingGrids = True
        dgvPertanyaan.Rows.Clear()

        For Each item As PertanyaanAdminItem In items
            Dim nomorTampil As String = If(item.Aktif, item.Nomor.ToString(), "-")
            Dim rowIndex As Integer = dgvPertanyaan.Rows.Add(
                nomorTampil,
                DatabaseHelper.JudulKompetensi(item.Kompetensi),
                item.Pertanyaan,
                If(item.Aktif, "Aktif", "Nonaktif"),
                item.JumlahJawaban)

            Dim row As DataGridViewRow = dgvPertanyaan.Rows(rowIndex)
            row.Tag = item

            If Not item.Aktif Then
                row.DefaultCellStyle.ForeColor = MutedColor
                row.DefaultCellStyle.SelectionForeColor = MutedColor
            End If
        Next

        dgvPertanyaan.ClearSelection()
        populatingGrids = False

        Dim jumlahAktif As Integer = items.Where(Function(q) q.Aktif).Count()
        Dim jumlahNonaktif As Integer = items.Count - jumlahAktif
        Dim perKompetensi As String = String.Join(", ",
            DatabaseHelper.DaftarKompetensi.Select(
                Function(k) $"{k} {items.Where(Function(q) q.Aktif AndAlso q.Kompetensi = k).Count()}"))

        lblPertanyaanSummary.ForeColor = Color.FromArgb(52, 58, 64)
        lblPertanyaanSummary.Text =
            $"{jumlahAktif} butir aktif ({perKompetensi})" &
            If(jumlahNonaktif > 0, $"  ·  {jumlahNonaktif} nonaktif", "")

        ClearPertanyaanForm()
    End Sub

    Private Sub dgvPertanyaan_SelectionChanged(
        sender As Object,
        e As EventArgs
    ) Handles dgvPertanyaan.SelectionChanged

        If populatingGrids Then Return

        Dim item As PertanyaanAdminItem = Nothing
        If dgvPertanyaan.SelectedRows.Count > 0 Then
            item = TryCast(dgvPertanyaan.SelectedRows(0).Tag, PertanyaanAdminItem)
        End If

        If item Is Nothing Then
            ClearPertanyaanForm()
            Return
        End If

        selectedPertanyaan = item
        cmbPKompetensi.SelectedItem =
            cmbPKompetensi.Items.Cast(Of KompetensiOption)().FirstOrDefault(Function(o) o.Kode = item.Kompetensi)
        txtPTeks.Text = item.Pertanyaan
        chkPAktif.Checked = item.Aktif
        btnPSimpan.Enabled = True
        btnPHapus.Enabled = item.JumlahJawaban = 0

        If item.JumlahJawaban > 0 Then
            Dim labelButir As String = If(item.Aktif, $"Butir no. {item.Nomor}", "Butir nonaktif ini")
            Dim arahanStatus As String = If(
                item.Aktif,
                "Hilangkan centang Aktif lalu Simpan untuk menyembunyikannya.",
                "Centang Aktif lalu Simpan jika ingin mengaktifkannya kembali.")
            SetPesanPertanyaan(
                $"{labelButir} sudah dijawab {item.JumlahJawaban} kali, jadi tidak bisa dihapus. {arahanStatus}",
                MutedColor)
        Else
            SetPesanPertanyaan("", MutedColor)
        End If
    End Sub

    Private Sub txtPTeks_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPTeks.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            e.Handled = True
        End If
    End Sub

    Private Sub txtPTeks_TextChanged(sender As Object, e As EventArgs) Handles txtPTeks.TextChanged
        If sanitizingPertanyaanText Then Return
        Dim raw As String = txtPTeks.Text
        If raw.IndexOf(ControlChars.Cr) < 0 AndAlso raw.IndexOf(ControlChars.Lf) < 0 Then Return

        sanitizingPertanyaanText = True
        Try
            Dim selStart As Integer = txtPTeks.SelectionStart
            Dim cleaned As String = raw.Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ")
            txtPTeks.Text = cleaned
            txtPTeks.SelectionStart = Math.Min(selStart, cleaned.Length)
        Finally
            sanitizingPertanyaanText = False
        End Try
    End Sub

    Private Async Sub btnPTambah_Click(sender As Object, e As EventArgs) Handles btnPTambah.Click
        If Not ValidatePertanyaan() Then Return

        Dim kompetensi As String = DirectCast(cmbPKompetensi.SelectedItem, KompetensiOption).Kode
        Dim teks As String = txtPTeks.Text.Trim()
        Dim aktif As Boolean = chkPAktif.Checked

        Await RunPertanyaanActionAsync(
            Sub() DatabaseHelper.AddPertanyaanEdom(kompetensi, teks, aktif),
            "Butir pertanyaan baru berhasil ditambahkan.")
    End Sub

    Private Async Sub btnPSimpan_Click(sender As Object, e As EventArgs) Handles btnPSimpan.Click
        If selectedPertanyaan Is Nothing OrElse Not ValidatePertanyaan() Then Return

        Dim id As Integer = selectedPertanyaan.Id
        Dim kompetensi As String = DirectCast(cmbPKompetensi.SelectedItem, KompetensiOption).Kode
        Dim teks As String = txtPTeks.Text.Trim()
        Dim aktif As Boolean = chkPAktif.Checked

        ' Mengubah isi butir yang sudah dijawab akan mengubah arti jawaban lama, jadi minta konfirmasi.
        If selectedPertanyaan.JumlahJawaban > 0 AndAlso
           (teks <> selectedPertanyaan.Pertanyaan OrElse kompetensi <> selectedPertanyaan.Kompetensi) Then

            Dim confirm As DialogResult = MessageBox.Show(
                $"Butir ini sudah dijawab {selectedPertanyaan.JumlahJawaban} kali. Mengubah teks atau kompetensinya " &
                "akan ikut mengubah arti jawaban yang sudah masuk." & Environment.NewLine & Environment.NewLine &
                "Kalau isinya benar-benar berbeda, lebih baik nonaktifkan butir ini lalu tambah butir baru. Tetap simpan perubahan?",
                "Ubah Butir yang Sudah Dijawab",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If confirm <> DialogResult.Yes Then Return
        End If

        Dim statusBerubah As Boolean = aktif <> selectedPertanyaan.Aktif
        Dim kompetensiBerubah As Boolean = kompetensi <> selectedPertanyaan.Kompetensi
        Dim skorDihitungUlang As Boolean = selectedPertanyaan.JumlahJawaban > 0 AndAlso
            (statusBerubah OrElse (kompetensiBerubah AndAlso (selectedPertanyaan.Aktif OrElse aktif)))

        Dim pesanSukses As String = If(
            skorDihitungUlang,
            "Perubahan butir pertanyaan berhasil disimpan dan skor evaluasi EDOM telah dihitung ulang.",
            "Perubahan butir pertanyaan berhasil disimpan.")

        Await RunPertanyaanActionAsync(
            Sub() DatabaseHelper.UpdatePertanyaanEdom(id, kompetensi, teks, aktif),
            pesanSukses)
    End Sub

    Private Async Sub btnPHapus_Click(sender As Object, e As EventArgs) Handles btnPHapus.Click
        If selectedPertanyaan Is Nothing Then Return

        Dim judulHapus As String = If(selectedPertanyaan.Aktif, $"Hapus butir no. {selectedPertanyaan.Nomor}?", "Hapus butir nonaktif ini?")
        Dim confirm As DialogResult = MessageBox.Show(
            judulHapus & Environment.NewLine & Environment.NewLine &
            selectedPertanyaan.Pertanyaan,
            "Hapus Butir Pertanyaan",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Dim id As Integer = selectedPertanyaan.Id
        Await RunPertanyaanActionAsync(
            Sub() DatabaseHelper.DeletePertanyaanEdom(id),
            "Butir pertanyaan berhasil dihapus.")
    End Sub

    Private Sub btnPKosongkan_Click(sender As Object, e As EventArgs) Handles btnPKosongkan.Click
        populatingGrids = True
        dgvPertanyaan.ClearSelection()
        populatingGrids = False
        ClearPertanyaanForm()
        txtPTeks.Focus()
    End Sub

    Private Function ValidatePertanyaan() As Boolean
        If cmbPKompetensi.SelectedItem Is Nothing Then
            SetPesanPertanyaan("Pilih kompetensi untuk butir ini.", LowProgressColor)
            cmbPKompetensi.Focus()
            Return False
        End If

        If txtPTeks.Text.Trim().Length = 0 Then
            SetPesanPertanyaan("Teks pertanyaan belum diisi.", LowProgressColor)
            txtPTeks.Focus()
            Return False
        End If

        SetPesanPertanyaan("", MutedColor)
        Return True
    End Function

    Private Async Function RunPertanyaanActionAsync(action As Action, pesanSukses As String) As Task
        pnlPertanyaanForm.Enabled = False
        SetPesanPertanyaan("", MutedColor)

        Try
            Await Task.Run(action)
            Await LoadPertanyaanAsync()
            SetPesanPertanyaan(pesanSukses, SuccessColor)
        Catch ex As ArgumentException
            SetPesanPertanyaan(ex.Message, LowProgressColor)
        Catch ex As InvalidOperationException
            SetPesanPertanyaan(ex.Message, LowProgressColor)
        Catch ex As Exception
            SetPesanPertanyaan(DatabaseHelper.DescribeError(ex), LowProgressColor)
        Finally
            pnlPertanyaanForm.Enabled = True
        End Try
    End Function

    Private Sub SetPesanPertanyaan(pesan As String, warna As Color)
        lblPPesan.ForeColor = warna
        lblPPesan.Text = pesan
    End Sub

    Private Sub ClearPertanyaanForm()
        selectedPertanyaan = Nothing
        cmbPKompetensi.SelectedIndex = -1
        txtPTeks.Clear()
        chkPAktif.Checked = True
        SetPesanPertanyaan("", MutedColor)
        btnPSimpan.Enabled = False
        btnPHapus.Enabled = False
    End Sub

    Private Class KompetensiOption
        Public ReadOnly Property Kode As String

        Public Sub New(kode As String)
            Me.Kode = kode
        End Sub

        Public Overrides Function ToString() As String
            Return DatabaseHelper.JudulKompetensi(Kode)
        End Function
    End Class

    ' ---------- Shared ----------

    Private Shared Sub StyleGrid(grid As DataGridView)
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
            .Font = New Font("Segoe UI", 10.0F)
            .Padding = New Padding(10, 0, 0, 0)
        End With
    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        Dim result As DialogResult =
            MessageBox.Show(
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

    Private Sub AdminDashboard_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles MyBase.FormClosed

        If Not loggingOut Then
            Application.Exit()
        End If
    End Sub

    Private Sub AdminDashboard_Disposed(sender As Object, e As EventArgs) Handles MyBase.Disposed
        BoldGridFont.Dispose()
        LinkGridFont.Dispose()
        KelasHintToolTip.Dispose()
    End Sub

End Class

