Imports System.Drawing
Imports System.Windows.Forms

Public Class Dashboard

    Private ReadOnly ActiveMenuColor As Color = Color.FromArgb(114, 142, 109)
    Private ReadOnly InactiveMenuColor As Color = Color.FromArgb(46, 82, 72)

    Public Property Username As String
    Public Property LoginForm As Form1

    Private loggingOut As Boolean
    Private navigating As Boolean
    Private loadingData As Boolean
    Private initializingPeriode As Boolean
    Private currentKelas As String = "TI 3C"
    Private lastTotalTersedia As Integer = -1
    Private ReadOnly headerTooltip As New ToolTip()

    Public Sub New()
        InitializeComponent()

        initializingPeriode = True
        For Each p In DatabaseHelper.DaftarPeriodeSemester
            cmbPeriode.Items.Add(New PeriodeOption(p.Kode, p.Label))
        Next
        If cmbPeriode.Items.Count > 0 Then
            cmbPeriode.SelectedIndex = 0
        End If
        initializingPeriode = False
    End Sub

    Public ReadOnly Property SelectedPeriode As String
        Get
            Dim opt = TryCast(cmbPeriode.SelectedItem, PeriodeOption)
            Return If(opt IsNot Nothing, opt.Kode, DatabaseHelper.PeriodeGanjilDefault)
        End Get
    End Property

    Public Sub SetSelectedPeriode(periode As String)
        initializingPeriode = True
        For i As Integer = 0 To cmbPeriode.Items.Count - 1
            Dim opt = TryCast(cmbPeriode.Items(i), PeriodeOption)
            If opt IsNot Nothing AndAlso String.Equals(opt.Kode, periode, StringComparison.OrdinalIgnoreCase) Then
                cmbPeriode.SelectedIndex = i
                Exit For
            End If
        Next
        initializingPeriode = False
    End Sub

    Private Async Sub Dashboard_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        For Each card As Panel In {cardIpk, cardSemester, cardCourse}
            Dim targetCard As Panel = card
            AddHandler targetCard.Resize, Sub() targetCard.Invalidate()
            AddHandler targetCard.Paint,
                Sub(paintSender As Object, paintArgs As PaintEventArgs)
                    Using borderPen As New Pen(Color.FromArgb(190, 205, 198), 2)
                        paintArgs.Graphics.DrawRectangle(
                            borderPen,
                            0,
                            0,
                            targetCard.Width - 1,
                            targetCard.Height - 1
                        )
                    End Using
                End Sub
        Next

        lblAnnouncement.BorderStyle = BorderStyle.None
        lblAnnouncement.Padding = New Padding(16, 14, 16, 14)
        AddHandler lblAnnouncement.Resize, Sub() lblAnnouncement.Invalidate()
        AddHandler lblAnnouncement.Paint,
            Sub(paintSender As Object, paintArgs As PaintEventArgs)
                Using borderPen As New Pen(Color.FromArgb(215, 224, 219), 1)
                    paintArgs.Graphics.DrawRectangle(
                        borderPen,
                        0,
                        0,
                        lblAnnouncement.Width - 1,
                        lblAnnouncement.Height - 1
                    )
                End Using
            End Sub

        dgvSchedule.RowTemplate.Height = 38
        dgvSchedule.ColumnHeadersHeight = 40
        dgvSchedule.RowHeadersVisible = False
        dgvSchedule.BorderStyle = BorderStyle.None
        dgvSchedule.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvSchedule.GridColor = Color.FromArgb(230, 234, 230)
        dgvSchedule.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 248)

        If String.IsNullOrWhiteSpace(Username) Then
            Username = "Mahasiswa"
        End If

        lblWelcome.Text = $"Selamat datang, {Username}"
        SetActiveMenuButton(btnDashboard)

        Await RefreshDashboardAsync()
    End Sub

    Private Async Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriode.SelectedIndexChanged
        If initializingPeriode Then Return
        Await RefreshDashboardAsync()
    End Sub

    Public Async Function RefreshDashboardAsync() As Task
        If loadingData Then Return
        loadingData = True
        btnRefresh.Enabled = False
        cmbPeriode.Enabled = False

        Try
            Dim periodeAktif As String = SelectedPeriode
            Dim profil As UserProfilItem =
                Await Task.Run(Function() DatabaseHelper.GetUserProfil(Username))

            Dim displayName As String =
                If(String.IsNullOrWhiteSpace(profil.Nama), Username, profil.Nama)
            currentKelas = If(String.IsNullOrWhiteSpace(profil.Kelas), "TI 3C", profil.Kelas)

            lblWelcome.Text = $"Selamat datang, {displayName}"
            lblInfo.Text = $"NIM: {Username}  •  Kelas: {currentKelas}  •  Diperbarui {DateTime.Now:HH.mm.ss}"
            headerTooltip.SetToolTip(lblWelcome, lblWelcome.Text)
            headerTooltip.SetToolTip(lblInfo, lblInfo.Text)

            Await LoadEdomDashboardAsync(periodeAktif)
        Catch ex As Exception
            dgvSchedule.Rows.Clear()
            lblIpkValue.Text = "-"
            lblSemesterValue.Text = "-"
            lblCourseValue.Text = "-"

            MessageBox.Show(
                "Gagal memuat dashboard: " & ex.Message,
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        Finally
            loadingData = False
            btnRefresh.Enabled = True
            cmbPeriode.Enabled = True
            dgvSchedule.ClearSelection()
            dgvSchedule.Invalidate()
        End Try
    End Function

    Public Sub SetActiveMenuButton(activeButton As Button)
        navigating = False
        btnDashboard.BackColor = If(activeButton Is btnDashboard, ActiveMenuColor, InactiveMenuColor)
        Button1.BackColor = If(activeButton Is Button1, ActiveMenuColor, InactiveMenuColor)
    End Sub

    Private Async Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        SetActiveMenuButton(btnDashboard)
        Await RefreshDashboardAsync()
    End Sub

    Private Async Sub btnRefresh_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRefresh.Click

        Await RefreshDashboardAsync()
    End Sub

    Private Sub Button1_Click(
        sender As Object,
        e As EventArgs
    ) Handles Button1.Click

        SetActiveMenuButton(Button1)

        Dim edomForm As New pengisianEdom With {
            .Username = Username,
            .LoginForm = LoginForm,
            .DashboardForm = Me,
            .InitialPeriode = SelectedPeriode,
            .StartPosition = FormStartPosition.Manual,
            .Location = Location,
            .Size = Size,
            .WindowState = WindowState
        }

        navigating = True
        Hide()
        edomForm.Show()
    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        btnLogout.BackColor = Color.FromArgb(176, 42, 55)

        Dim result As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin keluar?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If result <> DialogResult.Yes Then
            btnLogout.BackColor = Color.FromArgb(220, 53, 69)
            Return
        End If

        loggingOut = True

        If LoginForm IsNot Nothing Then
            LoginForm.PrepareForLogout()
            LoginForm.Show()
        End If

        Close()
    End Sub

    Private Sub Dashboard_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles MyBase.FormClosed

        headerTooltip.Dispose()
        If Not loggingOut AndAlso Not navigating Then
            Application.Exit()
        End If
    End Sub

    Private Async Function LoadEdomDashboardAsync(periode As String) As Task
        Dim items As List(Of EdomMahasiswaItem) =
            Await Task.Run(Function() DatabaseHelper.GetEdomMahasiswa(Username, periode))

        dgvSchedule.Rows.Clear()

        Dim totalTersedia As Integer = 0
        Dim totalSudahDiisi As Integer = 0
        Dim totalBelumDiisi As Integer = 0

        For Each item As EdomMahasiswaItem In items
            If Not item.MataKuliahId.HasValue Then
                Continue For
            End If

            totalTersedia += 1

            If item.SudahDievaluasi Then
                totalSudahDiisi += 1
            Else
                totalBelumDiisi += 1

                Dim rowIndex As Integer = dgvSchedule.Rows.Add(
                    item.DosenNama,
                    item.MataKuliahNama,
                    "Belum Dievaluasi",
                    "Isi Evaluasi"
                )

                dgvSchedule.Rows(rowIndex).Tag = item
            End If
        Next

        lastTotalTersedia = totalTersedia
        lblIpkValue.Text = totalTersedia.ToString()
        lblSemesterValue.Text = totalSudahDiisi.ToString()
        lblCourseValue.Text = totalBelumDiisi.ToString()

        dgvSchedule.ClearSelection()
        dgvSchedule.Invalidate()
    End Function

    Private Sub dgvSchedule_Paint(sender As Object, e As PaintEventArgs) Handles dgvSchedule.Paint
        If dgvSchedule.Rows.Count > 0 OrElse loadingData OrElse lastTotalTersedia < 0 Then Return

        Dim emptyMessage As String = If(
            lastTotalTersedia = 0,
            $"Belum ada data perkuliahan atau evaluasi dosen pada {DatabaseHelper.LabelPeriode(SelectedPeriode)}.",
            "Seluruh evaluasi dosen pada periode ini sudah selesai diisi.")

        Dim area As New Rectangle(
            16,
            dgvSchedule.ColumnHeadersHeight + 12,
            Math.Max(100, dgvSchedule.ClientSize.Width - 32),
            Math.Max(40, dgvSchedule.ClientSize.Height - dgvSchedule.ColumnHeadersHeight - 24))

        TextRenderer.DrawText(
            e.Graphics,
            emptyMessage,
            dgvSchedule.Font,
            area,
            Color.FromArgb(108, 117, 125),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
    End Sub

    Private Async Sub dgvSchedule_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvSchedule.CellClick

        If e.RowIndex < 0 OrElse e.ColumnIndex <> 3 Then Return

        Dim item As EdomMahasiswaItem =
            TryCast(dgvSchedule.Rows(e.RowIndex).Tag, EdomMahasiswaItem)

        If item Is Nothing Then Return

        Using dlg As New FormEvaluasiEdom(Username, item)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                Await RefreshDashboardAsync()
            End If
        End Using
    End Sub

End Class
