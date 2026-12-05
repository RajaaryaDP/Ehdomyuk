Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports MySql.Data.MySqlClient

Public Class Form1

    Private ReadOnly BorderIdle As Color = Color.FromArgb(138, 133, 122)
    Private ReadOnly BorderFocus As Color = Color.FromArgb(30, 59, 51)
    Private ReadOnly BorderError As Color = Color.FromArgb(180, 35, 24)
    Private ReadOnly BrandDark As Color = Color.FromArgb(30, 59, 51)
    Private ReadOnly HoverBg As Color = Color.FromArgb(236, 241, 234)
    Private ReadOnly MutedInk As Color = Color.FromArgb(108, 117, 125)

    Private _nimInvalid As Boolean
    Private _passwordInvalid As Boolean
    Private _suppressTextEvents As Boolean
    Private _hoverIndex As Integer = -1

    Private btnSavedDropdown As Button
    Private pnlSavedAccounts As Panel
    Private lstSavedAccounts As ListBox

    Private ReadOnly _savedAccounts As New List(Of RememberedAccountItem)

    Private ReadOnly RememberFolder As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EDOM")

    Private ReadOnly RememberListFile As String =
        Path.Combine(RememberFolder, "remembered_accounts.json")

    Private ReadOnly LegacySingleJsonFile As String =
        Path.Combine(RememberFolder, "remember.json")

    Private ReadOnly LegacyRememberFile As String =
        Path.Combine(RememberFolder, "remember.txt")

    Private Class RememberedAccountItem
        Public Property Username As String = ""
        Public Property DisplayName As String = ""
        Public Property Role As String = ""
        Public Property EncryptedPassword As String = ""
        Public Property LastUsedTicks As Long

        Public Overrides Function ToString() As String
            Return Username
        End Function
    End Class

    Public Sub New()
        InitializeComponent()
        InitializeSavedAccountsDropdown()
        LoadSavedAccountsFromDisk()
        ApplyMostRecentSavedAccount()
    End Sub

    Private Sub InitializeSavedAccountsDropdown()
        btnSavedDropdown = New Button With {
            .Dock = DockStyle.Right,
            .Width = 34,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(84, 90, 86),
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .Text = "▾",
            .Cursor = Cursors.Hand,
            .TabStop = False,
            .UseVisualStyleBackColor = False,
            .Visible = False
        }
        btnSavedDropdown.FlatAppearance.BorderSize = 0
        btnSavedDropdown.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 239, 232)
        btnSavedDropdown.FlatAppearance.MouseDownBackColor = HoverBg

        ' Pastikan tombol panah berada di sisi kanan dalam pnlNimBox tanpa menutupi txtNim
        pnlNimBox.Controls.Add(btnSavedDropdown)
        txtNim.BringToFront()

        pnlSavedAccounts = New Panel With {
            .BackColor = BrandDark,
            .Location = New Point(pnlNimBox.Left, pnlNimBox.Bottom + 2),
            .Size = New Size(pnlNimBox.Width, 100),
            .Padding = New Padding(1),
            .Visible = False
        }

        lstSavedAccounts = New ListBox With {
            .Dock = DockStyle.Fill,
            .BorderStyle = BorderStyle.None,
            .BackColor = Color.White,
            .DrawMode = DrawMode.OwnerDrawFixed,
            .ItemHeight = 48,
            .IntegralHeight = False,
            .Cursor = Cursors.Hand,
            .TabStop = False
        }

        pnlSavedAccounts.Controls.Add(lstSavedAccounts)
        pnlLogin.Controls.Add(pnlSavedAccounts)
        pnlSavedAccounts.BringToFront()

        AddHandler btnSavedDropdown.Click, AddressOf btnSavedDropdown_Click
        AddHandler txtNim.MouseClick, AddressOf txtNim_MouseClick
        AddHandler txtNim.KeyDown, AddressOf txtNim_KeyDown
        AddHandler lstSavedAccounts.DrawItem, AddressOf lstSavedAccounts_DrawItem
        AddHandler lstSavedAccounts.MouseMove, AddressOf lstSavedAccounts_MouseMove
        AddHandler lstSavedAccounts.MouseLeave, AddressOf lstSavedAccounts_MouseLeave
        AddHandler lstSavedAccounts.MouseDown, AddressOf lstSavedAccounts_MouseDown
        AddHandler pnlLogin.MouseDown, Sub() HideSavedAccountsDropdown()
        AddHandler pnlLeft.MouseDown, Sub() HideSavedAccountsDropdown()
        AddHandler txtPassword.Enter, Sub() HideSavedAccountsDropdown()
    End Sub

    ' ---------- Penyimpanan Banyak Akun "Ingat Saya" ----------

    Private Sub LoadSavedAccountsFromDisk()
        _savedAccounts.Clear()

        Try
            If File.Exists(RememberListFile) Then
                Dim json As String = File.ReadAllText(RememberListFile, Encoding.UTF8)
                Dim loaded As List(Of RememberedAccountItem) =
                    JsonSerializer.Deserialize(Of List(Of RememberedAccountItem))(json)

                If loaded IsNot Nothing Then
                    For Each item In loaded
                        If item IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(item.Username) Then
                            item.Username = item.Username.Trim()
                            _savedAccounts.Add(item)
                        End If
                    Next
                End If
            ElseIf File.Exists(LegacySingleJsonFile) Then
                ' Migrasi dari file tunggal remember.json
                Dim json As String = File.ReadAllText(LegacySingleJsonFile, Encoding.UTF8)
                Dim singleItem As RememberedAccountItem =
                    JsonSerializer.Deserialize(Of RememberedAccountItem)(json)

                If singleItem IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(singleItem.Username) Then
                    singleItem.Username = singleItem.Username.Trim()
                    singleItem.LastUsedTicks = DateTime.UtcNow.Ticks
                    _savedAccounts.Add(singleItem)
                    PersistSavedAccountsToDisk()
                End If
                Try : File.Delete(LegacySingleJsonFile) : Catch : End Try
            ElseIf File.Exists(LegacyRememberFile) Then
                Dim legacyUser As String = File.ReadAllText(LegacyRememberFile, Encoding.UTF8).Trim()
                If legacyUser.Length > 0 Then
                    _savedAccounts.Add(New RememberedAccountItem With {
                        .Username = legacyUser,
                        .LastUsedTicks = DateTime.UtcNow.Ticks
                    })
                    PersistSavedAccountsToDisk()
                End If
                Try : File.Delete(LegacyRememberFile) : Catch : End Try
            End If
        Catch
        End Try

        SortSavedAccounts()
        UpdateDropdownArrowVisibility()
    End Sub

    Private Sub SortSavedAccounts()
        _savedAccounts.Sort(Function(a, b) b.LastUsedTicks.CompareTo(a.LastUsedTicks))
    End Sub

    Private Sub PersistSavedAccountsToDisk()
        Try
            If _savedAccounts.Count = 0 Then
                If File.Exists(RememberListFile) Then File.Delete(RememberListFile)
            Else
                Directory.CreateDirectory(RememberFolder)
                Dim json As String = JsonSerializer.Serialize(_savedAccounts)
                File.WriteAllText(RememberListFile, json, Encoding.UTF8)
            End If
        Catch
        End Try
        UpdateDropdownArrowVisibility()
    End Sub

    Private Sub UpdateDropdownArrowVisibility()
        If btnSavedDropdown IsNot Nothing Then
            Dim hasSaved As Boolean = (_savedAccounts.Count > 0)
            btnSavedDropdown.Visible = hasSaved
            pnlNimBox.Padding = New Padding(14, 12, If(hasSaved, 6, 14), 6)
        End If
    End Sub

    Private Shared Function EncryptPassword(password As String) As String
        If String.IsNullOrEmpty(password) Then Return ""
        Try
            Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim cipherBytes As Byte() = ProtectedData.Protect(plainBytes, Nothing, DataProtectionScope.CurrentUser)
            Return Convert.ToBase64String(cipherBytes)
        Catch
            Return ""
        End Try
    End Function

    Private Shared Function DecryptPassword(encrypted As String) As String
        If String.IsNullOrEmpty(encrypted) Then Return ""
        Try
            Dim cipherBytes As Byte() = Convert.FromBase64String(encrypted)
            Dim plainBytes As Byte() = ProtectedData.Unprotect(cipherBytes, Nothing, DataProtectionScope.CurrentUser)
            Return Encoding.UTF8.GetString(plainBytes)
        Catch
            Return ""
        End Try
    End Function

    Private Sub SaveOrRemoveAccountOnLogin(username As String, password As String, role As String, displayName As String)
        Dim cleanUser As String = username.Trim()
        Dim existing As RememberedAccountItem = _savedAccounts.FirstOrDefault(
            Function(a) String.Equals(a.Username, cleanUser, StringComparison.OrdinalIgnoreCase))

        If chkIngatSaya.Checked Then
            If existing Is Nothing Then
                existing = New RememberedAccountItem With {.Username = cleanUser}
                _savedAccounts.Add(existing)
            End If

            existing.Username = cleanUser
            existing.EncryptedPassword = EncryptPassword(password)
            existing.Role = If(role, "").Trim()
            If Not String.IsNullOrWhiteSpace(displayName) Then
                existing.DisplayName = displayName.Trim()
            End If
            existing.LastUsedTicks = DateTime.UtcNow.Ticks
            SortSavedAccounts()
        ElseIf existing IsNot Nothing Then
            _savedAccounts.Remove(existing)
        End If

        PersistSavedAccountsToDisk()
    End Sub

    Private Sub RemoveSavedAccount(item As RememberedAccountItem)
        If item Is Nothing Then Return

        _savedAccounts.RemoveAll(
            Function(a) String.Equals(a.Username, item.Username, StringComparison.OrdinalIgnoreCase))
        PersistSavedAccountsToDisk()

        If String.Equals(txtNim.Text.Trim(), item.Username, StringComparison.OrdinalIgnoreCase) Then
            _suppressTextEvents = True
            txtPassword.Clear()
            chkIngatSaya.Checked = False
            _suppressTextEvents = False
        End If

        If _savedAccounts.Count = 0 Then
            HideSavedAccountsDropdown()
        Else
            ShowSavedAccountsDropdown(filterByInput:=False)
        End If
    End Sub

    Private Sub ApplySavedAccountToInputs(item As RememberedAccountItem)
        If item Is Nothing Then Return

        _suppressTextEvents = True
        txtNim.Text = item.Username
        txtNim.SelectionStart = txtNim.Text.Length
        txtNim.SelectionLength = 0
        txtPassword.Text = DecryptPassword(item.EncryptedPassword)
        chkIngatSaya.Checked = True
        _suppressTextEvents = False

        ClearError()
        HideSavedAccountsDropdown()
    End Sub

    Private Sub ApplyMostRecentSavedAccount()
        If _savedAccounts.Count > 0 Then
            ApplySavedAccountToInputs(_savedAccounts(0))
        Else
            _suppressTextEvents = True
            txtNim.Clear()
            txtPassword.Clear()
            chkIngatSaya.Checked = False
            _suppressTextEvents = False
        End If
    End Sub

    ' ---------- Dropdown Daftar Akun Tersimpan ----------

    Private Sub ShowSavedAccountsDropdown(filterByInput As Boolean)
        If _savedAccounts.Count = 0 Then
            HideSavedAccountsDropdown()
            Return
        End If

        Dim query As String = If(filterByInput, txtNim.Text.Trim(), "")
        Dim items As List(Of RememberedAccountItem)

        If query.Length = 0 Then
            items = _savedAccounts.ToList()
        Else
            items = _savedAccounts.Where(
                Function(a) a.Username.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                            (Not String.IsNullOrEmpty(a.DisplayName) AndAlso
                             a.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList()
        End If

        If items.Count = 0 Then
            HideSavedAccountsDropdown()
            Return
        End If

        lstSavedAccounts.BeginUpdate()
        lstSavedAccounts.Items.Clear()
        For Each acc In items
            lstSavedAccounts.Items.Add(acc)
        Next
        lstSavedAccounts.EndUpdate()

        _hoverIndex = -1
        Dim visibleCount As Integer = Math.Min(items.Count, 4)
        pnlSavedAccounts.Location = New Point(pnlNimBox.Left, pnlNimBox.Bottom + 2)
        pnlSavedAccounts.Width = pnlNimBox.Width
        pnlSavedAccounts.Height = (visibleCount * lstSavedAccounts.ItemHeight) + 2
        pnlSavedAccounts.BringToFront()
        pnlSavedAccounts.Visible = True
    End Sub

    Private Sub HideSavedAccountsDropdown()
        If pnlSavedAccounts IsNot Nothing AndAlso pnlSavedAccounts.Visible Then
            pnlSavedAccounts.Visible = False
            _hoverIndex = -1
        End If
    End Sub

    Private Sub btnSavedDropdown_Click(sender As Object, e As EventArgs)
        If pnlSavedAccounts.Visible Then
            HideSavedAccountsDropdown()
        Else
            txtNim.Focus()
            ShowSavedAccountsDropdown(filterByInput:=False)
        End If
    End Sub

    Private Sub txtNim_MouseClick(sender As Object, e As MouseEventArgs)
        If _savedAccounts.Count > 0 Then
            ShowSavedAccountsDropdown(filterByInput:=False)
        End If
    End Sub

    Private Sub txtNim_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape AndAlso pnlSavedAccounts.Visible Then
            HideSavedAccountsDropdown()
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Down AndAlso _savedAccounts.Count > 0 Then
            If Not pnlSavedAccounts.Visible Then
                ShowSavedAccountsDropdown(filterByInput:=False)
            End If
            If lstSavedAccounts.Items.Count > 0 Then
                Dim nextIdx As Integer = Math.Min(lstSavedAccounts.Items.Count - 1, Math.Max(0, lstSavedAccounts.SelectedIndex + 1))
                lstSavedAccounts.SelectedIndex = nextIdx
                _hoverIndex = nextIdx
                lstSavedAccounts.Invalidate()
            End If
            e.Handled = True
        ElseIf e.KeyCode = Keys.Up AndAlso pnlSavedAccounts.Visible AndAlso lstSavedAccounts.Items.Count > 0 Then
            Dim prevIdx As Integer = Math.Max(0, lstSavedAccounts.SelectedIndex - 1)
            lstSavedAccounts.SelectedIndex = prevIdx
            _hoverIndex = prevIdx
            lstSavedAccounts.Invalidate()
            e.Handled = True
        ElseIf e.KeyCode = Keys.Enter AndAlso pnlSavedAccounts.Visible AndAlso lstSavedAccounts.SelectedIndex >= 0 Then
            Dim chosen = TryCast(lstSavedAccounts.Items(lstSavedAccounts.SelectedIndex), RememberedAccountItem)
            If chosen IsNot Nothing Then
                ApplySavedAccountToInputs(chosen)
                e.SuppressKeyPress = True
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub lstSavedAccounts_MouseMove(sender As Object, e As MouseEventArgs)
        Dim idx As Integer = lstSavedAccounts.IndexFromPoint(e.Location)
        If idx >= lstSavedAccounts.Items.Count Then idx = -1
        If idx <> _hoverIndex Then
            _hoverIndex = idx
            lstSavedAccounts.Invalidate()
        End If
    End Sub

    Private Sub lstSavedAccounts_MouseLeave(sender As Object, e As EventArgs)
        If _hoverIndex <> -1 Then
            _hoverIndex = -1
            lstSavedAccounts.Invalidate()
        End If
    End Sub

    Private Sub lstSavedAccounts_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return

        Dim idx As Integer = lstSavedAccounts.IndexFromPoint(e.Location)
        If idx < 0 OrElse idx >= lstSavedAccounts.Items.Count Then Return

        Dim item As RememberedAccountItem = TryCast(lstSavedAccounts.Items(idx), RememberedAccountItem)
        If item Is Nothing Then Return

        Dim itemRect As Rectangle = lstSavedAccounts.GetItemRectangle(idx)
        Dim deleteRect As New Rectangle(itemRect.Right - 34, itemRect.Top, 34, itemRect.Height)

        If deleteRect.Contains(e.Location) Then
            RemoveSavedAccount(item)
        Else
            ApplySavedAccountToInputs(item)
            btnLogin.Focus()
        End If
    End Sub

    Private Sub lstSavedAccounts_DrawItem(sender As Object, e As DrawItemEventArgs)
        If e.Index < 0 OrElse e.Index >= lstSavedAccounts.Items.Count Then Return

        Dim item As RememberedAccountItem = DirectCast(lstSavedAccounts.Items(e.Index), RememberedAccountItem)
        Dim isHovered As Boolean = (e.Index = _hoverIndex) OrElse ((e.State And DrawItemState.Selected) = DrawItemState.Selected)
        Dim bgColor As Color = If(isHovered, HoverBg, Color.White)

        Using bgBrush As New SolidBrush(bgColor)
            e.Graphics.FillRectangle(bgBrush, e.Bounds)
        End Using

        Using sepPen As New Pen(Color.FromArgb(236, 234, 228), 1)
            e.Graphics.DrawLine(sepPen, e.Bounds.Left + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 12, e.Bounds.Bottom - 1)
        End Using

        Dim roleBadge As String = FormatRoleLabel(item.Role)
        Dim subText As String = If(
            Not String.IsNullOrWhiteSpace(item.DisplayName),
            If(roleBadge.Length > 0, $"{item.DisplayName}  •  {roleBadge}", item.DisplayName),
            If(roleBadge.Length > 0, $"Akun {roleBadge} tersimpan", "Akun tersimpan"))

        Using userFont As New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.5F),
              delFont As New Font("Segoe UI", 11.0F)

            Dim textWidth As Integer = e.Bounds.Width - 52
            Dim topRect As New Rectangle(e.Bounds.Left + 14, e.Bounds.Top + 5, textWidth, 21)
            Dim bottomRect As New Rectangle(e.Bounds.Left + 14, e.Bounds.Top + 25, textWidth, 18)
            Dim delRect As New Rectangle(e.Bounds.Right - 32, e.Bounds.Top, 28, e.Bounds.Height)

            TextRenderer.DrawText(
                e.Graphics, item.Username, userFont, topRect, BrandDark,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)

            TextRenderer.DrawText(
                e.Graphics, subText, subFont, bottomRect, MutedInk,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)

            TextRenderer.DrawText(
                e.Graphics, "×", delFont, delRect, MutedInk,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Shared Function FormatRoleLabel(role As String) As String
        Select Case If(role, "").Trim().ToLowerInvariant()
            Case DatabaseHelper.RoleAdmin : Return "Admin"
            Case DatabaseHelper.RoleDosen : Return "Dosen"
            Case DatabaseHelper.RoleMahasiswa : Return "Mahasiswa"
            Case Else : Return ""
        End Select
    End Function

    ' ---------- Event Form & Validasi Input ----------

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If txtNim.Text.Trim().Length > 0 AndAlso txtPassword.Text.Length > 0 Then
            btnLogin.Focus()
        Else
            txtNim.Focus()
        End If
    End Sub

    Private Sub Form1_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Visible Then
            txtNim.Focus()
        Else
            HideSavedAccountsDropdown()
        End If
    End Sub

    ' Input box border: idle, focused, or invalid.
    Private Sub InputBox_Paint(sender As Object, e As PaintEventArgs) _
        Handles pnlNimBox.Paint, pnlPasswordBox.Paint

        Dim box As Panel = DirectCast(sender, Panel)
        Dim input As TextBox = If(box Is pnlNimBox, txtNim, txtPassword)
        Dim invalid As Boolean = If(box Is pnlNimBox, _nimInvalid, _passwordInvalid)

        Dim color As Color = BorderIdle
        Dim width As Integer = 1

        If invalid Then
            color = BorderError
            width = 2
        ElseIf input.Focused Then
            color = BorderFocus
            width = 2
        End If

        Using pen As New Pen(color, width)
            pen.Alignment = PenAlignment.Inset
            e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1)
        End Using
    End Sub

    Private Sub Input_FocusChanged(sender As Object, e As EventArgs) _
        Handles txtNim.Enter, txtNim.Leave, txtPassword.Enter, txtPassword.Leave

        pnlNimBox.Invalidate()
        pnlPasswordBox.Invalidate()
    End Sub

    Private Sub InputBox_Click(sender As Object, e As EventArgs) _
        Handles pnlNimBox.Click, pnlPasswordBox.Click

        If sender Is pnlNimBox Then
            txtNim.Focus()
            If _savedAccounts.Count > 0 Then
                ShowSavedAccountsDropdown(filterByInput:=False)
            End If
        Else
            HideSavedAccountsDropdown()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub Input_TextChanged(sender As Object, e As EventArgs) _
        Handles txtNim.TextChanged, txtPassword.TextChanged

        If lblError.Visible Then
            ClearError()
        End If

        If _suppressTextEvents OrElse sender IsNot txtNim Then Return

        Dim typed As String = txtNim.Text.Trim()
        Dim exactMatch As RememberedAccountItem = _savedAccounts.FirstOrDefault(
            Function(a) String.Equals(a.Username, typed, StringComparison.OrdinalIgnoreCase))

        _suppressTextEvents = True
        If exactMatch IsNot Nothing Then
            txtPassword.Text = DecryptPassword(exactMatch.EncryptedPassword)
            chkIngatSaya.Checked = True
        Else
            txtPassword.Clear()
        End If
        _suppressTextEvents = False

        If txtNim.Focused AndAlso _savedAccounts.Count > 0 Then
            ShowSavedAccountsDropdown(filterByInput:=True)
        End If
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) _
        Handles chkShowPassword.CheckedChanged

        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub lnkForgotPassword_LinkClicked(
        sender As Object,
        e As LinkLabelLinkClickedEventArgs
    ) Handles lnkForgotPassword.LinkClicked

        HideSavedAccountsDropdown()
        MessageBox.Show(
            "Fitur pemulihan password belum tersedia. Silakan hubungi bagian akademik program studi.",
            "Lupa Password",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        HideSavedAccountsDropdown()
        ClearError()

        Dim nim As String = txtNim.Text.Trim()
        Dim password As String = txtPassword.Text

        If nim.Length = 0 Then
            ShowError("NIM / NIP belum diisi.", nimInvalid:=True, passwordInvalid:=False)
            txtNim.Focus()
            Return
        End If

        If password.Length = 0 Then
            ShowError("Password belum diisi.", nimInvalid:=False, passwordInvalid:=True)
            txtPassword.Focus()
            Return
        End If

        SetBusy(True)

        Dim role As String = Nothing
        Dim displayName As String = ""
        Dim connectionError As String = Nothing

        Try
            Dim loginResult = Await Task.Run(
                Function()
                    Dim r As String = DatabaseHelper.Login(nim, password)
                    Dim nama As String = ""
                    If r IsNot Nothing Then
                        Try
                            If r = DatabaseHelper.RoleDosen Then
                                Dim d = DatabaseHelper.GetDosenByUsername(nim)
                                If d IsNot Nothing Then nama = d.Nama
                            Else
                                Dim p = DatabaseHelper.GetUserProfil(nim)
                                If p IsNot Nothing Then nama = p.Nama
                            End If
                        Catch
                        End Try
                    End If
                    Return (Role:=r, Nama:=nama)
                End Function)

            role = loginResult.Role
            displayName = loginResult.Nama
        Catch ex As Exception
            connectionError = DatabaseHelper.DescribeError(ex)
        End Try

        SetBusy(False)

        If connectionError IsNot Nothing Then
            ShowError(connectionError, nimInvalid:=False, passwordInvalid:=False)
            Return
        End If

        If role Is Nothing Then
            ShowError("NIM / NIP atau password salah.", nimInvalid:=True, passwordInvalid:=True)
            txtPassword.SelectAll()
            txtPassword.Focus()
            Return
        End If

        SaveOrRemoveAccountOnLogin(nim, password, role, displayName)
        OpenDashboard(nim, role)
    End Sub

    Private Sub OpenDashboard(nim As String, role As String)
        HideSavedAccountsDropdown()
        chkShowPassword.Checked = False
        ClearError()

        Dim nextForm As Form

        If role = DatabaseHelper.RoleAdmin Then
            nextForm = New AdminDashboard With {
                .Username = nim,
                .LoginForm = Me
            }
        ElseIf role = DatabaseHelper.RoleDosen Then
            nextForm = New dashboard_dosen With {
                .Username = nim,
                .LoginForm = Me
            }
        Else
            nextForm = New Dashboard With {
                .Username = nim,
                .LoginForm = Me
            }
        End If

        Hide()
        nextForm.Show()
    End Sub

    Private Sub SetBusy(busy As Boolean)
        btnLogin.Enabled = Not busy
        btnLogin.Text = If(busy, "Memeriksa akun...", "Masuk ke EDOM")
        btnLogin.BackColor = If(busy, Color.FromArgb(92, 112, 105), BrandDark)
        txtNim.ReadOnly = busy
        txtPassword.ReadOnly = busy
        If btnSavedDropdown IsNot Nothing Then btnSavedDropdown.Enabled = Not busy
        UseWaitCursor = busy
    End Sub

    Private Sub ShowError(message As String, nimInvalid As Boolean, passwordInvalid As Boolean)
        lblError.Text = message
        lblError.Visible = True
        _nimInvalid = nimInvalid
        _passwordInvalid = passwordInvalid
        pnlNimBox.Invalidate()
        pnlPasswordBox.Invalidate()
    End Sub

    Private Sub ClearError()
        lblError.Text = ""
        lblError.Visible = False
        _nimInvalid = False
        _passwordInvalid = False
        pnlNimBox.Invalidate()
        pnlPasswordBox.Invalidate()
    End Sub

    ' Dipanggil saat Logout: kosongkan kotak input agar siap memilih dari daftar akun tersimpan
    Public Sub PrepareForLogout()
        HideSavedAccountsDropdown()
        chkShowPassword.Checked = False
        ClearError()
        LoadSavedAccountsFromDisk()

        _suppressTextEvents = True
        txtNim.Clear()
        txtPassword.Clear()
        chkIngatSaya.Checked = False
        _suppressTextEvents = False
    End Sub

End Class
