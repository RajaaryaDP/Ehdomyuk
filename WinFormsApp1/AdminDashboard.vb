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
    Private initializingProgresFilter As Boolean
    Private currentRingkasanProgres As RingkasanProgres
    Private populatingGrids As Boolean
    Private selectedDosenId As Integer?
    Private selectedMkId As Integer?
    Private selectedPertanyaan As PertanyaanAdminItem
    Private ReadOnly MutedColor As Color = Color.FromArgb(108, 117, 125)
    Private ReadOnly SuccessColor As Color = Color.FromArgb(25, 135, 84)

    Public Sub New()
        InitializeComponent()

        StyleGrid(dgvProgres)
        StyleGrid(dgvDosen)
        StyleGrid(dgvMk)
        StyleGrid(dgvPertanyaan)

        ' Teks pertanyaan bisa panjang, jadi baris tabel dibuat menyesuaikan tinggi teks.
        colQTeks.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvPertanyaan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvPertanyaan.DefaultCellStyle.Padding = New Padding(10, 8, 6, 8)

        initializingProgresFilter = True
        For Each p In DatabaseHelper.DaftarPeriodeSemester
            cmbFilterPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
            cmbKelolaPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
        Next
        If cmbFilterPeriode.Items.Count > 0 Then
            cmbFilterPeriode.SelectedIndex = 0
            cmbKelolaPeriode.SelectedIndex = 0
        End If

        cmbFilterProdi.Items.Add("Semua Prodi")
        For Each prodi As String In DatabaseHelper.DaftarProdi
            cmbFilterProdi.Items.Add(prodi)
        Next
        cmbFilterProdi.SelectedIndex = 0
        initializingProgresFilter = False

        For Each kode As String In DatabaseHelper.DaftarKompetensi
            cmbPKompetensi.Items.Add(New KompetensiOption(kode))
        Next
    End Sub

    Private Function SelectedPeriode() As String
        Dim opt = TryCast(cmbFilterPeriode.SelectedItem, PeriodeOption)
        Return If(opt IsNot Nothing, opt.Kode, DatabaseHelper.PeriodeGanjilDefault)
    End Function

    Private Sub SyncPeriodeDropdowns(source As ComboBox)
        Dim chosen = TryCast(source.SelectedItem, PeriodeOption)
        If chosen Is Nothing Then Return

        Dim target As ComboBox = If(source Is cmbFilterPeriode, cmbKelolaPeriode, cmbFilterPeriode)
        initializingProgresFilter = True
        For i As Integer = 0 To target.Items.Count - 1
            Dim opt = TryCast(target.Items(i), PeriodeOption)
            If opt IsNot Nothing AndAlso String.Equals(opt.Kode, chosen.Kode, StringComparison.OrdinalIgnoreCase) Then
                target.SelectedIndex = i
                Exit For
            End If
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
        Await ShowSectionAsync(btnProgres)
    End Sub

    ' ---------- Navigation ----------

    Private Async Sub SidebarMenu_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnProgres.Click, btnKelola.Click, btnPertanyaan.Click

        Await ShowSectionAsync(DirectCast(sender, Button))
    End Sub

    Private Async Function ShowSectionAsync(menu As Button) As Task
        btnProgres.BackColor = If(menu Is btnProgres, ActiveMenuColor, InactiveMenuColor)
        btnKelola.BackColor = If(menu Is btnKelola, ActiveMenuColor, InactiveMenuColor)
        btnPertanyaan.BackColor = If(menu Is btnPertanyaan, ActiveMenuColor, InactiveMenuColor)

        pnlProgres.Visible = menu Is btnProgres
        pnlKelola.Visible = menu Is btnKelola
        pnlPertanyaan.Visible = menu Is btnPertanyaan

        If menu Is btnProgres Then
            Await LoadProgresAsync()
        ElseIf menu Is btnKelola Then
            Await LoadKelolaAsync()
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
    ) Handles cmbFilterPeriode.SelectedIndexChanged, cmbKelolaPeriode.SelectedIndexChanged

        If initializingProgresFilter Then Return
        SyncPeriodeDropdowns(DirectCast(sender, ComboBox))

        If pnlProgres.Visible Then
            Await LoadProgresAsync()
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

        Dim total As Integer = ringkasan.TotalMahasiswa

        If total = 0 Then
            lblProgresSummary.Text = "Belum ada akun mahasiswa, jadi persentase belum bisa dihitung."
        Else
            lblProgresSummary.Text =
                $"{ringkasan.MahasiswaSelesai} dari {total} mahasiswa sudah menyelesaikan semua evaluasi di kelasnya."
        End If

        Dim selectedProdi As String = If(cmbFilterProdi.SelectedItem?.ToString(), "Semua Prodi")
        Dim filterByProdi As Boolean = Not String.IsNullOrWhiteSpace(selectedProdi) AndAlso
            Not String.Equals(selectedProdi, "Semua Prodi", StringComparison.OrdinalIgnoreCase)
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
        populatingGrids = True

        dgvDosen.Rows.Clear()
        For Each item As DosenItem In dosen
            Dim rowIndex As Integer = dgvDosen.Rows.Add(item.Nama, item.Nidn)
            dgvDosen.Rows(rowIndex).Tag = item
        Next

        dgvMk.Rows.Clear()
        For Each item As MataKuliahItem In mataKuliah
            Dim rowIndex As Integer = dgvMk.Rows.Add(item.Nama, item.DosenNama, item.Kelas)
            dgvMk.Rows(rowIndex).Tag = item
        Next

        cmbMkKelas.Items.Clear()
        If daftarKelas IsNot Nothing AndAlso daftarKelas.Count > 0 Then
            cmbMkKelas.Items.AddRange(daftarKelas.Cast(Of Object)().ToArray())
        End If

        cmbMkDosen.Items.Clear()
        cmbMkDosen.Items.AddRange(dosen.ToArray())

        dgvDosen.ClearSelection()
        dgvMk.ClearSelection()
        populatingGrids = False

        ClearDosenForm()
        ClearMkForm()
    End Sub

    ' Empty grids explain what to do instead of showing a blank box.
    Private Sub Grid_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles dgvDosen.Paint, dgvMk.Paint

        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        If grid.Rows.Count > 0 OrElse Not pnlDosenForm.Enabled Then Return

        Dim message As String =
            If(grid Is dgvDosen,
               "Belum ada dosen. Isi nama di atas, lalu klik Tambah dosen.",
               $"Belum ada data mata kuliah pada {DatabaseHelper.LabelPeriode(SelectedPeriode())}.")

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
        btnDosenSimpan.Enabled = True
        btnDosenHapus.Enabled = True
    End Sub

    Private Async Sub btnDosenTambah_Click(sender As Object, e As EventArgs) Handles btnDosenTambah.Click
        If Not ValidateDosen() Then Return

        Dim nama As String = txtDosenNama.Text.Trim()
        Dim nidn As String = txtDosenNidn.Text.Trim()

        Await RunDosenActionAsync(Sub() DatabaseHelper.AddDosen(nama, nidn))
    End Sub

    Private Async Sub btnDosenSimpan_Click(sender As Object, e As EventArgs) Handles btnDosenSimpan.Click
        If Not selectedDosenId.HasValue OrElse Not ValidateDosen() Then Return

        Dim id As Integer = selectedDosenId.Value
        Dim nama As String = txtDosenNama.Text.Trim()
        Dim nidn As String = txtDosenNidn.Text.Trim()

        Await RunDosenActionAsync(Sub() DatabaseHelper.UpdateDosen(id, nama, nidn))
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
        Await RunDosenActionAsync(Sub() DatabaseHelper.DeleteDosen(id))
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

    Private Async Function RunDosenActionAsync(action As Action) As Task
        pnlDosenForm.Enabled = False
        lblDosenError.Text = ""

        Try
            Await Task.Run(action)
            Await LoadKelolaAsync()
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

    Private Sub ClearDosenForm()
        selectedDosenId = Nothing
        txtDosenNama.Clear()
        txtDosenNidn.Clear()
        lblDosenError.Text = ""
        btnDosenSimpan.Enabled = False
        btnDosenHapus.Enabled = False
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
        btnMkSimpan.Enabled = True
        btnMkHapus.Enabled = True
    End Sub

    Private Async Sub btnMkTambah_Click(sender As Object, e As EventArgs) Handles btnMkTambah.Click
        If Not ValidateMk() Then Return

        Dim nama As String = txtMkNama.Text.Trim()
        Dim kelas As String = cmbMkKelas.Text.Trim()
        Dim dosenId As Integer = DirectCast(cmbMkDosen.SelectedItem, DosenItem).Id
        Dim periodeAktif As String = SelectedPeriode()

        Await RunMkActionAsync(Sub() DatabaseHelper.AddMataKuliah(nama, kelas, "", dosenId, periodeAktif))
    End Sub

    Private Async Sub btnMkSimpan_Click(sender As Object, e As EventArgs) Handles btnMkSimpan.Click
        If Not selectedMkId.HasValue OrElse Not ValidateMk() Then Return

        Dim id As Integer = selectedMkId.Value
        Dim nama As String = txtMkNama.Text.Trim()
        Dim kelas As String = cmbMkKelas.Text.Trim()
        Dim dosenId As Integer = DirectCast(cmbMkDosen.SelectedItem, DosenItem).Id
        Dim periodeAktif As String = SelectedPeriode()

        Await RunMkActionAsync(Sub() DatabaseHelper.UpdateMataKuliah(id, nama, kelas, "", dosenId, periodeAktif))
    End Sub

    Private Async Sub btnMkHapus_Click(sender As Object, e As EventArgs) Handles btnMkHapus.Click
        If Not selectedMkId.HasValue Then Return

        Dim confirm As DialogResult = MessageBox.Show(
            $"Hapus mata kuliah {txtMkNama.Text.Trim()}? Data pengisian EDOM untuk mata kuliah ini ikut terhapus.",
            "Hapus Mata Kuliah",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Dim id As Integer = selectedMkId.Value
        Await RunMkActionAsync(Sub() DatabaseHelper.DeleteMataKuliah(id))
    End Sub

    Private Function ValidateMk() As Boolean
        If txtMkNama.Text.Trim().Length = 0 Then
            lblMkError.Text = "Nama mata kuliah belum diisi."
            txtMkNama.Focus()
            Return False
        End If

        If cmbMkKelas.Text.Trim().Length = 0 Then
            lblMkError.Text = "Pilih atau isi kelas mata kuliah (mis. TI 1C, TI 3C, TMD 1A)."
            cmbMkKelas.Focus()
            Return False
        End If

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

    Private Async Function RunMkActionAsync(action As Action) As Task
        pnlMkForm.Enabled = False
        lblMkError.Text = ""

        Try
            Await Task.Run(action)
            Await LoadKelolaAsync()
        Catch ex As Exception
            lblMkError.Text = DatabaseHelper.DescribeError(ex)
        Finally
            pnlMkForm.Enabled = True
        End Try
    End Function

    Private Sub ClearMkForm()
        selectedMkId = Nothing
        txtMkNama.Clear()
        cmbMkKelas.SelectedIndex = -1
        cmbMkKelas.Text = ""
        txtMkRuang.Clear()
        cmbMkDosen.SelectedIndex = -1
        lblMkError.Text = ""
        btnMkSimpan.Enabled = False
        btnMkHapus.Enabled = False
    End Sub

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
            Dim rowIndex As Integer = dgvPertanyaan.Rows.Add(
                item.Nomor,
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
            SetPesanPertanyaan(
                $"Butir no. {item.Nomor} sudah dijawab {item.JumlahJawaban} kali, jadi tidak bisa dihapus. " &
                "Hilangkan centang Aktif lalu Simpan untuk menyembunyikannya.", MutedColor)
        Else
            SetPesanPertanyaan("", MutedColor)
        End If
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

        Await RunPertanyaanActionAsync(
            Sub() DatabaseHelper.UpdatePertanyaanEdom(id, kompetensi, teks, aktif),
            "Perubahan butir pertanyaan berhasil disimpan.")
    End Sub

    Private Async Sub btnPHapus_Click(sender As Object, e As EventArgs) Handles btnPHapus.Click
        If selectedPertanyaan Is Nothing Then Return

        Dim confirm As DialogResult = MessageBox.Show(
            $"Hapus butir no. {selectedPertanyaan.Nomor}?" & Environment.NewLine & Environment.NewLine &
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

End Class

