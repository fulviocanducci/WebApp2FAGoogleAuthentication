using QRCoder;
namespace WebApp.Models
{
    public class QRCodeOtpAuth
    {
        public QRCodeOtpAuth() { }
        public QRCodeOtpAuth(string secret, string issuer, string email)
        {
            Secret = secret;
            Issuer = issuer;
            Email = email;
        }

        public string Secret { get; private set; } = string.Empty;
        public string Issuer { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;

        public string GetQrCodeUrl()
        {
            return $"otpauth://totp/{Issuer}:{Email}?secret={Secret}&issuer={Issuer}";
        }

        public string GetQrCodeImageBase64()
        {
            using QRCodeGenerator qrGenerator = new QRCodeGenerator();
            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(GetQrCodeUrl(), QRCodeGenerator.ECCLevel.Q);
            using Base64QRCode qrCode = new Base64QRCode(qrCodeData);
            string imageBase64 = qrCode.GetGraphic(20);
            return imageBase64;
        }

        public string RenderQrCodeImageBase64(string secret, string issuer, string email)
        {
            Secret = secret;
            Issuer = issuer;
            Email = email;
            return GetQrCodeImageBase64();
        }
    }
}
