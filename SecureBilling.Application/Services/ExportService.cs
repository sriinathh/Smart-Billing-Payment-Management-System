using System.Text;

namespace SecureBilling.Application.Services
{
    public static class ExportService
    {
        public static byte[] GenerateCsv<T>(IEnumerable<T> data)
        {
            var builder = new StringBuilder();
            var properties = typeof(T).GetProperties();
            
            // Header
            builder.AppendLine(string.Join(",", properties.Select(p => p.Name)));

            // Body
            foreach (var item in data)
            {
                builder.AppendLine(string.Join(",", properties.Select(p => p.GetValue(item)?.ToString() ?? "")));
            }

            return Encoding.UTF8.GetBytes(builder.ToString());
        }
    }
}
