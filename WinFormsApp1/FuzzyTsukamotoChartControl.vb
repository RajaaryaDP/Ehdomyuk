Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

' Kontrol grafik custom (double-buffered GDI+) untuk memvisualisasikan Fuzzy Tsukamoto
' sesuai edom.py:
'   1. Fuzzifikasi Input (kurva Kurang, Cukup, Baik pada domain 1..5)
'   2. Output Monoton & Defuzzifikasi Z (kurva Kurang, Cukup, Baik pada domain 0..100)
Public Class FuzzyTsukamotoChartControl
    Inherits Control

    Private Class HitTarget
        Public Property Key As String
        Public Property VerticalX As Single
        Public Property VerticalTop As Single
        Public Property VerticalBottom As Single
        Public Property Bounds As RectangleF
        Public Property IsRect As Boolean
        Public Property Priority As Integer
        Public Property TooltipText As String
    End Class

    Private ReadOnly WarnaUtama As Color = Color.FromArgb(30, 59, 51)
    Private ReadOnly WarnaTeks As Color = Color.FromArgb(33, 37, 41)
    Private ReadOnly WarnaRedup As Color = Color.FromArgb(108, 117, 125)
    Private ReadOnly WarnaGrid As Color = Color.FromArgb(232, 230, 224)
    Private ReadOnly WarnaSumbu As Color = Color.FromArgb(195, 192, 184)

    Private ReadOnly WarnaKurang As Color = Color.FromArgb(176, 42, 55)
    Private ReadOnly WarnaCukup As Color = Color.FromArgb(217, 119, 6)
    Private ReadOnly WarnaBaik As Color = Color.FromArgb(25, 135, 84)

    Private ReadOnly WarnaKompetensi As Color() = {
        Color.FromArgb(37, 99, 235),   ' Pedagogik
        Color.FromArgb(124, 58, 237),  ' Profesional
        Color.FromArgb(13, 148, 136),  ' Kepribadian
        Color.FromArgb(234, 88, 12)    ' Sosial
    }

    Private ReadOnly NamaSingkatKompetensi As String() = {"Ped", "Prof", "Kep", "Sos"}

    Private _detail As New FuzzyTsukamotoDetail()
    Private ReadOnly _hitTargets As New List(Of HitTarget)()
    Private _hoverTarget As HitTarget
    Private _hoverKey As String = ""
    Private _hoverPoint As PointF

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Font = New Font("Segoe UI", 8.5F)
    End Sub

    Public Sub SetData(detail As FuzzyTsukamotoDetail)
        _detail = If(detail, New FuzzyTsukamotoDetail())
        _hoverTarget = Nothing
        _hoverKey = ""
        Cursor = Cursors.Default
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        _hitTargets.Clear()

        If Width < 240 OrElse Height < 320 Then Return

        Dim gap As Integer = 18
        Dim topHeight As Integer = (Height - gap) \ 2
        Dim bottomY As Integer = topHeight + gap
        Dim bottomHeight As Integer = Height - bottomY

        DrawInputFuzzification(g, New RectangleF(0, 0, Width, topHeight))
        DrawOutputTsukamoto(g, New RectangleF(0, bottomY, Width, bottomHeight))

        If _hoverTarget IsNot Nothing AndAlso Not String.IsNullOrEmpty(_hoverTarget.TooltipText) Then
            DrawTooltip(g, _hoverPoint, _hoverTarget.TooltipText)
        End If
    End Sub

    ' ---------- Panel Kiri: Fuzzifikasi Input (1 - 5) ----------

    Private Sub DrawInputFuzzification(g As Graphics, bounds As RectangleF)
        Using titleFont As New Font("Segoe UI Semibold", 9.2F, FontStyle.Bold),
              axisFont As New Font("Segoe UI", 8.0F),
              smallFont As New Font("Segoe UI", 7.8F),
              tagFont As New Font("Segoe UI Semibold", 7.6F, FontStyle.Bold)

            Dim headerBottom As Single = DrawPanelHeader(g, bounds, "1. Fuzzifikasi Input (1 - 5)", titleFont, smallFont)

            Dim sampleTickSize As SizeF = g.MeasureString("1,0", axisFont)
            Dim xTickSize As SizeF = g.MeasureString("5", axisFont)
            Dim xTitleText As String = "Rata-rata Skor Kompetensi (1 - 5)"
            Dim xTitleSize As SizeF = g.MeasureString(xTitleText, axisFont)
            Dim cardLine1Size As SizeF = g.MeasureString("Pedagogik: 4,00", smallFont)
            Dim cardLine2Size As SizeF = g.MeasureString("K:0,00  C:0,00  B:0,50", smallFont)

            Dim bottomCardsHeight As Single = cardLine1Size.Height + cardLine2Size.Height + 12.0F
            Dim xAxisAreaHeight As Single = xTickSize.Height + xTitleSize.Height + 10.0F

            Dim plotLeft As Single = bounds.Left + sampleTickSize.Width + 26.0F
            Dim plotTop As Single = headerBottom + 6.0F
            Dim plotRight As Single = bounds.Right - Math.Max(14.0F, xTickSize.Width / 2.0F + 6.0F)
            Dim plotBottom As Single = bounds.Bottom - bottomCardsHeight - xAxisAreaHeight

            Dim plot As New RectangleF(plotLeft, plotTop, Math.Max(80.0F, plotRight - plotLeft), Math.Max(60.0F, plotBottom - plotTop))

            DrawAxesAndGrid(g, bounds, plot, 1.0, 5.0, {1.0, 2.0, 3.0, 4.0, 5.0}, axisFont, xTitleText, "μ")

            ' Isi area lembut & garis kurva keanggotaan persis sesuai edom.py
            FillPolygonPoints(g, plot, 1.0, 5.0, WarnaKurang, 18, {(1.0, 0.0), (1.0, 1.0), (3.0, 0.0)})
            FillPolygonPoints(g, plot, 1.0, 5.0, WarnaCukup, 18, {(2.0, 0.0), (3.0, 1.0), (4.0, 0.0)})
            FillPolygonPoints(g, plot, 1.0, 5.0, WarnaBaik, 18, {(3.0, 0.0), (5.0, 1.0), (5.0, 0.0)})

            DrawCurvePolyline(g, plot, 1.0, 5.0, WarnaKurang, 2.2F, {(1.0, 1.0), (3.0, 0.0), (5.0, 0.0)})
            DrawCurvePolyline(g, plot, 1.0, 5.0, WarnaCukup, 2.2F, {(1.0, 0.0), (2.0, 0.0), (3.0, 1.0), (4.0, 0.0), (5.0, 0.0)})
            DrawCurvePolyline(g, plot, 1.0, 5.0, WarnaBaik, 2.2F, {(1.0, 0.0), (3.0, 0.0), (5.0, 1.0)})

            If Not _detail.HasData OrElse _detail.Inputs Is Nothing OrElse _detail.Inputs.Count = 0 Then
                DrawEmptyOverlay(g, plot, "Belum ada data pengisian EDOM.")
                Return
            End If

            ' Kelompokkan kompetensi yang memiliki posisi X identik/berimpit agar semua warna
            ' garis vertikal tetap terlihat berdampingan dan tooltip menampilkan seluruh kompetensi.
            Dim rawItems As New List(Of (Index As Integer, Input As FuzzyInputKompetensi, Px As Single, Color As Color))()
            For i As Integer = 0 To Math.Min(3, _detail.Inputs.Count - 1)
                Dim inp = _detail.Inputs(i)
                Dim xClamped As Double = Math.Max(1.0, Math.Min(5.0, inp.Skor))
                Dim px As Single = MapX(xClamped, 1.0, 5.0, plot)
                rawItems.Add((i, inp, px, WarnaKompetensi(i)))
            Next

            Dim clusters As New List(Of List(Of (Index As Integer, Input As FuzzyInputKompetensi, Px As Single, Color As Color)))()
            For Each item In rawItems.OrderBy(Function(x) x.Px).ThenBy(Function(x) x.Index)
                Dim matchedCluster As List(Of (Index As Integer, Input As FuzzyInputKompetensi, Px As Single, Color As Color)) = Nothing
                For Each cl In clusters
                    Dim anchorItem = cl(0)
                    Dim sameScoreLabel As Boolean = String.Equals(
                        item.Input.Skor.ToString("0.00"),
                        anchorItem.Input.Skor.ToString("0.00"),
                        StringComparison.Ordinal)
                    Dim dx As Single = Math.Abs(item.Px - anchorItem.Px)
                    If dx <= 1.5F OrElse (sameScoreLabel AndAlso dx <= 3.0F) Then
                        matchedCluster = cl
                        Exit For
                    End If
                Next
                If matchedCluster Is Nothing Then
                    clusters.Add(New List(Of (Index As Integer, Input As FuzzyInputKompetensi, Px As Single, Color As Color)) From {item})
                Else
                    matchedCluster.Add(item)
                End If
            Next

            Dim placedTagRects As New List(Of RectangleF)()
            Dim tagItems As New List(Of (Rect As RectangleF, Text As String, Color As Color, GroupKey As String, ItemKey As String, Tooltip As String))()

            For cIdx As Integer = 0 To clusters.Count - 1
                Dim cluster = clusters(cIdx).OrderBy(Function(x) x.Index).ToList()
                Dim groupPx As Single = CSng(cluster.Average(Function(x) x.Px))
                Dim groupKey As String = "input-group-" & String.Join("-", cluster.Select(Function(x) x.Index.ToString()))
                Dim isGroupHovered As Boolean =
                    String.Equals(_hoverKey, groupKey, StringComparison.Ordinal) OrElse
                    cluster.Any(Function(x) String.Equals(_hoverKey, $"input-tag-{x.Index}", StringComparison.Ordinal))

                If isGroupHovered Then
                    Dim bandHalfW As Single = If(cluster.Count > 1, cluster.Count * 1.1F + 3.0F, 4.0F)
                    Dim bandLeft As Single = Math.Max(plot.Left, groupPx - bandHalfW)
                    Dim bandRight As Single = Math.Min(plot.Right, groupPx + bandHalfW)
                    Using hlBrush As New SolidBrush(Color.FromArgb(24, WarnaUtama))
                        g.FillRectangle(hlBrush, bandLeft, plot.Top, Math.Max(2.0F, bandRight - bandLeft), plot.Height)
                    End Using
                End If

                Dim lineSpacing As Single = If(cluster.Count >= 4, 1.8F, 2.0F)
                Dim halfRibbon As Single = ((cluster.Count - 1) / 2.0F) * lineSpacing
                Dim ribbonCenterX As Single = Math.Max(plot.Left + 1.0F + halfRibbon, Math.Min(plot.Right - 1.0F - halfRibbon, groupPx))
                Dim penWidth As Single = If(isGroupHovered, 2.3F, If(cluster.Count >= 4, 1.6F, 1.8F))
                Dim penAlpha As Integer = If(isGroupHovered, 245, 210)

                For m As Integer = 0 To cluster.Count - 1
                    Dim entry = cluster(m)
                    Dim offset As Single = If(cluster.Count = 1, 0.0F, (m - (cluster.Count - 1) / 2.0F) * lineSpacing)
                    Dim lineX As Single = ribbonCenterX + offset

                    Using pen As New Pen(Color.FromArgb(penAlpha, entry.Color), penWidth)
                        g.DrawLine(pen, lineX, plot.Top, lineX, plot.Bottom)
                    End Using

                    Dim tagText As String = NamaSingkatKompetensi(entry.Index)
                    Dim tagSize As SizeF = g.MeasureString(tagText, tagFont)
                    Dim boxW As Single = CSng(Math.Ceiling(tagSize.Width)) + 10.0F
                    Dim boxH As Single = CSng(Math.Ceiling(tagSize.Height)) + 2.0F
                    Dim tagRect As RectangleF = FindNonOverlappingTagRect(plot, groupPx, boxW, boxH, placedTagRects)
                    placedTagRects.Add(tagRect)

                    Dim itemKey As String = $"input-tag-{entry.Index}"
                    Dim tagTooltip As String = BuildInputClusterTooltip(cluster, If(cluster.Count > 1, entry.Index, -1))
                    tagItems.Add((tagRect, tagText, entry.Color, groupKey, itemKey, tagTooltip))
                Next

                _hitTargets.Add(New HitTarget With {
                    .Key = groupKey,
                    .VerticalX = groupPx,
                    .VerticalTop = plot.Top,
                    .VerticalBottom = plot.Bottom,
                    .TooltipText = BuildInputClusterTooltip(cluster)
                })
            Next

            For Each item In tagItems
                Dim tagHighlighted As Boolean =
                    String.Equals(_hoverKey, item.ItemKey, StringComparison.Ordinal) OrElse
                    String.Equals(_hoverKey, item.GroupKey, StringComparison.Ordinal)
                Using bgBrush As New SolidBrush(Color.FromArgb(If(tagHighlighted, 255, 240), item.Color)),
                      txtBrush As New SolidBrush(Color.White)
                    FillRoundedRect(g, bgBrush, item.Rect, 4.0F)
                    If tagHighlighted Then
                        Using hlPen As New Pen(WarnaUtama, 1.5F)
                            DrawRoundedRect(g, hlPen, item.Rect, 4.0F)
                        End Using
                    End If
                    g.DrawString(item.Text, tagFont, txtBrush, item.Rect.Left + 5.0F, item.Rect.Top + 1.0F)
                End Using

                _hitTargets.Add(New HitTarget With {
                    .Key = item.ItemKey,
                    .IsRect = True,
                    .Priority = 1,
                    .Bounds = item.Rect,
                    .TooltipText = item.Tooltip
                })
            Next

            ' Ringkasan 4 kolom di bawah plot atas agar lebar penuh dan rapi
            Dim stripTop As Single = plot.Bottom + xAxisAreaHeight + 2.0F
            Dim colW As Single = (bounds.Width - 8.0F) / 4.0F
            For i As Integer = 0 To Math.Min(3, _detail.Inputs.Count - 1)
                Dim inp = _detail.Inputs(i)
                Dim bx As Single = bounds.Left + 4.0F + (i * colW)
                Dim by As Single = stripTop

                Using cardBg As New SolidBrush(Color.FromArgb(248, 249, 247)),
                      cardBorder As New Pen(WarnaGrid, 1.0F),
                      barBrush As New SolidBrush(WarnaKompetensi(i)),
                      nameBrush As New SolidBrush(WarnaTeks),
                      muBrush As New SolidBrush(WarnaRedup)

                    Dim cardRect As New RectangleF(bx, by, colW - 8.0F, bottomCardsHeight - 4.0F)
                    FillRoundedRect(g, cardBg, cardRect, 6.0F)
                    DrawRoundedRect(g, cardBorder, cardRect, 6.0F)

                    g.FillRectangle(barBrush, cardRect.Left + 10.0F, cardRect.Top + 7.0F, 4.0F, cardLine1Size.Height - 2.0F)
                    g.DrawString($"{inp.Nama}: {inp.Skor:0.00}", smallFont, nameBrush, cardRect.Left + 20.0F, cardRect.Top + 5.0F)
                    g.DrawString($"K:{inp.MuKurang:0.00}  C:{inp.MuCukup:0.00}  B:{inp.MuBaik:0.00}", smallFont, muBrush, cardRect.Left + 10.0F, cardRect.Top + cardLine1Size.Height + 7.0F)
                End Using
            Next
        End Using
    End Sub

    ' ---------- Panel Kanan: Output Monoton & Defuzzifikasi Tsukamoto (0 - 100) ----------

    Private Sub DrawOutputTsukamoto(g As Graphics, bounds As RectangleF)
        Using titleFont As New Font("Segoe UI Semibold", 9.2F, FontStyle.Bold),
              axisFont As New Font("Segoe UI", 8.0F),
              smallFont As New Font("Segoe UI", 7.8F),
              badgeFont As New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)

            Dim headerBottom As Single = DrawPanelHeader(g, bounds, "2. Output Monoton & Defuzzifikasi (0 - 100)", titleFont, smallFont, showRuleDotLegend:=True)

            Dim sampleTickSize As SizeF = g.MeasureString("1,0", axisFont)
            Dim xTickSize As SizeF = g.MeasureString("100", axisFont)
            Dim xTitleText As String = "Nilai Output Z (0 - 100)"
            Dim xTitleSize As SizeF = g.MeasureString(xTitleText, axisFont)
            Dim lineSize As SizeF = g.MeasureString("Z = 83,38", smallFont)

            Dim bottomCardsHeight As Single = (lineSize.Height * 2.0F) + 18.0F
            Dim xAxisAreaHeight As Single = xTickSize.Height + xTitleSize.Height + 10.0F

            Dim plotLeft As Single = bounds.Left + sampleTickSize.Width + 26.0F
            Dim plotTop As Single = headerBottom + 6.0F
            Dim plotRight As Single = bounds.Right - Math.Max(16.0F, xTickSize.Width / 2.0F + 6.0F)
            Dim plotBottom As Single = bounds.Bottom - bottomCardsHeight - xAxisAreaHeight

            Dim plot As New RectangleF(plotLeft, plotTop, Math.Max(80.0F, plotRight - plotLeft), Math.Max(60.0F, plotBottom - plotTop))

            ' Shading zona predikat: <50 Kurang, 50..75 Cukup, >=75 Baik
            DrawZoneBandX(g, plot, 0.0, 50.0, Color.FromArgb(12, WarnaKurang))
            DrawZoneBandX(g, plot, 50.0, 75.0, Color.FromArgb(12, WarnaCukup))
            DrawZoneBandX(g, plot, 75.0, 100.0, Color.FromArgb(12, WarnaBaik))

            DrawAxesAndGrid(g, bounds, plot, 0.0, 100.0, {0.0, 25.0, 50.0, 75.0, 100.0}, axisFont, xTitleText, "α")

            ' Kurva output monoton persis sesuai edom.py:
            ' Kurang: 1 di z<=25, turun ke 0 di z=50 (z = 50 - 25*alpha)
            ' Cukup : 0 di z=50, naik ke 1 di z=75 (z = 50 + 25*alpha)
            ' Baik  : 0 di z=75, naik ke 1 di z=100 (z = 75 + 25*alpha)
            DrawCurvePolyline(g, plot, 0.0, 100.0, WarnaKurang, 2.2F, {(0.0, 1.0), (25.0, 1.0), (50.0, 0.0)})
            DrawCurvePolyline(g, plot, 0.0, 100.0, WarnaCukup, 2.2F, {(50.0, 0.0), (75.0, 1.0)})
            DrawCurvePolyline(g, plot, 0.0, 100.0, WarnaBaik, 2.2F, {(75.0, 0.0), (100.0, 1.0)})

            If Not _detail.HasData Then
                DrawEmptyOverlay(g, plot, "Menunggu data pengisian EDOM.")
                Return
            End If

            ' Garis siku tipis solid + titik/dot marker visual interaktif untuk setiap aturan aktif
            Dim aturanAktif = If(_detail.AturanAktif, New List(Of FuzzyAturanAktif)())
            Dim grouped = aturanAktif _
                .GroupBy(Function(r) $"{r.Kesimpulan}|{Math.Round(r.Z, 2):0.00}|{Math.Round(r.Alpha, 4):0.0000}") _
                .ToList()

            Dim ruleMarkers As New List(Of (Key As String, Px As Single, Py As Single, Color As Color, IsHovered As Boolean))()

            For Each grp In grouped
                Dim firstRule = grp.First()
                Dim col As Color = WarnaByLabel(firstRule.Kesimpulan)
                Dim px As Single = MapX(firstRule.Z, 0.0, 100.0, plot)
                Dim py As Single = MapY(firstRule.Alpha, 0.0, 1.0, plot)
                Dim ruleKey As String = "rule|" & grp.Key
                Dim isRuleHovered As Boolean = String.Equals(_hoverKey, ruleKey, StringComparison.Ordinal)

                Using pen As New Pen(Color.FromArgb(If(isRuleHovered, 225, 135), col), If(isRuleHovered, 2.0F, 1.3F))
                    g.DrawLine(pen, plot.Left, py, px, py)
                    g.DrawLine(pen, px, py, px, plot.Bottom)
                End Using

                ruleMarkers.Add((ruleKey, px, py, col, isRuleHovered))

                Dim rulesList = grp.Take(4).Select(Function(r) $"R{r.Nomor:00} [{r.KondisiSingkat}]").ToList()
                Dim extra As String = If(grp.Count() > 4, $" (+{grp.Count() - 4} aturan lain)", "")
                _hitTargets.Add(New HitTarget With {
                    .Key = ruleKey,
                    .IsRect = True,
                    .Priority = 2,
                    .Bounds = New RectangleF(px - 9.0F, py - 9.0F, 18.0F, 18.0F),
                    .TooltipText =
                        $"Kesimpulan: {Capitalize(firstRule.Kesimpulan)} (α = {firstRule.Alpha:0.0000}, z = {firstRule.Z:0.00}){Environment.NewLine}" &
                        $"Aturan: {String.Join(", ", rulesList)}{extra}"
                })
            Next

            ' Garis vertikal tegas hasil Defuzzifikasi Z akhir
            Dim zClamped As Double = Math.Max(0.0, Math.Min(100.0, _detail.NilaiZ))
            Dim zx As Single = MapX(zClamped, 0.0, 100.0, plot)
            Dim isZHovered As Boolean = String.Equals(_hoverKey, "output-z", StringComparison.Ordinal)

            Using zPen As New Pen(WarnaUtama, If(isZHovered, 3.0F, 2.5F))
                g.DrawLine(zPen, zx, plot.Top, zx, plot.Bottom)
            End Using

            ' Gambar titik/dot marker visual aturan aktif di atas garis siku & garis Z agar selalu jelas
            For Each mk In ruleMarkers
                If mk.IsHovered Then
                    Using glowBrush As New SolidBrush(Color.FromArgb(55, mk.Color)),
                          haloBrush As New SolidBrush(Color.White),
                          fillBrush As New SolidBrush(mk.Color),
                          ringPen As New Pen(mk.Color, 1.6F)
                        g.FillEllipse(glowBrush, mk.Px - 9.0F, mk.Py - 9.0F, 18.0F, 18.0F)
                        g.FillEllipse(haloBrush, mk.Px - 6.5F, mk.Py - 6.5F, 13.0F, 13.0F)
                        g.DrawEllipse(ringPen, mk.Px - 6.5F, mk.Py - 6.5F, 13.0F, 13.0F)
                        g.FillEllipse(fillBrush, mk.Px - 4.6F, mk.Py - 4.6F, 9.2F, 9.2F)
                    End Using
                Else
                    Using haloBrush As New SolidBrush(Color.White),
                          fillBrush As New SolidBrush(mk.Color),
                          ringPen As New Pen(Color.FromArgb(165, mk.Color), 1.1F)
                        g.FillEllipse(haloBrush, mk.Px - 5.5F, mk.Py - 5.5F, 11.0F, 11.0F)
                        g.DrawEllipse(ringPen, mk.Px - 5.5F, mk.Py - 5.5F, 11.0F, 11.0F)
                        g.FillEllipse(fillBrush, mk.Px - 3.8F, mk.Py - 3.8F, 7.6F, 7.6F)
                    End Using
                End If
            Next

            Dim callout As String = $"Z = {_detail.NilaiZ:0.00} ({_detail.Predikat})"
            Dim calloutSize As SizeF = g.MeasureString(callout, badgeFont)
            Dim boxW As Single = CSng(Math.Ceiling(calloutSize.Width)) + 12.0F
            Dim boxH As Single = CSng(Math.Ceiling(calloutSize.Height)) + 4.0F
            Dim markerAvoidRects = ruleMarkers.Select(Function(m) New RectangleF(m.Px - 8.5F, m.Py - 8.5F, 17.0F, 17.0F)).ToList()
            Dim boxRect As RectangleF = FindZCalloutRect(plot, zx, boxW, boxH, markerAvoidRects)

            Using boxBrush As New SolidBrush(WarnaUtama),
                  txtBrush As New SolidBrush(Color.White)
                FillRoundedRect(g, boxBrush, boxRect, 5.0F)
                If isZHovered Then
                    Using hlPen As New Pen(Color.FromArgb(114, 142, 109), 1.5F)
                        DrawRoundedRect(g, hlPen, boxRect, 5.0F)
                    End Using
                End If
                g.DrawString(callout, badgeFont, txtBrush, boxRect.Left + 6.0F, boxRect.Top + 2.0F)
            End Using

            Dim zTooltip As String =
                $"Hasil Defuzzifikasi Z Akhir = {_detail.NilaiZ:0.00} ({_detail.Predikat}){Environment.NewLine}" &
                $"Z = Σ(α·z) / Σα = {_detail.TotalAlphaZ:0.00} / {_detail.TotalAlpha:0.0000} ({aturanAktif.Count} aturan aktif)"

            _hitTargets.Add(New HitTarget With {
                .Key = "output-z",
                .IsRect = True,
                .Priority = 1,
                .Bounds = boxRect,
                .TooltipText = zTooltip
            })

            _hitTargets.Add(New HitTarget With {
                .Key = "output-z",
                .VerticalX = zx,
                .VerticalTop = plot.Top,
                .VerticalBottom = plot.Bottom,
                .TooltipText = zTooltip
            })

            ' Ringkasan 2 baris di bawah plot kanan
            Dim stripTop As Single = plot.Bottom + xAxisAreaHeight + 2.0F
            Dim rowH As Single = lineSize.Height + 5.0F

            Using txtBrush As New SolidBrush(WarnaTeks),
                  mutedBrush As New SolidBrush(WarnaRedup)
                g.DrawString(
                    $"Hasil Akhir: Z = {_detail.NilaiZ:0.00} ({_detail.Predikat})  •  {aturanAktif.Count}/81 aturan aktif",
                    smallFont, txtBrush, bounds.Left + 4.0F, stripTop)
                g.DrawString(
                    $"Σα = {_detail.TotalAlpha:0.000}  |  Σ(α·z) = {_detail.TotalAlphaZ:0.00}  |  Z = Σ(α·z) / Σα",
                    smallFont, mutedBrush, bounds.Left + 4.0F, stripTop + rowH)
            End Using
        End Using
    End Sub

    ' ---------- Helper Bersama ----------

    Private Function DrawPanelHeader(
        g As Graphics,
        bounds As RectangleF,
        titleText As String,
        titleFont As Font,
        legendFont As Font,
        Optional showRuleDotLegend As Boolean = False
    ) As Single
        Dim titleSize As SizeF = g.MeasureString(titleText, titleFont)
        Using titleBrush As New SolidBrush(WarnaUtama)
            g.DrawString(titleText, titleFont, titleBrush, bounds.Left + 4.0F, bounds.Top + 2.0F)
        End Using

        Dim legendItems As New List(Of (Text As String, Clr As Color, IsDot As Boolean)) From {
            ("Kurang", WarnaKurang, False),
            ("Cukup", WarnaCukup, False),
            ("Baik", WarnaBaik, False)
        }
        If showRuleDotLegend Then
            legendItems.Add(("Titik aturan aktif", WarnaUtama, True))
        End If

        Dim legendPad As Single = 10.0F
        Dim lineW As Single = 12.0F
        Dim dotW As Single = 9.0F
        Dim totalLegendW As Single = 0
        Dim legendSizes(legendItems.Count - 1) As SizeF
        For i As Integer = 0 To legendItems.Count - 1
            legendSizes(i) = g.MeasureString(legendItems(i).Text, legendFont)
            Dim iconW As Single = If(legendItems(i).IsDot, dotW, lineW)
            totalLegendW += iconW + 4.0F + CSng(Math.Ceiling(legendSizes(i).Width)) + If(i < legendItems.Count - 1, legendPad, 0)
        Next

        Dim legendY As Single = bounds.Top + 3.0F
        Dim legendX As Single = bounds.Right - totalLegendW - 16.0F
        If legendX < bounds.Left + titleSize.Width + 10.0F Then
            legendX = bounds.Left + 4.0F
            legendY = bounds.Top + titleSize.Height + 3.0F
        End If

        Dim cx As Single = legendX
        For i As Integer = 0 To legendItems.Count - 1
            Dim item = legendItems(i)
            Dim midY As Single = legendY + (legendSizes(i).Height / 2.0F)
            Dim iconW As Single = If(item.IsDot, dotW, lineW)
            Using b As New SolidBrush(WarnaTeks)
                If item.IsDot Then
                    Dim dotCx As Single = cx + dotW / 2.0F
                    Using haloBrush As New SolidBrush(Color.White),
                          ringPen As New Pen(Color.FromArgb(170, item.Clr), 1.1F),
                          dotBrush As New SolidBrush(item.Clr)
                        g.FillEllipse(haloBrush, dotCx - 4.5F, midY - 4.5F, 9.0F, 9.0F)
                        g.DrawEllipse(ringPen, dotCx - 4.5F, midY - 4.5F, 9.0F, 9.0F)
                        g.FillEllipse(dotBrush, dotCx - 3.0F, midY - 3.0F, 6.0F, 6.0F)
                    End Using
                Else
                    Using p As New Pen(item.Clr, 2.2F)
                        g.DrawLine(p, cx, midY, cx + lineW, midY)
                    End Using
                End If
                g.DrawString(item.Text, legendFont, b, cx + iconW + 4.0F, legendY)
            End Using
            cx += iconW + 4.0F + CSng(Math.Ceiling(legendSizes(i).Width)) + legendPad
        Next

        Return Math.Max(bounds.Top + titleSize.Height + 4.0F, legendY + legendSizes(0).Height + 4.0F)
    End Function

    Private Shared Function BuildInputClusterTooltip(
        cluster As List(Of (Index As Integer, Input As FuzzyInputKompetensi, Px As Single, Color As Color)),
        Optional highlightIndex As Integer = -1
    ) As String
        If cluster.Count = 1 Then
            Dim inp = cluster(0).Input
            Return $"{inp.Nama} (Rata-rata: {inp.Skor:0.00}){Environment.NewLine}" &
                   $"μ Kurang = {inp.MuKurang:0.000}  |  μ Cukup = {inp.MuCukup:0.000}  |  μ Baik = {inp.MuBaik:0.000}"
        End If

        Dim firstScoreText As String = cluster(0).Input.Skor.ToString("0.00")
        Dim allSameScore As Boolean = cluster.All(Function(c) String.Equals(c.Input.Skor.ToString("0.00"), firstScoreText, StringComparison.Ordinal))
        Dim lines As New List(Of String)()
        If allSameScore Then
            lines.Add($"{cluster.Count} Kompetensi dengan Skor Sama ({firstScoreText}):")
        Else
            lines.Add($"{cluster.Count} Kompetensi di Posisi Berdekatan:")
        End If

        For Each item In cluster
            Dim inp = item.Input
            Dim bullet As String = If(item.Index = highlightIndex, "▸ ", "• ")
            lines.Add($"{bullet}{inp.Nama} (Rata-rata: {inp.Skor:0.00})")
            lines.Add($"   μ Kurang = {inp.MuKurang:0.000}  |  μ Cukup = {inp.MuCukup:0.000}  |  μ Baik = {inp.MuBaik:0.000}")
        Next

        Return String.Join(Environment.NewLine, lines)
    End Function

    Private Shared Function FindNonOverlappingTagRect(
        plot As RectangleF,
        centerX As Single,
        boxW As Single,
        boxH As Single,
        placedRects As List(Of RectangleF)
    ) As RectangleF
        Dim baseX As Single = Math.Max(plot.Left + 2.0F, Math.Min(plot.Right - boxW - 2.0F, centerX - boxW / 2.0F))
        Dim maxTagY As Single = Math.Max(plot.Top + 4.0F, plot.Bottom - boxH - 2.0F)
        Dim candidateXs As Single() = {
            baseX,
            Math.Max(plot.Left + 2.0F, Math.Min(plot.Right - boxW - 2.0F, centerX + 6.0F)),
            Math.Max(plot.Left + 2.0F, Math.Min(plot.Right - boxW - 2.0F, centerX - boxW - 6.0F))
        }

        For Each cx In candidateXs
            Dim tagY As Single = plot.Top + 4.0F
            While tagY <= maxTagY
                Dim candidate As New RectangleF(cx, tagY, boxW, boxH)
                Dim padded As New RectangleF(candidate.X - 3.0F, candidate.Y - 2.0F, candidate.Width + 6.0F, candidate.Height + 4.0F)
                If Not placedRects.Any(Function(r) r.IntersectsWith(padded)) Then
                    Return candidate
                End If
                tagY += boxH + 4.0F
            End While
        Next

        Return New RectangleF(baseX, maxTagY, boxW, boxH)
    End Function

    Private Shared Function FindZCalloutRect(
        plot As RectangleF,
        zx As Single,
        boxW As Single,
        boxH As Single,
        avoidRects As List(Of RectangleF)
    ) As RectangleF
        Dim topY As Single = plot.Top + 4.0F
        Dim bottomY As Single = Math.Max(topY, plot.Bottom - boxH - 6.0F)
        Dim clampX = Function(rawX As Single) Math.Max(plot.Left + 2.0F, Math.Min(plot.Right - boxW - 2.0F, rawX))

        Dim candidates As New List(Of RectangleF) From {
            New RectangleF(clampX(zx - boxW / 2.0F), topY, boxW, boxH)
        }
        If zx - boxW - 10.0F >= plot.Left + 2.0F Then
            candidates.Add(New RectangleF(zx - boxW - 10.0F, topY, boxW, boxH))
        End If
        If zx + 10.0F + boxW <= plot.Right - 2.0F Then
            candidates.Add(New RectangleF(zx + 10.0F, topY, boxW, boxH))
        End If
        If zx - boxW - 10.0F >= plot.Left + 2.0F Then
            candidates.Add(New RectangleF(zx - boxW - 10.0F, bottomY, boxW, boxH))
        End If
        If zx + 10.0F + boxW <= plot.Right - 2.0F Then
            candidates.Add(New RectangleF(zx + 10.0F, bottomY, boxW, boxH))
        End If

        For Each cand In candidates
            If Not avoidRects.Any(Function(r) r.IntersectsWith(cand)) Then
                Return cand
            End If
        Next

        Return candidates(0)
    End Function

    Private Sub DrawAxesAndGrid(
        g As Graphics,
        bounds As RectangleF,
        plot As RectangleF,
        minX As Double,
        maxX As Double,
        xTicks As Double(),
        axisFont As Font,
        xTitle As String,
        yTitle As String
    )
        Using gridPen As New Pen(WarnaGrid, 1.0F),
              axisPen As New Pen(WarnaSumbu, 1.2F),
              axisBrush As New SolidBrush(WarnaRedup)

            For Each yVal As Double In {0.0, 0.25, 0.5, 0.75, 1.0}
                Dim py As Single = MapY(yVal, 0.0, 1.0, plot)
                g.DrawLine(gridPen, plot.Left, py, plot.Right, py)
                If yVal = 0.0 OrElse yVal = 0.5 OrElse yVal = 1.0 Then
                    Dim lbl As String = yVal.ToString("0.0")
                    Dim sz As SizeF = g.MeasureString(lbl, axisFont)
                    g.DrawString(lbl, axisFont, axisBrush, plot.Left - sz.Width - 6.0F, py - sz.Height / 2.0F)
                End If
            Next

            Dim yTitleSize As SizeF = g.MeasureString(yTitle, axisFont)
            g.DrawString(yTitle, axisFont, axisBrush, bounds.Left + 4.0F, plot.Top + (plot.Height - yTitleSize.Height) / 2.0F)

            Dim maxTickH As Single = 0
            For Each xVal As Double In xTicks
                Dim px As Single = MapX(xVal, minX, maxX, plot)
                g.DrawLine(gridPen, px, plot.Top, px, plot.Bottom)
                Dim lbl As String = xVal.ToString("0")
                Dim sz As SizeF = g.MeasureString(lbl, axisFont)
                maxTickH = Math.Max(maxTickH, sz.Height)
                g.DrawString(lbl, axisFont, axisBrush, px - sz.Width / 2.0F, plot.Bottom + 4.0F)
            Next

            Dim xTitleSize As SizeF = g.MeasureString(xTitle, axisFont)
            g.DrawString(xTitle, axisFont, axisBrush, plot.Left + (plot.Width - xTitleSize.Width) / 2.0F, plot.Bottom + maxTickH + 5.0F)

            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom)
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom)
        End Using
    End Sub

    Private Sub DrawCurvePolyline(
        g As Graphics,
        plot As RectangleF,
        minX As Double,
        maxX As Double,
        clr As Color,
        width As Single,
        coords As (X As Double, Y As Double)()
    )
        Dim pts = coords.Select(Function(c) New PointF(MapX(c.X, minX, maxX, plot), MapY(c.Y, 0.0, 1.0, plot))).ToArray()
        Using pen As New Pen(clr, width)
            g.DrawLines(pen, pts)
        End Using
    End Sub

    Private Sub FillPolygonPoints(
        g As Graphics,
        plot As RectangleF,
        minX As Double,
        maxX As Double,
        clr As Color,
        alpha As Integer,
        coords As (X As Double, Y As Double)()
    )
        Dim pts = coords.Select(Function(c) New PointF(MapX(c.X, minX, maxX, plot), MapY(c.Y, 0.0, 1.0, plot))).ToArray()
        Using brush As New SolidBrush(Color.FromArgb(alpha, clr))
            g.FillPolygon(brush, pts)
        End Using
    End Sub

    Private Sub DrawZoneBandX(g As Graphics, plot As RectangleF, xStart As Double, xEnd As Double, clr As Color)
        Dim lx As Single = MapX(xStart, 0.0, 100.0, plot)
        Dim rx As Single = MapX(xEnd, 0.0, 100.0, plot)
        Using b As New SolidBrush(clr)
            g.FillRectangle(b, lx, plot.Top, rx - lx, plot.Height)
        End Using
    End Sub

    Private Sub DrawEmptyOverlay(g As Graphics, plot As RectangleF, message As String)
        Using fnt As New Font("Segoe UI", 9.0F, FontStyle.Italic),
              b As New SolidBrush(WarnaRedup),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(message, fnt, b, plot, sf)
        End Using
    End Sub

    Private Sub DrawTooltip(g As Graphics, anchor As PointF, text As String)
        Using fnt As New Font("Segoe UI", 8.2F)
            Dim sz As SizeF = g.MeasureString(text, fnt)
            Dim padX As Single = 10
            Dim padY As Single = 7
            Dim w As Single = CSng(Math.Ceiling(sz.Width)) + padX * 2
            Dim h As Single = CSng(Math.Ceiling(sz.Height)) + padY * 2

            Dim x As Single = anchor.X + 12
            If x + w > Width - 6 Then x = anchor.X - w - 12
            If x < 6 Then x = 6
            If x + w > Width - 6 Then x = Math.Max(6.0F, Width - w - 6.0F)

            Dim y As Single = anchor.Y - h - 10
            If y < 6 Then y = anchor.Y + 14
            If y + h > Height - 6 Then y = Math.Max(6.0F, Height - h - 6.0F)

            Dim rect As New RectangleF(x, y, w, h)
            Using bg As New SolidBrush(Color.FromArgb(245, 30, 59, 51)),
                  border As New Pen(Color.FromArgb(114, 142, 109), 1.0F),
                  txtBrush As New SolidBrush(Color.White)
                FillRoundedRect(g, bg, rect, 6)
                DrawRoundedRect(g, border, rect, 6)
                g.DrawString(text, fnt, txtBrush, rect.Left + padX, rect.Top + padY)
            End Using
        End Using
    End Sub

    Private Shared Sub FillRoundedRect(g As Graphics, brush As Brush, rect As RectangleF, radius As Single)
        Using path As GraphicsPath = CreateRoundedPath(rect, radius)
            g.FillPath(brush, path)
        End Using
    End Sub

    Private Shared Sub DrawRoundedRect(g As Graphics, pen As Pen, rect As RectangleF, radius As Single)
        Using path As GraphicsPath = CreateRoundedPath(rect, radius)
            g.DrawPath(pen, path)
        End Using
    End Sub

    Private Shared Function CreateRoundedPath(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim safeRadius As Single = Math.Max(0.5F, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2.0F))
        Dim d As Single = safeRadius * 2
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Shared Function MapX(val As Double, minVal As Double, maxVal As Double, rect As RectangleF) As Single
        If maxVal <= minVal Then Return rect.Left
        Return rect.Left + CSng((val - minVal) / (maxVal - minVal)) * rect.Width
    End Function

    Private Shared Function MapY(val As Double, minVal As Double, maxVal As Double, rect As RectangleF) As Single
        If maxVal <= minVal Then Return rect.Bottom
        Return rect.Bottom - CSng((val - minVal) / (maxVal - minVal)) * rect.Height
    End Function

    Private Function WarnaByLabel(label As String) As Color
        Select Case If(label, "").Trim().ToLowerInvariant()
            Case "baik" : Return WarnaBaik
            Case "cukup" : Return WarnaCukup
            Case Else : Return WarnaKurang
        End Select
    End Function

    Private Shared Function Capitalize(text As String) As String
        If String.IsNullOrEmpty(text) Then Return ""
        Return Char.ToUpperInvariant(text(0)) & text.Substring(1)
    End Function

    ' ---------- Interaksi Hover ----------

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)

        Dim best As HitTarget = Nothing
        Dim bestRectDistSq As Single = Single.MaxValue

        ' 1. Prioritaskan target kotak/titik (titik aturan aktif, tag kompetensi, badge Z).
        '    Jika beberapa area berdekatan saling tumpang tindih, pilih prioritas tertinggi / pusat terdekat.
        For Each t In _hitTargets
            If t.IsRect AndAlso t.Bounds.Contains(e.X, e.Y) Then
                Dim cx As Single = t.Bounds.Left + t.Bounds.Width / 2.0F
                Dim cy As Single = t.Bounds.Top + t.Bounds.Height / 2.0F
                Dim dx As Single = e.X - cx
                Dim dy As Single = e.Y - cy
                Dim distSq As Single = dx * dx + dy * dy
                If best Is Nothing OrElse t.Priority > best.Priority OrElse (t.Priority = best.Priority AndAlso distSq < bestRectDistSq) Then
                    bestRectDistSq = distSq
                    best = t
                End If
            End If
        Next

        ' 2. Jika tidak mengenai kotak/titik, cek garis vertikal (input kompetensi & garis Z)
        If best Is Nothing Then
            Dim bestDist As Single = Single.MaxValue
            For Each t In _hitTargets
                If Not t.IsRect AndAlso e.Y >= t.VerticalTop AndAlso e.Y <= t.VerticalBottom Then
                    Dim d As Single = Math.Abs(e.X - t.VerticalX)
                    If d <= 10.0F AndAlso d < bestDist Then
                        bestDist = d
                        best = t
                    End If
                End If
            Next
        End If

        Dim newKey As String = If(best IsNot Nothing, If(best.Key, ""), "")
        Dim keyChanged As Boolean = Not String.Equals(newKey, _hoverKey, StringComparison.Ordinal)
        Dim tooltipChanged As Boolean = (best Is Nothing) <> (_hoverTarget Is Nothing) OrElse
                                        (best IsNot Nothing AndAlso _hoverTarget IsNot Nothing AndAlso
                                         Not String.Equals(best.TooltipText, _hoverTarget.TooltipText, StringComparison.Ordinal))
        Dim posChanged As Boolean = best IsNot Nothing AndAlso
                                    (Math.Abs(_hoverPoint.X - e.X) > 4 OrElse Math.Abs(_hoverPoint.Y - e.Y) > 4)

        _hoverTarget = best
        _hoverKey = newKey
        _hoverPoint = New PointF(e.X, e.Y)
        Cursor = If(best IsNot Nothing, Cursors.Hand, Cursors.Default)

        If keyChanged OrElse tooltipChanged OrElse posChanged Then
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        Cursor = Cursors.Default
        If _hoverTarget IsNot Nothing OrElse _hoverKey.Length > 0 Then
            _hoverTarget = Nothing
            _hoverKey = ""
            Invalidate()
        End If
    End Sub

End Class
