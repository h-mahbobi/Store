using System.Configuration;

namespace store.Configuration
{
    public static class StoreSettings
    {
        public static string MyDomain => AppSetting("MyDomain", "http://localhost:7881");

        public static string SmtpHost => AppSetting("SmtpHost", "webmail.packsun.ir");

        public static string SmtpPassword => AppSetting("SmtpPassword");

        public static string SmtpFromAddress => AppSetting("SmtpFromAddress", "noreply@packsun.ir");

        public static string SmtpReplyAddress => AppSetting("SmtpReplyAddress", "replay@packsun.ir");

        public static string ZarinPalMerchantCode => AppSetting("ZarinPalMerchantCode");

        public static string ZarinPalSandboxPayUrl =>
            AppSetting("ZarinPalSandboxPayUrl", "https://sandbox.zarinpal.com/pg/StartPay/");

        public static string ReCaptchaPublicKey => AppSetting("reCaptchaPublicKey");

        public static string ReCaptchaPrivateKey => AppSetting("reCaptchaPrivateKey");

        public static string PaymentCallbackUrl(int factorId)
        {
            var baseUrl = AppSetting("ZarinPalCallbackBaseUrl", MyDomain).TrimEnd('/');
            return baseUrl + "/Checkout/Payment/" + factorId;
        }

        private static string AppSetting(string key, string defaultValue = null)
        {
            return ConfigurationManager.AppSettings[key] ?? defaultValue;
        }
    }
}
