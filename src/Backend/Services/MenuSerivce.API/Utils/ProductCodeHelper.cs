using System.Globalization;
using System.Text;

namespace MenuService.API.Utils
{
    public static class ProductCodeHelper
    {
        public static string GenerateCode(string productName)
        {

            // 1. Tách lấy chữ cái đầu tiên của mỗi từ
            var words = productName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var initialsBuilder = new StringBuilder();

            foreach (var word in words)
            {
                // Lấy ký tự đầu tiên là chữ cái hoặc số
                var firstChar = word.FirstOrDefault(char.IsLetterOrDigit);
                if (firstChar != default)
                {
                    initialsBuilder.Append(firstChar);
                }
            }

            // 2. Xóa dấu tiếng Việt (VD: "Đ" -> "D", "Phở" -> "P") và in hoa
            var prefix = RemoveDiacritics(initialsBuilder.ToString()).ToUpperInvariant();

            return prefix;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('Đ', 'D')
                .Replace('đ', 'd');
        }
    }
}