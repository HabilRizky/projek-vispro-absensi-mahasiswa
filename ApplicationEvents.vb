Imports System.Drawing.Imaging
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            If e.CommandLine Is Nothing OrElse e.CommandLine.Count < 2 Then Return
            If Not String.Equals(e.CommandLine(0), "--verify-and-capture", StringComparison.OrdinalIgnoreCase) Then Return

            Dim outDir As String = e.CommandLine(1)
            Dim reportPath As String = Path.Combine(outDir, "verification_results.txt")
            Directory.CreateDirectory(outDir)

            Dim logs As New List(Of String)()
            Dim allPassed As Boolean = True

            Try
                ' 1. Database Init
                Dim dbErr As String = String.Empty
                Dim initOk As Boolean = DatabaseHelper.EnsureDatabaseInitialized(dbErr)
                logs.Add($"[{(If(initOk, "PASS", "FAIL"))}] Inisialisasi Database ({DatabaseHelper.ActiveEngineLabel})")
                If Not initOk Then allPassed = False

                ' 2. Autentikasi + Daftar Akun Mahasiswa
                Dim validAdmin As DataRow = DatabaseHelper.AuthenticateUser("admin", "admin123")
                Dim invalidLogin As DataRow = DatabaseHelper.AuthenticateUser("admin", "salah")
                Dim regOk As Boolean = DatabaseHelper.RegisterAccount("mhs_uji", "rahasia123", "Mahasiswa Uji Daftar", "Mahasiswa", "249999001", "Teknik Informatika", 2024)
                Dim loginReg As DataRow = DatabaseHelper.AuthenticateUser("mhs_uji", "rahasia123")
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE Username = 'mhs_uji'")
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Mahasiswa WHERE Nim = '249999001'")
                Dim authOk As Boolean = validAdmin IsNot Nothing AndAlso invalidLogin Is Nothing AndAlso regOk AndAlso loginReg IsNot Nothing
                logs.Add($"[{(If(authOk, "PASS", "FAIL"))}] Autentikasi Login & Daftar Akun Mahasiswa (Users + Auto Mahasiswa)")
                If Not authOk Then allPassed = False

                ' 3. Mahasiswa CRUD + Validasi NIM + Filter Prodi + Proteksi FK
                Dim mhsRepo As New MahasiswaRepository()
                Dim insMhs As Boolean = mhsRepo.Insert(New Mahasiswa() With {
                    .Nim = "240999001", .Nama = "Uji Mahasiswa", .ProgramStudi = "Ilmu Komputer",
                    .Angkatan = 2024, .Email = "uji@kampus.ac.id", .NoHp = "081234567890"
                })
                Dim foundMhs As DataTable = mhsRepo.GetAll("240999001", "Ilmu Komputer")
                Dim mhsId As Integer = If(foundMhs.Rows.Count > 0, Convert.ToInt32(foundMhs.Rows(0)("IdMahasiswa")), 0)
                Dim dupNim As Boolean = mhsRepo.IsNimExists("240999001", 0)
                Dim updMhs As Boolean = mhsId > 0 AndAlso mhsRepo.Update(New Mahasiswa() With {
                    .IdMahasiswa = mhsId, .Nim = "240999001", .Nama = "Uji Mahasiswa Updated",
                    .ProgramStudi = "Ilmu Komputer", .Angkatan = 2024, .Email = "uji2@kampus.ac.id", .NoHp = "081234567890"
                })
                Dim fkMhs As Boolean = mhsRepo.HasAbsensi(1)
                Dim delMhs As Boolean = mhsId > 0 AndAlso mhsRepo.Delete(mhsId)
                Dim mhsOk As Boolean = insMhs AndAlso foundMhs.Rows.Count = 1 AndAlso dupNim AndAlso updMhs AndAlso fkMhs AndAlso delMhs
                logs.Add($"[{(If(mhsOk, "PASS", "FAIL"))}] CRUD Mahasiswa + Anti-Duplikat NIM + Filter Prodi + Proteksi FK")
                If Not mhsOk Then allPassed = False

                ' 4. MataKuliah CRUD + Filter Semester + Proteksi FK
                Dim mkRepo As New MataKuliahRepository()
                Dim insMk As Boolean = mkRepo.Insert(New MataKuliah() With {
                    .KodeMk = "IF999", .NamaMk = "Kecerdasan Buatan Uji", .Sks = 3, .Semester = 6, .DosenPengampu = "Dr. Uji, M.Kom"
                })
                Dim foundMk As DataTable = mkRepo.GetAll("IF999", 6)
                Dim mkId As Integer = If(foundMk.Rows.Count > 0, Convert.ToInt32(foundMk.Rows(0)("IdMataKuliah")), 0)
                Dim dupMk As Boolean = mkRepo.IsKodeMkExists("IF999", 0)
                Dim updMk As Boolean = mkId > 0 AndAlso mkRepo.Update(New MataKuliah() With {
                    .IdMataKuliah = mkId, .KodeMk = "IF999", .NamaMk = "AI Lanjut Uji", .Sks = 4, .Semester = 6, .DosenPengampu = "Dr. Uji, M.Kom"
                })
                Dim fkMk As Boolean = mkRepo.HasAbsensi(1)
                Dim delMk As Boolean = mkId > 0 AndAlso mkRepo.Delete(mkId)
                Dim mkOk As Boolean = insMk AndAlso foundMk.Rows.Count = 1 AndAlso dupMk AndAlso updMk AndAlso fkMk AndAlso delMk
                logs.Add($"[{(If(mkOk, "PASS", "FAIL"))}] CRUD Mata Kuliah + Anti-Duplikat Kode MK + Filter Semester + Proteksi FK")
                If Not mkOk Then allPassed = False

                ' 5. Absensi CRUD + INNER JOIN + Anti-Duplikat Harian + Filter Status
                Dim absRepo As New AbsensiRepository()
                Dim testDate As DateTime = DateTime.Today.AddDays(-10)
                Dim insAbs As Boolean = absRepo.Insert(New Absensi() With {
                    .IdMahasiswa = 1, .IdMataKuliah = 1, .Tanggal = testDate, .PertemuanKe = 5,
                    .StatusKehadiran = "Hadir", .Keterangan = "Uji absensi"
                })
                Dim dupAbs As Boolean = absRepo.IsDuplicate(1, 1, testDate, 0)
                Dim foundAbs As DataTable = absRepo.GetAll("230101001", 1, "Hadir", testDate, testDate)
                Dim absId As Integer = If(foundAbs.Rows.Count > 0, Convert.ToInt32(foundAbs.Rows(0)("IdAbsensi")), 0)
                Dim joinOk As Boolean = foundAbs.Rows.Count = 1 AndAlso Convert.ToString(foundAbs.Rows(0)("NamaMk")) = "Pemrograman Visual"
                Dim updAbs As Boolean = absId > 0 AndAlso absRepo.Update(New Absensi() With {
                    .IdAbsensi = absId, .IdMahasiswa = 1, .IdMataKuliah = 1, .Tanggal = testDate,
                    .PertemuanKe = 5, .StatusKehadiran = "Izin", .Keterangan = "Ubah ke izin"
                })
                Dim delAbs As Boolean = absId > 0 AndAlso absRepo.Delete(absId)
                Dim absOk As Boolean = insAbs AndAlso dupAbs AndAlso joinOk AndAlso updAbs AndAlso delAbs
                logs.Add($"[{(If(absOk, "PASS", "FAIL"))}] CRUD Absensi + INNER JOIN + Anti-Duplikat Harian + Filter MK/Status/Tanggal")
                If Not absOk Then allPassed = False

                ' 6. Dashboard Summary
                Dim dash As DashboardSummary = DatabaseHelper.GetDashboardSummary()
                Dim dashOk As Boolean = dash.TotalMahasiswa >= 6 AndAlso dash.TotalMataKuliah >= 5 AndAlso dash.TotalAbsensi >= 8
                logs.Add($"[{(If(dashOk, "PASS", "FAIL"))}] Dashboard Ringkasan (Mhs={dash.TotalMahasiswa}, MK={dash.TotalMataKuliah}, Hadir={dash.TotalHadir}/{dash.TotalAbsensi} = {dash.PersentaseHadir}%)")
                If Not dashOk Then allPassed = False

                ' 7. Render & Capture Real Screenshots for all 6 Forms + CSV Export Test
                Using loginFrm As New FrmLogin()
                    loginFrm.StartPosition = FormStartPosition.Manual
                    loginFrm.Location = New Point(-2000, -2000)
                    loginFrm.Show()
                    loginFrm.txtUsername.Text = "admin"
                    loginFrm.txtPassword.Text = "admin123"
                    loginFrm.lblDbStatus.Text = $"Status DB: Terhubung ({DatabaseHelper.ActiveEngineLabel})"
                    loginFrm.lblDbStatus.ForeColor = UiHelper.SuccessColor
                    loginFrm.btnInitDb.Visible = False
                    Application.DoEvents()
                    CaptureFormToPng(loginFrm, Path.Combine(outDir, "01_FrmLogin.png"))
                    loginFrm.Close()
                End Using

                Using regFrm As New FrmRegister()
                    regFrm.StartPosition = FormStartPosition.Manual
                    regFrm.Location = New Point(-2000, -2000)
                    regFrm.Show()
                    regFrm.txtNamaLengkap.Text = "Budi Pratama"
                    regFrm.txtNim.Text = "240101012"
                    regFrm.txtUsername.Text = "budipratama"
                    Application.DoEvents()
                    CaptureFormToPng(regFrm, Path.Combine(outDir, "02_FrmRegister.png"))
                    regFrm.Close()
                End Using

                Using mainFrm As New FrmMain()
                    mainFrm.SkipLoginForDemoCapture = True
                    mainFrm.StartPosition = FormStartPosition.Manual
                    mainFrm.Location = New Point(-2000, -2000)
                    mainFrm.Size = New Size(1180, 680)
                    mainFrm.Show()
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "03_FrmMain_Dashboard.png"))

                    mainFrm.ShowModuleForDemo("mahasiswa")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "04_FrmMahasiswa.png"))

                    mainFrm.ShowModuleForDemo("matakuliah")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "05_FrmMataKuliah.png"))

                    mainFrm.ShowModuleForDemo("absensi")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "06_FrmAbsensi.png"))

                    Dim csvPath As String = Path.Combine(outDir, "sample_rekap_absensi.csv")
                    For Each ctrl As Control In mainFrm.pnlContent.Controls
                        If TypeOf ctrl Is FrmAbsensi Then
                            FrmAbsensi.ExportDataGridViewToCsv(DirectCast(ctrl, FrmAbsensi).dgvAbsensi, csvPath)
                        End If
                    Next
                    Dim csvOk As Boolean = File.Exists(csvPath) AndAlso File.ReadAllLines(csvPath).Length >= 9
                    logs.Add($"[{(If(csvOk, "PASS", "FAIL"))}] Ekspor CSV Rekap Absensi ({csvPath})")
                    If Not csvOk Then allPassed = False

                    mainFrm.Close()
                End Using

                logs.Add($"[{(If(allPassed, "ALL_PASS", "SOME_FAIL"))}] Ringkasan Verifikasi Akhir")
            Catch ex As Exception
                logs.Add($"[FAIL] Exception: {ex}")
            End Try

            File.WriteAllLines(reportPath, logs)
            e.Cancel = True
        End Sub

        Private Shared Sub CaptureFormToPng(frm As Form, filePath As String)
            frm.PerformLayout()
            frm.Refresh()
            Application.DoEvents()
            Using bmp As New Bitmap(frm.Width, frm.Height)
                frm.DrawToBitmap(bmp, New Rectangle(0, 0, frm.Width, frm.Height))
                bmp.Save(filePath, ImageFormat.Png)
            End Using
        End Sub
    End Class
End Namespace

