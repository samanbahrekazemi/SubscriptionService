namespace SubscriptionService.Api.Helpers
{
    public static class ErrorMessageHelper
    {
        public static string GetValidationErrorMessage(string? lang)
        {
            lang = NormalizeLang(lang);
            return lang switch
            {
                "fa" => "یک یا چند خطا در اعتبارسنجی داده‌ها رخ داده است.",
                _ => "One or more validation errors occurred."
            };
        }

        public static string GetNotFoundMessage(string? lang)
        {
            lang = NormalizeLang(lang);
            return lang switch
            {
                "fa" => "مورد درخواستی یافت نشد.",
                _ => "The requested resource was not found."
            };
        }

        public static string GetServerErrorMessage(string? lang)
        {
            lang = NormalizeLang(lang);
            return lang switch
            {
                "fa" => "خطای داخلی در سرور رخ داده است.",
                _ => "An internal server error occurred."
            };
        }

        private static string NormalizeLang(string? lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
                return "fa";

            lang = lang.ToLowerInvariant();
            if (lang.StartsWith("fa")) return "fa";
            return "en";
        }
    }
}
