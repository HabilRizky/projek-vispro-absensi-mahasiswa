Imports System.Drawing.Imaging
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
            e.HighDpiMode = HighDpiMode.DpiUnawareGdiScaled
        End Sub

        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            UiHelper.ShowError($"Terjadi kendala tak terduga:{Environment.NewLine}{e.Exception.Message}", "Informasi Sistem")
            e.ExitApplication = False
        End Sub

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
                Dim dashOk As Boolean = dash.TotalMahasiswa >= 6 AndAlso dash.TotalMataKuliah >= 5 AndAlso dash.TotalAbsensi >= 8 AndAlso dash.TotalJadwal >= 5
                logs.Add($"[{(If(dashOk, "PASS", "FAIL"))}] Dashboard Ringkasan & Analitik (Mhs={dash.TotalMahasiswa}, MK={dash.TotalMataKuliah}, Jadwal={dash.TotalJadwal}, Hadir={dash.TotalHadir}/{dash.TotalAbsensi} = {dash.PersentaseHadir}%, PeringatanUAS={dash.JumlahPeringatanUas})")
                If Not dashOk Then allPassed = False

                ' 7. Jadwal Kuliah CRUD + Deteksi Bentrok Ruangan
                Dim jadRepo As New JadwalKuliahRepository()
                Dim conflictDetected As Boolean = jadRepo.HasRoomConflict("Senin", "Lab Komputer 1", "09:00", "11:00", 0)
                Dim insJad As Boolean = jadRepo.Insert(New JadwalKuliah() With {
                    .IdMataKuliah = 1, .Hari = "Sabtu", .JamMulai = "08:00", .JamSelesai = "10:00", .Ruangan = "Ruang Uji 99", .Kelas = "TI-UJI"
                })
                Dim foundJad As DataTable = jadRepo.GetAll("Ruang Uji 99", "Sabtu")
                Dim jadId As Integer = If(foundJad.Rows.Count > 0, Convert.ToInt32(foundJad.Rows(0)("IdJadwal")), 0)
                Dim delJad As Boolean = jadId > 0 AndAlso jadRepo.Delete(jadId)
                Dim jadOk As Boolean = conflictDetected AndAlso insJad AndAlso foundJad.Rows.Count = 1 AndAlso delJad
                logs.Add($"[{(If(jadOk, "PASS", "FAIL"))}] CRUD Jadwal Kuliah + Deteksi Bentrok Ruangan Otomatis")
                If Not jadOk Then allPassed = False

                ' 8. Absensi Massal UpsertBulk + Rekap Kelayakan UAS (<75%) & Rekap Per MK
                Dim bulkDate As DateTime = DateTime.Today.AddDays(-20)
                Dim insBulk As Integer = 0, updBulk As Integer = 0
                absRepo.UpsertBulk({
                    New Absensi() With {.IdMahasiswa = 1, .IdMataKuliah = 1, .Tanggal = bulkDate, .PertemuanKe = 2, .StatusKehadiran = "Hadir", .Keterangan = "Uji massal"},
                    New Absensi() With {.IdMahasiswa = 2, .IdMataKuliah = 1, .Tanggal = bulkDate, .PertemuanKe = 2, .StatusKehadiran = "Izin", .Keterangan = "Uji massal"}
                }, insBulk, updBulk)
                Dim insBulk2 As Integer = 0, updBulk2 As Integer = 0
                absRepo.UpsertBulk({
                    New Absensi() With {.IdMahasiswa = 1, .IdMataKuliah = 1, .Tanggal = bulkDate, .PertemuanKe = 2, .StatusKehadiran = "Sakit", .Keterangan = "Update massal"}
                }, insBulk2, updBulk2)
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Absensi WHERE Tanggal = @Tgl AND PertemuanKe = 2", {New Microsoft.Data.SqlClient.SqlParameter("@Tgl", bulkDate)})
                Dim rekapMhs As DataTable = absRepo.GetRekapPerMahasiswa()
                Dim rekapMk As DataTable = absRepo.GetRekapPerMataKuliah()
                Dim bulkRekapOk As Boolean = insBulk = 2 AndAlso updBulk2 = 1 AndAlso rekapMhs.Rows.Count >= 6 AndAlso rekapMk.Rows.Count >= 5
                logs.Add($"[{(If(bulkRekapOk, "PASS", "FAIL"))}] Absensi Massal (UpsertBulk) + Rekap Kelayakan UAS & Analitik Per MK")
                If Not bulkRekapOk Then allPassed = False

                ' 9. Manajemen Pengguna CRUD + Audit Log + Impor CSV Mahasiswa
                Dim usrRepo As New UserRepository()
                Dim insUsr As Boolean = usrRepo.Insert(New UserAccount() With {.Username = "uji_dosen99", .Password = "rahasia99", .NamaLengkap = "Dosen Uji", .Role = "Dosen"})
                Dim dtUsr As DataTable = usrRepo.GetAll("uji_dosen99", "Dosen")
                Dim usrId As Integer = If(dtUsr.Rows.Count > 0, Convert.ToInt32(dtUsr.Rows(0)("IdUser")), 0)
                Dim pwErr As String = String.Empty
                Dim pwOk As Boolean = usrId > 0 AndAlso DatabaseHelper.ChangePassword(usrId, "rahasia99", "baru12345", pwErr)
                Dim delUsr As Boolean = usrId > 0 AndAlso usrRepo.Delete(usrId)
                DatabaseHelper.LogActivity("Verifikasi", "Uji Otomatis", "Pengujian fitur baru berhasil dijalankan.")
                Dim logRepo As New AuditLogRepository()
                Dim logOk As Boolean = logRepo.GetAll("Verifikasi", "Verifikasi").Rows.Count >= 1
                DatabaseHelper.ExecuteNonQuery("DELETE FROM AuditLog WHERE Modul = 'Verifikasi' OR (Modul = 'Keamanan' AND Username = 'system')")
                Dim usrLogOk As Boolean = insUsr AndAlso pwOk AndAlso delUsr AndAlso logOk
                logs.Add($"[{(If(usrLogOk, "PASS", "FAIL"))}] Manajemen Pengguna + Ganti Password + Audit Log")
                If Not usrLogOk Then allPassed = False

                ' 9b. Uji Parsing URI PostgreSQL Online (Neon / Supabase)
                Dim sampleUri As String = "postgresql://neondb_owner:secret123@ep-cool-cloud.ap-southeast-1.aws.neon.tech:5432/neondb?sslmode=require"
                Dim parsedPg As String = DbConfig.NormalizePostgresConnectionString(sampleUri)
                Dim pgParseOk As Boolean = parsedPg.Contains("ep-cool-cloud.ap-southeast-1.aws.neon.tech") AndAlso
                                           parsedPg.Contains("neondb_owner") AndAlso
                                           parsedPg.Contains("neondb") AndAlso
                                           parsedPg.IndexOf("SSL Mode=Require", StringComparison.OrdinalIgnoreCase) >= 0
                logs.Add($"[{(If(pgParseOk, "PASS", "FAIL"))}] Parsing URI PostgreSQL Online (Neon/Supabase) & Konfigurasi dbconfig.json")
                If Not pgParseOk Then allPassed = False

                ' 10. Render & Capture Real Screenshots for all Forms + CSV & HTML Report Export Test
                Using loginFrm As New FrmLogin()
                    loginFrm.StartPosition = FormStartPosition.Manual
                    loginFrm.Location = New Point(-2000, -2000)
                    loginFrm.Show()
                    loginFrm.txtUsername.Text = "admin"
                    loginFrm.txtPassword.Text = "admin123"
                    loginFrm.lblDbStatus.Text = $"DB: {DatabaseHelper.ActiveEngineLabel} (Terhubung)"
                    loginFrm.lblDbStatus.ForeColor = UiHelper.SuccessColor
                    loginFrm.btnInitDb.Visible = False
                    Application.DoEvents()
                    CaptureFormToPng(loginFrm, Path.Combine(outDir, "01_FrmLogin.png"))
                    loginFrm.Size = New Size(1366, 768)
                    Application.DoEvents()
                    CaptureFormToPng(loginFrm, Path.Combine(outDir, "01b_FrmLogin_FullSize.png"))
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

                    mainFrm.ShowModuleForDemo("jadwal")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "07_FrmJadwalKuliah.png"))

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

                    mainFrm.ShowModuleForDemo("massal")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "08_FrmAbsensiMassal.png"))

                    mainFrm.ShowModuleForDemo("rekap")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "09_FrmRekapLaporan.png"))

                    Dim htmlPath As String = Path.Combine(outDir, "sample_laporan_uas.html")
                    For Each ctrl As Control In mainFrm.pnlContent.Controls
                        If TypeOf ctrl Is FrmRekapLaporan Then
                            Dim rekapFrm As FrmRekapLaporan = DirectCast(ctrl, FrmRekapLaporan)
                            ReportHelper.ExportDataGridViewToHtmlReport(rekapFrm.GridRekapMahasiswa, htmlPath, "Rekap Kehadiran & Kelayakan UAS", "Semua Mata Kuliah")
                            rekapFrm.SelectChartTab()
                            Application.DoEvents()
                            CaptureFormToPng(mainFrm, Path.Combine(outDir, "09b_FrmRekapLaporan_Chart.png"))
                        End If
                    Next
                    Dim htmlOk As Boolean = File.Exists(htmlPath) AndAlso File.ReadAllText(htmlPath).Contains("PRESENSIKU")
                    logs.Add($"[{(If(htmlOk, "PASS", "FAIL"))}] Ekspor Laporan HTML Siap Cetak ({htmlPath})")
                    If Not htmlOk Then allPassed = False

                    mainFrm.ShowModuleForDemo("users")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "10_FrmManajemenUser.png"))

                    mainFrm.ShowModuleForDemo("log")
                    Application.DoEvents()
                    CaptureFormToPng(mainFrm, Path.Combine(outDir, "11_FrmLogAktivitas.png"))

                    mainFrm.Close()
                End Using

                ' 11. Uji Regresi Mode SQLite (memastikan FrmAbsensi & FrmRekapLaporan tidak crash Column Sks null di laptop tanpa LocalDB)
                Dim sqliteErr As String = String.Empty
                DatabaseHelper.ForceSqliteForTesting = True
                Dim sqliteInitOk As Boolean = DatabaseHelper.ReloadConfigurationAndInitialize(sqliteErr)
                Dim sqliteFormsOk As Boolean = False
                If sqliteInitOk Then
                    Using sqliteMain As New FrmMain()
                        sqliteMain.SkipLoginForDemoCapture = True
                        sqliteMain.StartPosition = FormStartPosition.Manual
                        sqliteMain.Location = New Point(-2000, -2000)
                        sqliteMain.Size = New Size(1180, 680)
                        sqliteMain.Show()
                        Application.DoEvents()
                        sqliteMain.ShowModuleForDemo("absensi")
                        Application.DoEvents()
                        sqliteMain.ShowModuleForDemo("rekap")
                        Application.DoEvents()
                        sqliteMain.ShowModuleForDemo("massal")
                        Application.DoEvents()
                        sqliteMain.ShowModuleForDemo("jadwal")
                        Application.DoEvents()
                        sqliteFormsOk = True
                        sqliteMain.Close()
                    End Using
                End If
                DatabaseHelper.ForceSqliteForTesting = False
                DatabaseHelper.ReloadConfigurationAndInitialize(sqliteErr)
                logs.Add($"[{(If(sqliteInitOk AndAlso sqliteFormsOk, "PASS", "FAIL"))}] Uji Regresi Mode SQLite (FrmAbsensi, FrmRekapLaporan, FrmAbsensiMassal, FrmJadwalKuliah tanpa error)")
                If Not (sqliteInitOk AndAlso sqliteFormsOk) Then allPassed = False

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

