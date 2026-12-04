Imports System.IO
Imports System.Text.Json
Imports Npgsql

''' <summary>
''' Konfigurasi koneksi database eksternal (disimpan di dbconfig.json di sebelah file .exe).
''' Mendukung mode Auto (LocalDB/SQLite), PostgreSQL Online (Neon/Supabase), dan SQL Server Online (MonsterASP/Somee/Azure).
''' </summary>
Public Class DbConfig
    Public Property Provider As String = "Auto"
    Public Property ConnectionString As String = String.Empty

    Public Shared ReadOnly Property ConfigFilePath As String
        Get
            Return Path.Combine(AppContext.BaseDirectory, "dbconfig.json")
        End Get
    End Property

    Public Shared Function Load() As DbConfig
        Try
            Dim path As String = ConfigFilePath
            If Not File.Exists(path) Then
                Return New DbConfig()
            End If
            Dim json As String = File.ReadAllText(path)
            Dim cfg As DbConfig = JsonSerializer.Deserialize(Of DbConfig)(json, New JsonSerializerOptions() With {
                .PropertyNameCaseInsensitive = True
            })
            If cfg Is Nothing Then Return New DbConfig()
            If String.IsNullOrWhiteSpace(cfg.Provider) Then cfg.Provider = "Auto"
            If cfg.ConnectionString Is Nothing Then cfg.ConnectionString = String.Empty
            Return cfg
        Catch
            Return New DbConfig()
        End Try
    End Function

    Public Sub Save()
        Dim json As String = JsonSerializer.Serialize(Me, New JsonSerializerOptions() With {
            .WriteIndented = True
        })
        File.WriteAllText(ConfigFilePath, json)
    End Sub

    Public Shared Sub ResetToLocal()
        Dim cfg As New DbConfig() With {.Provider = "Auto", .ConnectionString = String.Empty}
        cfg.Save()
    End Sub

    ''' <summary>
    ''' Mengonversi URI PostgreSQL (postgresql://user:pass@host:port/db?sslmode=require) dari Neon/Supabase
    ''' menjadi ADO.NET Connection String Npgsql yang valid.
    ''' </summary>
    Public Shared Function NormalizePostgresConnectionString(rawInput As String) As String
        Dim trimmed As String = If(rawInput, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(trimmed) Then Return String.Empty

        If Not (trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) OrElse
                trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)) Then
            Return trimmed
        End If

        Dim uri As New Uri(trimmed)
        Dim builder As New NpgsqlConnectionStringBuilder() With {
            .Host = uri.Host,
            .Port = If(uri.Port > 0, uri.Port, 5432),
            .Database = uri.AbsolutePath.TrimStart("/"c),
            .SslMode = SslMode.Require,
            .Timeout = 10
        }

        If Not String.IsNullOrEmpty(uri.UserInfo) Then
            Dim colonIdx As Integer = uri.UserInfo.IndexOf(":"c)
            If colonIdx >= 0 Then
                builder.Username = Uri.UnescapeDataString(uri.UserInfo.Substring(0, colonIdx))
                builder.Password = Uri.UnescapeDataString(uri.UserInfo.Substring(colonIdx + 1))
            Else
                builder.Username = Uri.UnescapeDataString(uri.UserInfo)
            End If
        End If

        Dim query As String = uri.Query.TrimStart("?"c)
        If Not String.IsNullOrWhiteSpace(query) Then
            For Each pair As String In query.Split("&"c, StringSplitOptions.RemoveEmptyEntries)
                Dim eqIdx As Integer = pair.IndexOf("="c)
                If eqIdx <= 0 Then Continue For
                Dim k As String = Uri.UnescapeDataString(pair.Substring(0, eqIdx)).Trim().ToLowerInvariant()
                Dim v As String = Uri.UnescapeDataString(pair.Substring(eqIdx + 1)).Trim().ToLowerInvariant()
                If k = "sslmode" Then
                    Select Case v
                        Case "disable" : builder.SslMode = SslMode.Disable
                        Case "prefer" : builder.SslMode = SslMode.Prefer
                        Case "require" : builder.SslMode = SslMode.Require
                        Case "verify-ca", "verifyca" : builder.SslMode = SslMode.VerifyCA
                        Case "verify-full", "verifyfull" : builder.SslMode = SslMode.VerifyFull
                    End Select
                End If
            Next
        End If

        Return builder.ConnectionString
    End Function
End Class

