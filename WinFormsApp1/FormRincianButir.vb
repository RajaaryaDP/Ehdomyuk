Imports System.Windows.Forms

' Rata-rata nilai setiap butir instrumen EDOM untuk satu dosen, dikelompokkan per kompetensi.
Public Class FormRincianButir

    Private ReadOnly _dosen As DosenItem
    Private ReadOnly _kelasFilter As String
    Private ReadOnly _mataKuliahFilter As String
    Private ReadOnly _cakupan As String
    Private ReadOnly _periode As String

    Private ReadOnly WarnaUtama As Color = Color.FromArgb(30, 59, 51)
    Private ReadOnly WarnaBarisKompetensi As Color = Color.FromArgb(236, 241, 234)
    Private ReadOnly WarnaCukup As Color = Color.FromArgb(146, 64, 14)
    Private ReadOnly WarnaError As Color = Color.FromArgb(176, 42, 55)
    Private ReadOnly WarnaRedup As Color = Color.FromArgb(108, 117, 125)

    ' Nilai PredikatSkor() untuk butir yang belum punya jawaban.
    Private Const PredikatBelumAda As String = "-"

    Private _hasil As New List(Of RataRataButirItem)

    Public Sub New(
        dosen As DosenItem,
        kelasFilter As String,
        mataKuliahFilter As String,
        cakupan As String,
        Optional periode As String = DatabaseHelper.PeriodeGanjilDefault
    )
        InitializeComponent()

        _dosen = dosen
        _kelasFilter = kelasFilter
        _mataKuliahFilter = mataKuliahFilter
        _cakupan = cakupan
        _periode = If(String.IsNullOrWhiteSpace(periode), DatabaseHelper.PeriodeGanjilDefault, periode.Trim())

        dashboard_dosen.StyleGrid(dgvButir)
        dgvButir.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        colButir.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        colButir.DefaultCellStyle.Padding = New Padding(10, 8, 10, 8)
        For Each col As DataGridViewColumn In {colNo, colResponden, colRataRata}
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        ' Value = teks predikat persis seperti hasil PredikatSkor(); selaras 3 tingkat predikat Fuzzy (Baik, Cukup, Kurang).
        cmbPredikat.Items.AddRange(New Object() {
            New FilterOption("", "Semua predikat"),
            New FilterOption("Baik", "Baik (>= 4.00)"),
            New FilterOption("Cukup", "Cukup (3.00 - 3.99)"),
            New FilterOption("Kurang", "Kurang (< 3.00)"),
            New FilterOption(PredikatBelumAda, "Belum ada jawaban")
        })
        cmbPredikat.SelectedIndex = 0
    End Sub

    Private Async Sub FormRincianButir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim nidnPart As String = If(String.IsNullOrWhiteSpace(_dosen.Nidn), "", $" ({_dosen.Nidn})")
        lblDosen.Text = $"Dosen: {_dosen.Nama}{nidnPart}"
        lblCakupan.Text = $"Cakupan: {_cakupan}"

        lblRingkasan.Text = "Memuat rata-rata nilai per butir..."
        dgvButir.Visible = False

        Dim hasil As List(Of RataRataButirItem)
        Try
            Dim dosenId As Integer = _dosen.Id
            Dim kelas As String = _kelasFilter
            Dim mk As String = _mataKuliahFilter
            Dim periodeAktif As String = _periode
            hasil = Await Task.Run(Function() DatabaseHelper.GetRataRataPerButir(dosenId, kelas, mk, periodeAktif))
        Catch ex As Exception
            TampilkanKosong(DatabaseHelper.DescribeError(ex), isError:=True)
            lblRingkasan.Text = "Data tidak dapat dimuat."
            Return
        End Try

        If IsDisposed Then Return
        Render(hasil)
    End Sub

    Private Sub Render(hasil As List(Of RataRataButirItem))
        _hasil = hasil
        Dim totalJawaban As Integer = hasil.Sum(Function(b) b.Responden)

        If hasil.Count = 0 Then
            lblRingkasan.Text = "Belum ada butir pertanyaan EDOM di database."
            TampilkanKosong("Jalankan database\winforms_login.sql atau hubungi admin untuk mengisi butir instrumen.", isError:=False)
            Return
        End If

        If totalJawaban = 0 Then
            lblRingkasan.Text = "Belum ada jawaban per butir untuk cakupan ini."
            TampilkanKosong(
                "Nilai per butir akan muncul setelah mahasiswa mengisi formulir EDOM per butir." & Environment.NewLine &
                "Pengisian lama hanya menyimpan skor per kompetensi, jadi hanya tampil di kartu Indeks Kinerja.", isError:=False)
            Return
        End If

        Dim responden As Integer = hasil.Max(Function(b) b.Responden)
        Dim rataKeseluruhan As Double = RataRataTertimbang(hasil)
        Dim terjawab = hasil.Where(Function(b) b.Responden > 0).ToList()
        Dim terendah As RataRataButirItem = terjawab.OrderBy(Function(b) b.RataRata).ThenBy(Function(b) b.Nomor).First()
        Dim tertinggi As RataRataButirItem = terjawab.OrderByDescending(Function(b) b.RataRata).ThenBy(Function(b) b.Nomor).First()

        lblRingkasan.Text =
            $"Rata-rata seluruh butir {rataKeseluruhan:0.00} / 5.00 ({PredikatSkor(rataKeseluruhan)}) dari {responden} responden.   " &
            $"Tertinggi: butir {tertinggi.Nomor} ({tertinggi.RataRata:0.00}).   Terendah: butir {terendah.Nomor} ({terendah.RataRata:0.00})."

        ' Tampilkan jumlah butir per predikat di dropdown supaya dosen tahu pilihan mana yang ada isinya.
        For i As Integer = 0 To cmbPredikat.Items.Count - 1
            Dim opt = DirectCast(cmbPredikat.Items(i), FilterOption)
            If opt.Value.Length = 0 Then Continue For
            Dim jumlah As Integer = hasil.Where(Function(b) PredikatButir(b) = opt.Value).Count()
            cmbPredikat.Items(i) = New FilterOption(opt.Value, $"{LabelDasar(opt.DisplayText)} - {jumlah} butir")
        Next
        cmbPredikat.Enabled = True

        RenderTabel()
    End Sub

    ' Mengisi tabel sesuai filter predikat. Baris judul kompetensi hanya muncul jika ada butirnya yang lolos filter,
    ' dan rata-rata kompetensi tetap dihitung dari seluruh butir kompetensi itu (bukan hanya yang tampil).
    Private Sub RenderTabel()
        Dim filter As String = SelectedPredikat()

        dgvButir.SuspendLayout()
        dgvButir.Rows.Clear()
        Dim jumlahTampil As Integer = 0

        For Each grup In _hasil.GroupBy(Function(b) b.Kompetensi.Trim().ToLowerInvariant())
            Dim butirTampil = grup.Where(Function(b) filter.Length = 0 OrElse PredikatButir(b) = filter).ToList()
            If butirTampil.Count = 0 Then Continue For

            Dim rataKompetensi As Double = RataRataTertimbang(grup)
            Dim idxKompetensi As Integer = dgvButir.Rows.Add(
                "",
                DatabaseHelper.JudulKompetensi(grup.Key),
                "",
                If(rataKompetensi > 0, rataKompetensi.ToString("0.00"), "-"),
                PredikatSkor(rataKompetensi))

            With dgvButir.Rows(idxKompetensi).DefaultCellStyle
                .BackColor = WarnaBarisKompetensi
                .SelectionBackColor = WarnaBarisKompetensi
                .ForeColor = WarnaUtama
                .SelectionForeColor = WarnaUtama
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            End With

            For Each butir In butirTampil
                Dim predikatItem As String = PredikatButir(butir)
                Dim idx As Integer = dgvButir.Rows.Add(
                    butir.Nomor,
                    butir.Pertanyaan,
                    butir.Responden,
                    If(butir.Responden > 0, butir.RataRata.ToString("0.00"), "-"),
                    predikatItem)

                If butir.Responden > 0 Then
                    If String.Equals(predikatItem, "Kurang", StringComparison.OrdinalIgnoreCase) Then
                        For Each kolom In {colRataRata.Index, colPredikat.Index}
                            dgvButir.Rows(idx).Cells(kolom).Style.ForeColor = WarnaError
                            dgvButir.Rows(idx).Cells(kolom).Style.SelectionForeColor = WarnaError
                        Next
                    ElseIf String.Equals(predikatItem, "Cukup", StringComparison.OrdinalIgnoreCase) Then
                        dgvButir.Rows(idx).Cells(colPredikat.Index).Style.ForeColor = WarnaCukup
                        dgvButir.Rows(idx).Cells(colPredikat.Index).Style.SelectionForeColor = WarnaCukup
                    ElseIf String.Equals(predikatItem, "Baik", StringComparison.OrdinalIgnoreCase) Then
                        dgvButir.Rows(idx).Cells(colPredikat.Index).Style.ForeColor = WarnaUtama
                        dgvButir.Rows(idx).Cells(colPredikat.Index).Style.SelectionForeColor = WarnaUtama
                    End If
                End If
                jumlahTampil += 1
            Next
        Next

        dgvButir.ResumeLayout()
        dgvButir.ClearSelection()

        lblJumlahTampil.Text = $"Menampilkan {jumlahTampil} dari {_hasil.Count} butir"

        If jumlahTampil = 0 Then
            TampilkanKosong(
                $"Tidak ada butir dengan predikat ""{LabelDasar(DirectCast(cmbPredikat.SelectedItem, FilterOption).DisplayText)}"" untuk cakupan ini." &
                Environment.NewLine & "Pilih predikat lain atau ""Semua predikat"".", isError:=False)
            Return
        End If

        lblKosong.Visible = False
        dgvButir.Visible = True
    End Sub

    Private Sub cmbPredikat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPredikat.SelectedIndexChanged
        If Not cmbPredikat.Enabled OrElse _hasil.Count = 0 Then Return
        RenderTabel()
    End Sub

    Private Function SelectedPredikat() As String
        Dim opt = TryCast(cmbPredikat.SelectedItem, FilterOption)
        Return If(opt Is Nothing, "", opt.Value)
    End Function

    ' "Baik (3.75 - 4.49) - 5 butir" -> "Baik (3.75 - 4.49)"
    Private Shared Function LabelDasar(teks As String) As String
        Dim posisi As Integer = teks.LastIndexOf(" - ", StringComparison.Ordinal)
        Return If(posisi > 0 AndAlso teks.EndsWith(" butir", StringComparison.Ordinal), teks.Substring(0, posisi), teks)
    End Function

    Private Shared Function PredikatButir(butir As RataRataButirItem) As String
        Return PredikatSkor(If(butir.Responden > 0, Math.Round(butir.RataRata, 2), 0))
    End Function

    ' Rata-rata dari semua jawaban (bukan rata-rata dari rata-rata), sehingga butir dengan responden lebih banyak berbobot sesuai.
    Private Shared Function RataRataTertimbang(butir As IEnumerable(Of RataRataButirItem)) As Double
        Dim totalResponden As Integer = butir.Sum(Function(b) b.Responden)
        If totalResponden = 0 Then Return 0
        Return Math.Round(butir.Sum(Function(b) b.RataRata * b.Responden) / totalResponden, 2)
    End Function

    ' Selaras dengan 3 tingkat predikat Fuzzy Tsukamoto (Baik, Cukup, Kurang) pada domain input 1-5:
    ' >= 4.00 Baik, 3.00 - 3.99 Cukup, < 3.00 Kurang.
    Private Shared Function PredikatSkor(skor As Double) As String
        If skor >= 4.0 Then Return "Baik"
        If skor >= 3.0 Then Return "Cukup"
        If skor > 0 Then Return "Kurang"
        Return PredikatBelumAda
    End Function

    Private Sub TampilkanKosong(pesan As String, isError As Boolean)
        lblKosong.Text = pesan
        lblKosong.ForeColor = If(isError, WarnaError, WarnaRedup)
        lblKosong.Visible = True
        dgvButir.Visible = False
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub

End Class
