Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing
Imports System.Text

Public Class uc_Dashboard

    Public Event SwitchUserControl(sender As Object, controlName As String)

    Private ReadOnly connString As String = "server=localhost;user=root;password=;database=db_pet_hotel;"

    Private Sub uc_Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupPanelInteractions()
        LoadDashboardSummary()
    End Sub

#Region "🔹 Navigasi Panel & Efek UI"

    Private Sub SetupPanelInteractions()
        Dim navControls() As Control = {
            panelOwner, lblOwner,
            panelHewan, lblHewan,
            panelBooking, lblBooking,
            panelPembayaran, lblPembayaran
        }

        For Each ctrl In navControls
            ctrl.Cursor = Cursors.Hand
            AddHandler ctrl.Click, AddressOf NavPanel_Click
            AddHandler ctrl.MouseEnter, AddressOf NavPanel_Hover
            AddHandler ctrl.MouseLeave, AddressOf NavPanel_Leave
        Next

        For Each pnl In {panelOwner, panelHewan, panelBooking, panelPembayaran}
            pnl.BackColor = Color.AliceBlue
        Next
    End Sub

    Private Sub NavPanel_Click(sender As Object, e As EventArgs)
        Dim controlName As String = ""

        If sender Is panelOwner OrElse sender Is lblOwner Then controlName = "uc_dgvOwner"
        If sender Is panelHewan OrElse sender Is lblHewan Then controlName = "uc_dgvHewan"
        If sender Is panelBooking OrElse sender Is lblBooking Then controlName = "uc_dgvBooking"
        If sender Is panelPembayaran OrElse sender Is lblPembayaran Then controlName = "uc_dgvPembayaran"

        If Not String.IsNullOrWhiteSpace(controlName) Then
            RaiseEvent SwitchUserControl(Me, controlName)
        End If
    End Sub

    Private Sub NavPanel_Hover(sender As Object, e As EventArgs)
        Dim panel As Panel = GetPanelFromSender(sender)
        If panel IsNot Nothing Then panel.BackColor = Color.LightSkyBlue
    End Sub

    Private Sub NavPanel_Leave(sender As Object, e As EventArgs)
        Dim panel As Panel = GetPanelFromSender(sender)
        If panel IsNot Nothing Then panel.BackColor = Color.AliceBlue
    End Sub

    Private Function GetPanelFromSender(sender As Object) As Panel
        If sender Is lblOwner OrElse sender Is panelOwner Then Return panelOwner
        If sender Is lblHewan OrElse sender Is panelHewan Then Return panelHewan
        If sender Is lblBooking OrElse sender Is panelBooking Then Return panelBooking
        If sender Is lblPembayaran OrElse sender Is panelPembayaran Then Return panelPembayaran
        If TypeOf sender Is Panel Then Return CType(sender, Panel)
        Return Nothing
    End Function

#End Region

#Region "📊 Ringkasan Dashboard"

    Private Sub LoadDashboardSummary()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()

                ' Pastikan Label berikut ada di Designer: 
                ' lblCountOwner, lblCountHewan, lblCountBooking, lblCountPembayaran
                If lblCountOwner IsNot Nothing Then
                    lblCountOwner.Text = GetCount(conn, "SELECT COUNT(*) FROM owner") & " Data"
                End If
                If lblCountHewan IsNot Nothing Then
                    lblCountHewan.Text = GetCount(conn, "SELECT COUNT(*) FROM hewan") & " Data"
                End If
                If lblCountBooking IsNot Nothing Then
                    lblCountBooking.Text = GetCount(conn, "SELECT COUNT(*) FROM booking WHERE status_booking IN ('Booking','Check In')") & " Aktif"
                End If
                If lblCountPembayaran IsNot Nothing Then
                    Dim pendapatan = GetScalar(conn, "SELECT COALESCE(SUM(total_bayar),0) FROM pembayaran WHERE status_pembayaran='Lunas'")
                    lblCountPembayaran.Text = "Rp " & FormatCurrency(pendapatan)
                End If
            End Using
        Catch ex As Exception
            ' Fail silently agar UI tidak terganggu
            Debug.WriteLine("Dashboard summary error: " & ex.Message)
        End Try
    End Sub

