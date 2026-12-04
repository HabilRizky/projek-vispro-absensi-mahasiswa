Imports System.Drawing.Printing
Imports System.IO
Imports System.Net
Imports System.Text

''' <summary>
''' Utilitas ekspor CSV, impor CSV mahasiswa, ekspor laporan HTML siap cetak, serta pratinjau cetak WinForms.
''' </summary>
Public NotInheritable Class ReportHelper
    Private Sub New()
    End Sub

    Public Shared Sub ExportDataGridViewToCsv(dgv As DataGridView, filePath As String)
        Dim sb As New StringBuilder()
        sb.AppendLine("sep=;")
        Dim visibleCols As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Visible Then visibleCols.Add(col)
        Next
        sb.AppendLine(String.Join(";", visibleCols.Select(Function(c) EscapeCsv(c.HeaderText))))
        For Each row As DataGridViewRow In dgv.Rows
            If row.IsNewRow Then Continue For
            Dim vals As New List(Of String)()
            For Each col As DataGridViewColumn In visibleCols
                vals.Add(EscapeCsv(Convert.ToString(row.Cells(col.Index).FormattedValue)))
            Next
            sb.AppendLine(String.Join(";", vals))
        Next
        File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))
    End Sub

    Public Shared Function EscapeCsv(value As String) As String
        If String.IsNullOrEmpty(value) Then Return """"""
        Dim text As String = value
        If "=+-@".IndexOf(text(0)) >= 0 Then text = "'" & text
        Return $"""{text.Replace("""", """""")}"""
    End Function

    ''' <summary>
    ''' Membaca file CSV mahasiswa (delimiter koma atau titik koma) menjadi daftar objek Mahasiswa.
    ''' Format kolom: NIM, Nama, ProgramStudi, Angkatan, Email, NoHp (header opsional).
    ''' </summary>
    Public Shared Function ParseMahasiswaCsv(filePath As String) As List(Of Mahasiswa)
        Dim result As New List(Of Mahasiswa)()
        Dim lines As String() = File.ReadAllLines(filePath, Encoding.UTF8)
        Dim delimiter As Char = ","c

        For Each rawLine As String In lines
            Dim line As String = rawLine.Trim()
            If String.IsNullOrWhiteSpace(line) Then Continue For
            If line.StartsWith("sep=", StringComparison.OrdinalIgnoreCase) Then
                If line.Length >= 5 Then delimiter = line(4)
                Continue For
            End If

            If line.Contains(";"c) AndAlso Not line.Contains(","c) Then
                delimiter = ";"c
            End If

            Dim parts As List(Of String) = SplitCsvLine(line, delimiter)
            If parts.Count < 2 Then Continue For

            ' Lewati baris header jika terdeteksi
            If String.Equals(parts(0).Trim(), "NIM", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(parts(1).Trim(), "Nama", StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If

            Dim nim As String = parts(0).Trim().TrimStart("'"c)
            Dim nama As String = parts(1).Trim()
            Dim prodi As String = If(parts.Count >= 3 AndAlso Not String.IsNullOrWhiteSpace(parts(2)), parts(2).Trim(), "Teknik Informatika")
            Dim angkatan As Integer = DateTime.Now.Year
            If parts.Count >= 4 Then
                Dim parsedYear As Integer
                If Integer.TryParse(parts(3).Trim(), parsedYear) AndAlso parsedYear >= 2015 AndAlso parsedYear <= 2035 Then
                    angkatan = parsedYear
                End If
            End If
            Dim email As String = If(parts.Count >= 5, parts(4).Trim(), String.Empty)
            Dim noHp As String = If(parts.Count >= 6, parts(5).Trim().TrimStart("'"c), String.Empty)

            result.Add(New Mahasiswa() With {
                .Nim = nim,
                .Nama = nama,
                .ProgramStudi = prodi,
                .Angkatan = angkatan,
                .Email = email,
                .NoHp = noHp
            })
        Next
        Return result
    End Function

    Private Shared Function SplitCsvLine(line As String, delimiter As Char) As List(Of String)
        Dim fields As New List(Of String)()
        Dim sb As New StringBuilder()
        Dim inQuotes As Boolean = False
        Dim i As Integer = 0

        While i < line.Length
            Dim ch As Char = line(i)
            If ch = """"c Then
                If inQuotes AndAlso i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                    sb.Append(""""c)
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf ch = delimiter AndAlso Not inQuotes Then
                fields.Add(sb.ToString())
                sb.Clear()
            Else
                sb.Append(ch)
            End If
            i += 1
        End While
        fields.Add(sb.ToString())
        Return fields
    End Function

    ''' <summary>
    ''' Mengekspor DataGridView menjadi file laporan HTML rapi siap cetak/simpan PDF dari browser.
    ''' </summary>
    Public Shared Sub ExportDataGridViewToHtmlReport(dgv As DataGridView, filePath As String, reportTitle As String, subtitle As String)
        Dim visibleCols As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Visible Then visibleCols.Add(col)
        Next

        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html lang=""id""><head><meta charset=""utf-8"">")
        sb.AppendLine($"<title>{WebUtility.HtmlEncode(reportTitle)}</title>")
        sb.AppendLine("<style>")
        sb.AppendLine("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px; color: #0f172a; }")
        sb.AppendLine(".header { border-bottom: 3px solid #4f46e5; padding-bottom: 12px; margin-bottom: 18px; }")
        sb.AppendLine(".brand { font-size: 13px; color: #4f46e5; font-weight: 700; letter-spacing: 1px; }")
        sb.AppendLine("h1 { margin: 4px 0 6px 0; font-size: 22px; }")
        sb.AppendLine(".meta { font-size: 13px; color: #475569; }")
        sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 14px; font-size: 13px; }")
        sb.AppendLine("th { background: #0f172a; color: #ffffff; padding: 9px 10px; text-align: left; }")
        sb.AppendLine("td { border-bottom: 1px solid #e2e8f0; padding: 8px 10px; }")
        sb.AppendLine("tr:nth-child(even) td { background: #f8fafc; }")
        sb.AppendLine(".badge { padding: 3px 8px; border-radius: 999px; font-weight: 700; font-size: 11px; display: inline-block; }")
        sb.AppendLine(".ok { background: #dcfce7; color: #15803d; }")
        sb.AppendLine(".warn { background: #fee2e2; color: #b91c1c; }")
        sb.AppendLine(".info { background: #dbeafe; color: #1e40af; }")
        sb.AppendLine(".amber { background: #fef3c7; color: #b45309; }")
        sb.AppendLine(".footer { margin-top: 34px; display: flex; justify-content: space-between; font-size: 12px; color: #475569; }")
        sb.AppendLine(".sign { text-align: center; min-width: 220px; }")
        sb.AppendLine(".sign-space { height: 64px; }")
        sb.AppendLine("@media print { body { margin: 12mm; } }")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<div class=""header"">")
        sb.AppendLine("<div class=""brand"">PRESENSIKU — SISTEM ABSENSI MAHASISWA</div>")
        sb.AppendLine($"<h1>{WebUtility.HtmlEncode(reportTitle)}</h1>")
        sb.AppendLine($"<div class=""meta"">{WebUtility.HtmlEncode(subtitle)} &bull; Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm} &bull; Operator: {WebUtility.HtmlEncode(SessionContext.NamaLengkap)}</div>")
        sb.AppendLine("</div>")

        sb.AppendLine("<table><thead><tr>")
        sb.AppendLine("<th>No</th>")
        For Each col As DataGridViewColumn In visibleCols
            sb.AppendLine($"<th>{WebUtility.HtmlEncode(col.HeaderText)}</th>")
        Next
        sb.AppendLine("</tr></thead><tbody>")

        Dim rowNum As Integer = 1
        For Each row As DataGridViewRow In dgv.Rows
            If row.IsNewRow Then Continue For
            sb.AppendLine("<tr>")
            sb.AppendLine($"<td>{rowNum}</td>")
            For Each col As DataGridViewColumn In visibleCols
                Dim val As String = Convert.ToString(row.Cells(col.Index).FormattedValue)
                Dim encoded As String = WebUtility.HtmlEncode(val)
                If val = "Hadir" OrElse val = "Memenuhi UAS" Then
                    sb.AppendLine($"<td><span class=""badge ok"">{encoded}</span></td>")
                ElseIf val = "Alpa" OrElse val.StartsWith("Peringatan", StringComparison.OrdinalIgnoreCase) Then
                    sb.AppendLine($"<td><span class=""badge warn"">{encoded}</span></td>")
                ElseIf val = "Izin" Then
                    sb.AppendLine($"<td><span class=""badge info"">{encoded}</span></td>")
                ElseIf val = "Sakit" Then
                    sb.AppendLine($"<td><span class=""badge amber"">{encoded}</span></td>")
                Else
                    sb.AppendLine($"<td>{encoded}</td>")
                End If
            Next
            sb.AppendLine("</tr>")
            rowNum += 1
        Next

        sb.AppendLine("</tbody></table>")
        sb.AppendLine("<div class=""footer"">")
        sb.AppendLine($"<div>Total Baris: <strong>{rowNum - 1}</strong><br>Dokumen ini dihasilkan otomatis oleh PRESENSIKU.</div>")
        sb.AppendLine($"<div class=""sign"">Mengetahui,<br>Dosen / Koordinator Akademik<div class=""sign-space""></div><strong>{WebUtility.HtmlEncode(SessionContext.NamaLengkap)}</strong></div>")
        sb.AppendLine("</div></body></html>")

        File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))
    End Sub

    ''' <summary>
    ''' Membuka PrintPreviewDialog untuk mencetak isi DataGridView dengan header akademik.
    ''' </summary>
    Public Shared Sub ShowPrintPreview(owner As IWin32Window, dgv As DataGridView, reportTitle As String, subtitle As String)
        If dgv Is Nothing OrElse dgv.Rows.Count = 0 Then
            UiHelper.ShowWarning("Tidak ada data untuk dicetak.", "Cetak Laporan")
            Return
        End If

        Dim visibleCols As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Visible Then visibleCols.Add(col)
        Next
        If visibleCols.Count = 0 Then Return

        Dim currentRowIndex As Integer = 0
        Dim pageNumber As Integer = 1

        Using doc As New PrintDocument()
            doc.DocumentName = reportTitle
            doc.DefaultPageSettings.Landscape = (visibleCols.Count > 6)

            AddHandler doc.BeginPrint, Sub(s, e)
                                           currentRowIndex = 0
                                           pageNumber = 1
                                       End Sub

            AddHandler doc.PrintPage, Sub(s, e)
                                          Dim g As Graphics = e.Graphics
                                          Dim left As Integer = e.MarginBounds.Left
                                          Dim top As Integer = e.MarginBounds.Top
                                          Dim totalWidth As Integer = e.MarginBounds.Width
                                          Dim y As Integer = top

                                          Using brandFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
                                                titleFont As New Font("Segoe UI", 14.0F, FontStyle.Bold),
                                                subFont As New Font("Segoe UI", 9.0F, FontStyle.Regular),
                                                headerFont As New Font("Segoe UI", 8.5F, FontStyle.Bold),
                                                cellFont As New Font("Segoe UI", 8.5F, FontStyle.Regular),
                                                accentPen As New Pen(UiHelper.PrimaryColor, 2.0F),
                                                gridPen As New Pen(Color.FromArgb(203, 213, 225), 1.0F),
                                                headerBrush As New SolidBrush(UiHelper.SidebarColor),
                                                altBrush As New SolidBrush(Color.FromArgb(248, 250, 252)),
                                                textBrush As New SolidBrush(UiHelper.TextPrimaryColor),
                                                mutedBrush As New SolidBrush(UiHelper.TextMutedColor)

                                              ' Header laporan
                                              g.DrawString("PRESENSIKU — SISTEM ABSENSI MAHASISWA", brandFont, New SolidBrush(UiHelper.PrimaryColor), left, y)
                                              y += 18
                                              g.DrawString(reportTitle, titleFont, textBrush, left, y)
                                              y += 26
                                              g.DrawString($"{subtitle} | Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm} | Halaman {pageNumber}", subFont, mutedBrush, left, y)
                                              y += 20
                                              g.DrawLine(accentPen, left, y, left + totalWidth, y)
                                              y += 12

                                              ' Hitung lebar kolom proporsional
                                              Dim totalWeight As Single = visibleCols.Sum(Function(c) Math.Max(40.0F, c.FillWeight))
                                              Dim colWidths As New List(Of Integer)()
                                              For Each col As DataGridViewColumn In visibleCols
                                                  colWidths.Add(CInt(Math.Floor((Math.Max(40.0F, col.FillWeight) / totalWeight) * totalWidth)))
                                              Next

                                              ' Header tabel
                                              Dim rowHeight As Integer = 26
                                              g.FillRectangle(headerBrush, left, y, totalWidth, rowHeight)
                                              Dim x As Integer = left
                                              Dim sf As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap, .LineAlignment = StringAlignment.Center}
                                              For i As Integer = 0 To visibleCols.Count - 1
                                                  Dim rect As New RectangleF(x + 4, y, colWidths(i) - 8, rowHeight)
                                                  g.DrawString(visibleCols(i).HeaderText, headerFont, Brushes.White, rect, sf)
                                                  x += colWidths(i)
                                              Next
                                              y += rowHeight

                                              ' Baris data
                                              While currentRowIndex < dgv.Rows.Count
                                                  Dim row As DataGridViewRow = dgv.Rows(currentRowIndex)
                                                  If row.IsNewRow Then
                                                      currentRowIndex += 1
                                                      Continue While
                                                  End If

                                                  If y + rowHeight > e.MarginBounds.Bottom - 36 Then
                                                      pageNumber += 1
                                                      e.HasMorePages = True
                                                      Return
                                                  End If

                                                  If currentRowIndex Mod 2 = 1 Then
                                                      g.FillRectangle(altBrush, left, y, totalWidth, rowHeight)
                                                  End If

                                                  x = left
                                                  For i As Integer = 0 To visibleCols.Count - 1
                                                      Dim val As String = Convert.ToString(row.Cells(visibleCols(i).Index).FormattedValue)
                                                      Dim rect As New RectangleF(x + 4, y, colWidths(i) - 8, rowHeight)
                                                      g.DrawString(val, cellFont, textBrush, rect, sf)
                                                      x += colWidths(i)
                                                  Next
                                                  g.DrawLine(gridPen, left, y + rowHeight, left + totalWidth, y + rowHeight)
                                                  y += rowHeight
                                                  currentRowIndex += 1
                                              End While

                                              ' Footer tanda tangan halaman terakhir
                                              If y + 60 <= e.MarginBounds.Bottom Then
                                                  y += 18
                                                  g.DrawString($"Operator: {SessionContext.NamaLengkap} ({SessionContext.Role})", subFont, mutedBrush, left, y)
                                              End If
                                              e.HasMorePages = False
                                          End Using
                                      End Sub

            Using preview As New PrintPreviewDialog()
                preview.Document = doc
                preview.Width = 980
                preview.Height = 700
                preview.StartPosition = FormStartPosition.CenterParent
                preview.ShowDialog(owner)
            End Using
        End Using
    End Sub
End Class

