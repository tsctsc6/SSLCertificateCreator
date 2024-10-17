using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace SSLCertificateCreator;

public class CertificateInfo
{
    [PropertyOrder(0)]
    public string OpenSSLPath { get; set; } = string.Empty;

    [PropertyOrder(1)]
    public string OutputDirectory { get; set; } = string.Empty;

    [PropertyOrder(2)]
    public string CertificateName { get; set; } = string.Empty;

    [PropertyOrder(3)]
    public bool CreatePrivateKey { get; set; }

    [PropertyOrder(4)]
    [Range(512, 8192)]
    public int NumBits { get;set;} = 2048;

    [PropertyOrder(5)]
    public string SubjectAlternativeName_IPs { get; set; } = string.Empty;

    [PropertyOrder(6)]
    public string SubjectAlternativeName_DNSs { get; set; } = string.Empty;

    [PropertyOrder(7)]
    public string CountryName { get; set; } = string.Empty;

    [PropertyOrder(8)]
    public string StateOrProvinceName { get; set; } = string.Empty;

    [PropertyOrder(9)]
    public string LocalityName { get; set; } = string.Empty;

    [PropertyOrder(10)]
    public string OrganizationName { get; set; } = string.Empty;

    [PropertyOrder(11)]
    public string OrganizationalUnitName { get; set; } = string.Empty;

    [PropertyOrder(12)]
    public string CommonName { get; set; } = string.Empty;

    [PropertyOrder(13)]
    public string EmailAddress { get; set; } = string.Empty;

    [PropertyOrder(14)]
    public string OptionalCompanyName { get; set; } = string.Empty;

    [PropertyOrder(15)]
    public int ExpirationDay { get; set; } = 365;

    [PropertyOrder(16)]
    public bool CreatePfx { get; set; } = false;

    [PropertyOrder(17)]
    [PasswordPropertyText]
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;
}
