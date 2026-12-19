using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace ITextLearningStudio.Services;

public class CertGeneratorService
{
    public string DemoP12Path { get; }
    public string DemoP12Password => "123456";

    public CertGeneratorService(IWebHostEnvironment env)
    {
        var certsDir = Path.Combine(env.ContentRootPath, "Assets", "Certs");
        Directory.CreateDirectory(certsDir);
        DemoP12Path = Path.Combine(certsDir, "demo.p12");
        EnsureDemoCertificate();
    }

    public void EnsureDemoCertificate()
    {
        if (File.Exists(DemoP12Path))
            return;

        var random = new SecureRandom();
        var keyGen = new RsaKeyPairGenerator();
        keyGen.Init(new KeyGenerationParameters(random, 2048));
        AsymmetricCipherKeyPair keyPair = keyGen.GenerateKeyPair();

        var certGen = new X509V3CertificateGenerator();
        var serialNumber = BigInteger.ProbablePrime(120, random);
        var subject = new X509Name("CN=iText Learning Studio Demo Signer, O=ITextLearningStudio, C=TH");

        certGen.SetSerialNumber(serialNumber);
        certGen.SetIssuerDN(subject);
        certGen.SetSubjectDN(subject);
        certGen.SetNotBefore(DateTime.UtcNow.AddDays(-1));
        certGen.SetNotAfter(DateTime.UtcNow.AddYears(5));
        certGen.SetPublicKey(keyPair.Public);

        var signatureFactory = new Asn1SignatureFactory("SHA256WITHRSA", keyPair.Private, random);
        X509Certificate cert = certGen.Generate(signatureFactory);

        var store = new Pkcs12StoreBuilder().Build();
        var certEntry = new X509CertificateEntry(cert);
        store.SetKeyEntry(
            "demo-signer",
            new AsymmetricKeyEntry(keyPair.Private),
            new[] { certEntry }
        );

        using var fs = new FileStream(DemoP12Path, FileMode.Create, FileAccess.Write);
        store.Save(fs, DemoP12Password.ToCharArray(), random);
    }

    public byte[] GetDemoP12Bytes()
    {
        EnsureDemoCertificate();
        return File.ReadAllBytes(DemoP12Path);
    }
}
