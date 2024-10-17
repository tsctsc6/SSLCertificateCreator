using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IniParser;
using IniParser.Model;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace SSLCertificateCreator;

public partial class MainWindowViewModel : ObservableObject
{
    static readonly JsonSerializerOptions jso = new()
    {
        WriteIndented = true,
    };

    [ObservableProperty]
    private CertificateInfo certificateInfo;

    private string configPath = string.Empty;

    public MainWindowViewModel()
    {
        CertificateInfo = new CertificateInfo();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var dialog = new OpenFileDialog()
        {
            DefaultExt = ".json",
            Filter = "Json Files | *.json",
        };
        if (dialog.ShowDialog() is true)
        {
            configPath = dialog.FileName;
            CertificateInfo = JsonSerializer.Deserialize<CertificateInfo>(await File.ReadAllBytesAsync(dialog.FileName))!;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var dialog = new SaveFileDialog()
        {
            FileName = $"{CertificateInfo.CertificateName}.CertificateInfo",
            DefaultExt = ".json",
            Filter = "Json Files | *.json",
            Title = "Save"
        };
        if (dialog.ShowDialog() is true)
            await File.WriteAllBytesAsync(dialog.FileName, JsonSerializer.SerializeToUtf8Bytes(CertificateInfo, jso));
    }

    [RelayCommand]
    private async Task CreateAsync()
    {
        string openSSLPath;
        if (string.IsNullOrEmpty(CertificateInfo.OpenSSLPath)) openSSLPath = "openssl";
        else openSSLPath = CertificateInfo.OpenSSLPath;

        if (CertificateInfo.CreatePrivateKey)
        {
            Process process1 = new()
            {
                StartInfo = new()
                {
                    FileName = openSSLPath,
                    Arguments = $"genrsa -out {GetFileName("key")} {CertificateInfo.NumBits}",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    RedirectStandardInput = true,
                    CreateNoWindow = true
                },
            };
            process1.Start();
            await process1.WaitForExitAsync();
            if (process1.ExitCode != 0) return;
        }

        var parser = new FileIniDataParser();
        IniData data = parser.ReadFile("openssl.WithoutComment.cnf");
        data["v3_req"].AddKey("subjectAltName");
        data["v3_req"]["subjectAltName"] = "@alternate_names";
        data.Sections.AddSection("alternate_names");
        foreach ((string s, int i) in CertificateInfo.SubjectAlternativeName_IPs.Split(',').Select((s, i) => (s.Trim(), i)))
        {
            data["alternate_names"].AddKey($"IP.{i}");
            data["alternate_names"][$"IP.{i}"] = s;
        }
        foreach ((string s, int i) in CertificateInfo.SubjectAlternativeName_DNSs.Split(',').Select((s, i) => (s.Trim(), i)))
        {
            data["alternate_names"].AddKey($"DNS.{i}");
            data["alternate_names"][$"DNS.{i}"] = s;
        }
        parser.WriteFile(Path.Combine(CertificateInfo.OutputDirectory, "openssl.cnf"), data);

        Process process2 = new()
        {
            StartInfo = new()
            {
                FileName = openSSLPath,
                Arguments = $"req -new -key {GetFileName("key")} -out {GetFileName("csr")} -config {Path.Combine(CertificateInfo.OutputDirectory, "openssl.cnf")}",
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                RedirectStandardInput = true,
                CreateNoWindow = true
            }
        };
        process2.Start();
        await process2.StandardInput.WriteLineAsync(CertificateInfo.CountryName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.StateOrProvinceName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.LocalityName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.OrganizationName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.OrganizationalUnitName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.CommonName);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.EmailAddress);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.Password);
        await process2.StandardInput.WriteLineAsync(CertificateInfo.OptionalCompanyName);
        await process2.WaitForExitAsync();
        if (process2.ExitCode != 0) return;

        Process process3 = new()
        {
            StartInfo = new()
            {
                FileName = openSSLPath,
                Arguments = $"x509 -req -days {CertificateInfo.ExpirationDay} -in {GetFileName("csr")} -signkey {GetFileName("key")} -out {GetFileName("crt")} -extfile {Path.Combine(CertificateInfo.OutputDirectory, "openssl.cnf")} -extensions v3_req",
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                RedirectStandardInput = true,
                CreateNoWindow = true
            }
        };
        process3.Start();
        await process3.WaitForExitAsync();
        if (process3.ExitCode != 0) return;

        if (CertificateInfo.CreatePfx)
        {
            Process process4 = new()
            {
                StartInfo = new()
                {
                    FileName = openSSLPath,
                    Arguments = $"pkcs12 -export -out {GetFileName("pfx")} -inkey {GetFileName("key")} -in {GetFileName("crt")}",
                    RedirectStandardError = false,
                    RedirectStandardOutput = false,
                    RedirectStandardInput = true,
                    CreateNoWindow = false
                }
            };
            process4.Start();
            await process4.WaitForExitAsync();
        }
    }

    private string GetFileName(string ext)
    {
        if (string.IsNullOrEmpty(CertificateInfo.OutputDirectory))
            return Path.Combine(Path.GetDirectoryName(configPath) ?? string.Empty, $"{CertificateInfo.CertificateName}.{ext}");
        return Path.Combine(CertificateInfo.OutputDirectory, $"{CertificateInfo.CertificateName}.{ext}");
    }
}
