using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SSLCertificateCreator;

public class CertificateInfo
{
    public string OpenSSLPath { get; set; } = string.Empty;
    public string CertificateName { get; set; } = string.Empty;

    public string OutputDirectory { get; set; } = string.Empty;

    public bool CreatePrivateKey { get; set; }

    [Range(512, 8192)]
    public int NumBits { get;set;} = 2048;

    public string SubjectAlternativeName_IPs { get; set; } = string.Empty;

    public string SubjectAlternativeName_DNSs { get; set; } = string.Empty;

    public string CountryName { get; set; } = string.Empty;

    public string StateOrProvinceName { get; set; } = string.Empty;

    public string LocalityName { get; set; } = string.Empty;

    public string OrganizationName { get; set; } = string.Empty;

    public string OrganizationalUnitName { get; set; } = string.Empty;

    public string CommonName { get; set; } = string.Empty;

    public string EmailAddress { get; set; } = string.Empty;

    [PasswordPropertyText]
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;

    public string OptionalCompanyName { get; set; } = string.Empty;

    public int ExpirationDay { get; set; } = 365;

    public bool CreatePfx { get; set; } = false;
}