#End Region

#Region "🖨️ Print Laporan Operasional"

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        Try
            Dim printDoc As New PrintDocument()
            printDoc.DefaultPageSettings.Landscape = False
            printDoc.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

            AddHandler printDoc.PrintPage, AddressOf PrintFullReport_Handler

            Dim preview As New PrintPreviewDialog() With {
                .Document = printDoc,
                .Width = 900,
                .Height = 700,
                .Text = "Preview Laporan Operasional Pet Hotel"
            }

            If preview.ShowDialog() = DialogResult.OK Then
                Dim dlg As New PrintDialog() With {.Document = printDoc}
                If dlg.ShowDialog() = DialogResult.OK Then
                    printDoc.Print()
                    MessageBox.Show("Laporan berhasil dikirim ke printer.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Gagal membuka laporan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintFullReport_Handler(sender As Object, e As PrintPageEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim left As Integer = e.MarginBounds.Left
        Dim right As Integer = e.MarginBounds.Right
        Dim pageW As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top

        Dim fTitle As New Font("Segoe UI", 15, FontStyle.Bold)
        Dim fSub As New Font("Segoe UI", 10, FontStyle.Regular)
        Dim fLabel As New Font("Segoe UI", 8, FontStyle.Bold)
        Dim fNormal As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim fSmall As New Font("Segoe UI", 7, FontStyle.Italic)
        Dim fCard As New Font("Segoe UI", 18, FontStyle.Bold)

        Dim cPrimary As Color = Color.FromArgb(41, 98, 255)
        Dim cGray As Color = Color.FromArgb(100, 100, 100)
        Dim cLight As Color = Color.FromArgb(235, 245, 255)
        Dim bPrimary As New SolidBrush(cPrimary)
        Dim bGray As New SolidBrush(cGray)
        Dim bBlack As New SolidBrush(Color.Black)
        Dim bLight As New SolidBrush(cLight)

        Const LOGO_SZ As Integer = 58
        Dim logoRect As New Rectangle(left, y, LOGO_SZ, LOGO_SZ)
        g.FillRectangle(bPrimary, logoRect)

        Dim fLogo As New Font("Segoe UI", 13, FontStyle.Bold)
        Dim logoSz = g.MeasureString("PET", fLogo)
        g.DrawString("PET", fLogo, Brushes.White,
                     logoRect.X + (LOGO_SZ - logoSz.Width) / 2,
                     logoRect.Y + (LOGO_SZ - logoSz.Height) / 2)

        Dim hx = left + LOGO_SZ + 10
        g.DrawString("Pet Hotel Operational", fTitle, bPrimary, hx, y + 4)
        g.DrawString("Laporan Operasional Bulanan", fSub, bGray, hx, y + 28)

        Dim contact = "Jl. Pramuka No. 1, Samarinda Seberang" & vbCrLf &
                      "Telp: (+62) 855-0199-1999" & vbCrLf &
                      "www.pethotel.com"
        Dim cSz = g.MeasureString(contact, fSmall)
        g.DrawString(contact, fSmall, bGray, right - cSz.Width, y + 4)

        y += LOGO_SZ + 8

        g.DrawLine(New Pen(cPrimary, 2), left, y, right, y)
        y += 10

        Dim docTitle = "LAPORAN OPERASIONAL"
        Dim dtSz = g.MeasureString(docTitle, fTitle)
        g.DrawString(docTitle, fTitle, bBlack, left + (pageW - dtSz.Width) / 2, y)
        y += CInt(dtSz.Height) + 10

        Dim metaW = (pageW - 16) \ 3
        Const META_H As Integer = 44
        Dim now = DateTime.Now
        Dim culture = Globalization.CultureInfo.CreateSpecificCulture("id-ID")
        Dim period = now.AddMonths(-1).ToString("MMMM yyyy", culture)

        DrawMetaBox(g, left, y, metaW, META_H, "TANGGAL LAPORAN",
                    now.ToString("d MMMM yyyy", culture), fLabel, fSub, bGray, bLight)
        DrawMetaBox(g, left + metaW + 8, y, metaW, META_H, "PERIODE",
                    period, fLabel, fSub, bGray, bLight)
        DrawMetaBox(g, left + 2 * (metaW + 8), y, metaW, META_H, "DIBUAT OLEH",
                    "Admin Operasional", fLabel, fSub, bGray, bLight)

        y += META_H + 14

        Dim cardW = (pageW - 3 * 10) \ 4
        Const CARD_H As Integer = 58

        Dim sOwner = "0" : Dim sHewan = "0" : Dim sBooking = "0" : Dim sPendapatan = "0"
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                sOwner = GetCount(conn, "SELECT COUNT(*) FROM owner")
                sHewan = GetCount(conn, "SELECT COUNT(*) FROM hewan")
                sBooking = GetCount(conn, "SELECT COUNT(*) FROM booking WHERE status_booking IN ('Booking','Check In')")
                sPendapatan = "Rp " & FormatCurrency(
                    GetScalar(conn, "SELECT COALESCE(SUM(total_bayar),0) FROM pembayaran WHERE status_pembayaran='Lunas'"))
            End Using
        Catch : End Try

        Dim cards As String()() = {
            New String() {"Total Owner", sOwner},
            New String() {"Jumlah Hewan", sHewan},
            New String() {"Booking Aktif", sBooking},
            New String() {"Pendapatan (Lunas)", sPendapatan}
        }

        For i As Integer = 0 To 3
            Dim cx = left + i * (cardW + 10)
            Dim cr As New Rectangle(cx, y, cardW, CARD_H)
            g.FillRectangle(Brushes.White, cr)
            g.DrawRectangle(New Pen(cPrimary, 1), cr)
            ' top accent bar
            g.FillRectangle(bPrimary, cx, y, cardW, 4)
            g.DrawString(cards(i)(0), fLabel, bGray, cx + 8, y + 10)
            g.DrawString(cards(i)(1), fCard, bPrimary, cx + 8, y + 24)
        Next
        y += CARD_H + 16

        DrawSectionTitle(g, "Okupansi Saat Ini", fLabel, left, y, pageW, cPrimary)
        y += 20

        Dim colW() As Integer = {
            CInt(pageW * 0.35),
            CInt(pageW * 0.15),
            CInt(pageW * 0.18),
            CInt(pageW * 0.17),
            CInt(pageW * 0.15)
        }
        Dim hdrs() As String = {"Nama Hewan", "No. Kandang", "Tipe", "Check-In", "Check-Out"}

        DrawTableHeader(g, left, y, pageW, 24, hdrs, colW, fLabel, bPrimary)
        y += 24

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim sql =
                    "SELECT h.nama_hewan, k.nomor_kandang, k.tipe_kandang, " &
                    "       b.tanggal_checkin, b.tanggal_checkout " &
                    "FROM booking b " &
                    "JOIN hewan h ON b.id_hewan = h.id_hewan " &
                    "JOIN kandang k ON b.id_kandang = k.id_kandang " &
                    "WHERE b.status_booking = 'Check In' " &
                    "ORDER BY b.tanggal_checkin DESC LIMIT 15"
                Using cmd As New MySqlCommand(sql, conn)
                    Using rdr = cmd.ExecuteReader()
                        Dim ri = 0
                        While rdr.Read()
                            Dim rr As New Rectangle(left, y, pageW, 24)
                            If ri Mod 2 = 0 Then g.FillRectangle(bLight, rr)
                            g.DrawRectangle(Pens.LightGray, rr)
                            Dim cx2 = left
                            Dim vals() As String = {
                                rdr("nama_hewan").ToString(),
                                rdr("nomor_kandang").ToString(),
                                rdr("tipe_kandang").ToString(),
                                Convert.ToDateTime(rdr("tanggal_checkin")).ToString("dd MMM yy"),
                                Convert.ToDateTime(rdr("tanggal_checkout")).ToString("dd MMM yy")
                            }
                            For j = 0 To colW.Length - 1
                                g.DrawString(vals(j), fNormal, bBlack, cx2 + 4, y + 5)
                                cx2 += colW(j)
                            Next
                            y += 24 : ri += 1
                        End While
                        If ri = 0 Then
                            g.DrawString("  (Tidak ada tamu aktif saat ini)", fSmall, bGray, left, y)
                            y += 18
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            g.DrawString("  (Gagal memuat data: " & ex.Message & ")", fSmall, Brushes.Red, left, y)
            y += 18
        End Try

        y += 12

        DrawSectionTitle(g, "Detail Perawatan Terakhir", fLabel, left, y, pageW, cPrimary)
        y += 20

        Dim colW2() As Integer = {
            CInt(pageW * 0.08),
            CInt(pageW * 0.22),
            CInt(pageW * 0.22),
            CInt(pageW * 0.2),
            CInt(pageW * 0.12),
            CInt(pageW * 0.16)
        }
        Dim hdrs2() As String = {"#Booking", "Owner", "Hewan", "Perawatan", "Qty", "Subtotal"}
        DrawTableHeader(g, left, y, pageW, 24, hdrs2, colW2, fLabel, bPrimary)
        y += 24

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim sql2 =
                    "SELECT dp.id_booking, o.nama_owner, h.nama_hewan, " &
                    "       p.nama_perawatan, dp.qty, dp.subtotal " &
                    "FROM detail_perawatan dp " &
                    "JOIN booking b ON dp.id_booking = b.id_booking " &
                    "JOIN hewan h ON b.id_hewan = h.id_hewan " &
                    "JOIN owner o ON h.id_owner = o.id_owner " &
                    "JOIN perawatan p ON dp.id_perawatan = p.id_perawatan " &
                    "ORDER BY dp.id_booking DESC LIMIT 20"
                Using cmd As New MySqlCommand(sql2, conn)
                    Using rdr = cmd.ExecuteReader()
                        Dim ri = 0
                        While rdr.Read()
                            Dim rr As New Rectangle(left, y, pageW, 22)
                            If ri Mod 2 = 0 Then g.FillRectangle(bLight, rr)
                            g.DrawRectangle(Pens.LightGray, rr)
                            Dim cx2 = left
                            Dim vals() As String = {
                                "#" & rdr("id_booking").ToString(),
                                rdr("nama_owner").ToString(),
                                rdr("nama_hewan").ToString(),
                                rdr("nama_perawatan").ToString(),
                                rdr("qty").ToString() & "x",
                                "Rp " & FormatCurrency(rdr("subtotal"))
                            }
                            For j = 0 To colW2.Length - 1
                                g.DrawString(vals(j), fNormal, bBlack, cx2 + 4, y + 4)
                                cx2 += colW2(j)
                            Next
                            y += 22 : ri += 1
                        End While
                        If ri = 0 Then
                            g.DrawString("  (Tidak ada data perawatan)", fSmall, bGray, left, y)
                            y += 18
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            g.DrawString("  (Gagal memuat data: " & ex.Message & ")", fSmall, Brushes.Red, left, y)
            y += 18
        End Try

        y += 12

        DrawSectionTitle(g, "Riwayat Pembayaran", fLabel, left, y, pageW, cPrimary)
        y += 20

        Dim colW3() As Integer = {
            CInt(pageW * 0.1),
            CInt(pageW * 0.22),
            CInt(pageW * 0.16),
            CInt(pageW * 0.16),
            CInt(pageW * 0.16),
            CInt(pageW * 0.1),
            CInt(pageW * 0.1)
        }
        Dim hdrs3() As String = {"#", "Owner", "Total Hotel", "Total Perawatan", "Total Bayar", "Metode", "Status"}
        DrawTableHeader(g, left, y, pageW, 24, hdrs3, colW3, fLabel, bPrimary)
        y += 24

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim sql3 =
                    "SELECT pm.id_pembayaran, o.nama_owner, " &
                    "       pm.total_hotel, pm.total_perawatan, pm.total_bayar, " &
                    "       pm.metode_pembayaran, pm.status_pembayaran " &
                    "FROM pembayaran pm " &
                    "JOIN booking b ON pm.id_booking = b.id_booking " &
                    "JOIN hewan h ON b.id_hewan = h.id_hewan " &
                    "JOIN owner o ON h.id_owner = o.id_owner " &
                    "ORDER BY pm.tanggal_bayar DESC LIMIT 20"
                Using cmd As New MySqlCommand(sql3, conn)
                    Using rdr = cmd.ExecuteReader()
                        Dim ri = 0
                        While rdr.Read()
                            Dim rr As New Rectangle(left, y, pageW, 22)
                            If ri Mod 2 = 0 Then g.FillRectangle(bLight, rr)
                            g.DrawRectangle(Pens.LightGray, rr)
                            Dim cx2 = left
                            Dim statusStr = rdr("status_pembayaran").ToString()
                            Dim statusBrush = If(statusStr = "Lunas", New SolidBrush(Color.ForestGreen), New SolidBrush(Color.OrangeRed))
                            Dim vals() As String = {
                                rdr("id_pembayaran").ToString(),
                                rdr("nama_owner").ToString(),
                                "Rp " & FormatCurrency(rdr("total_hotel")),
                                "Rp " & FormatCurrency(rdr("total_perawatan")),
                                "Rp " & FormatCurrency(rdr("total_bayar")),
                                rdr("metode_pembayaran").ToString()
                            }
                            For j = 0 To colW3.Length - 2
                                g.DrawString(vals(j), fNormal, bBlack, cx2 + 4, y + 4)
                                cx2 += colW3(j)
                            Next
                            g.DrawString(statusStr, fNormal, statusBrush, cx2 + 4, y + 4)
                            y += 22 : ri += 1
                        End While
                        If ri = 0 Then
                            g.DrawString("  (Tidak ada data pembayaran)", fSmall, bGray, left, y)
                            y += 18
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            g.DrawString("  (Gagal memuat data: " & ex.Message & ")", fSmall, Brushes.Red, left, y)
            y += 18
        End Try

        y += 16

        Const SIG_W As Integer = 180
        Dim sigX = right - SIG_W
        Dim footY = Math.Max(y + 20, e.MarginBounds.Bottom - 110)

        g.DrawString("Mengetahui,", fNormal, bBlack, sigX, footY)
        g.DrawString("Manager Operasional", fLabel, bGray, sigX, footY + 16)
        ' Signature line
        g.DrawLine(Pens.Black, sigX, footY + 62, sigX + SIG_W, footY + 62)
        g.DrawString("Budi Darmawan, S.Pt", fNormal, bBlack, sigX, footY + 68)
        g.DrawString("ID Karyawan: PET-9921", fSmall, bGray, sigX, footY + 84)

        Dim footNote = "Dokumen ini dicetak otomatis oleh sistem Pet Hotel pada " &
                       now.ToString("d MMMM yyyy", culture) & ". Harap simpan sebagai arsip."
        g.DrawString(footNote, fSmall, bGray, left, e.MarginBounds.Bottom - 18)
        g.DrawLine(New Pen(cPrimary, 1), left, e.MarginBounds.Bottom - 22, right, e.MarginBounds.Bottom - 22)

        e.HasMorePages = False

        For Each obj As Object In {bPrimary, bGray, bBlack, bLight,
                                   fTitle, fSub, fLabel, fNormal, fSmall, fCard, fLogo}
            If TypeOf obj Is IDisposable Then CType(obj, IDisposable).Dispose()
        Next
    End Sub

    Private Sub DrawSectionTitle(g As Graphics, title As String,
                                  f As Font, x As Integer, y As Integer,
                                  w As Integer, c As Color)
        g.DrawString(title, f, New SolidBrush(c), x, y)
        g.DrawLine(New Pen(c, 1.5F), x, y + 14, x + w, y + 14)
    End Sub

    Private Sub DrawTableHeader(g As Graphics, x As Integer, y As Integer,
                                 w As Integer, h As Integer,
                                 headers() As String, colWidths() As Integer,
                                 f As Font, bPrimary As SolidBrush)
        g.FillRectangle(bPrimary, x, y, w, h)
        Dim cx = x
        For i = 0 To headers.Length - 1
            g.DrawString(headers(i), f, Brushes.White, cx + 4, y + 5)
            cx += colWidths(i)
        Next
    End Sub

    Private Sub DrawMetaBox(g As Graphics, x As Integer, y As Integer,
                             w As Integer, h As Integer,
                             labelText As String, valueText As String,
                             fLabel As Font, fVal As Font,
                             bGray As SolidBrush, bLight As SolidBrush)
        Dim r As New Rectangle(x, y, w, h)
        g.FillRectangle(bLight, r)
        g.DrawRectangle(Pens.LightSteelBlue, r)
        g.DrawString(labelText, fLabel, bGray, x + 6, y + 5)
        g.DrawString(valueText, fVal, Brushes.Black, x + 6, y + 22)
    End Sub

#End Region

#Region "🔧 Helper Functions"

    Private Function GetCount(conn As MySqlConnection, query As String) As String
        Using cmd As New MySqlCommand(query, conn)
            Dim r = cmd.ExecuteScalar()
            Return If(r IsNot Nothing, r.ToString(), "0")
        End Using
    End Function

    Private Function GetScalar(conn As MySqlConnection, query As String) As Object
        Using cmd As New MySqlCommand(query, conn)
            Return cmd.ExecuteScalar()
        End Using
    End Function

    Private Function FormatCurrency(value As Object) As String
        If value Is Nothing Then Return "0"
        If Decimal.TryParse(value.ToString(), System.Globalization.NumberStyles.Any,
                             Globalization.CultureInfo.InvariantCulture, Nothing) Then
            Return Convert.ToDecimal(value).ToString("N0", Globalization.CultureInfo.GetCultureInfo("id-ID"))
        End If
        Return "0"
    End Function

    Private Function GenerateFullReportData() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("=== RINGKASAN DATA ===")

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                sb.AppendLine($"Total Owner       : {GetCount(conn, "SELECT COUNT(*) FROM owner")} item")
                sb.AppendLine($"Total Hewan       : {GetCount(conn, "SELECT COUNT(*) FROM hewan")} item")
                sb.AppendLine($"Total Booking     : {GetCount(conn, "SELECT COUNT(*) FROM booking")} item")
                sb.AppendLine($"Total Pembayaran  : {GetCount(conn, "SELECT COUNT(*) FROM pembayaran")} item")

                Dim totalPendapatan = GetScalar(conn, "SELECT COALESCE(SUM(total_bayar),0) FROM pembayaran WHERE status_pembayaran='Lunas'")
                sb.AppendLine($"Total Pendapatan  : Rp {FormatCurrency(totalPendapatan)} (Lunas)")

                sb.AppendLine(vbCrLf & "=== RIWAYAT PEMBAYARAN TERAKHIR (15 Data) ===")
                Using cmd As New MySqlCommand("
                    SELECT b.id_booking, o.nama_owner, h.nama_hewan, 
                           p.tanggal_bayar, p.total_bayar, p.status_pembayaran 
                    FROM pembayaran p 
                    JOIN booking b ON p.id_booking = b.id_booking 
                    JOIN hewan h ON b.id_hewan = h.id_hewan 
                    JOIN owner o ON h.id_owner = o.id_owner 
                    ORDER BY p.tanggal_bayar DESC LIMIT 15", conn)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If Not reader.HasRows Then
                            sb.AppendLine("(Tidak ada data pembayaran)")
                        Else
                            While reader.Read()
                                Dim tgl As String = Convert.ToDateTime(reader("tanggal_bayar")).ToString("dd/MM/yyyy")
                                Dim bayar As String = FormatCurrency(reader("total_bayar"))
                                Dim status As String = reader("status_pembayaran").ToString()
                                sb.AppendLine($"[#{reader("id_booking")}] {reader("nama_owner")} | {reader("nama_hewan")} | {tgl} | Rp {bayar} | {status}")
                            End While
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            sb.AppendLine($"(Gagal memuat data: {ex.Message})")
        End Try

        Return sb.ToString()
    End Function

#End Region

End Class