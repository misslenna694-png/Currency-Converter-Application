
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Currency_Converter_Application.Models;

namespace Currency_Converter_Application.Services
{
    public class CurrencyService
    {
        private readonly SortedList<string, ExchangeData> archive =
            new SortedList<string, ExchangeData>();

        public CurrencyService()
        {
            LoadDefaultFiles();
        }

        private void LoadDefaultFiles()
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Data");

            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException(
                    "مجلد Data غير موجود.");

            string[] files = Directory.GetFiles(folder, "*.json");

            if (files.Length == 0)
                throw new FileNotFoundException(
                    "لا توجد ملفات JSON في مجلد Data.");

            foreach (string file in files)
                ImportFile(file);

            if (archive.Count == 0)
                throw new InvalidDataException(
                    "لم يتم تحميل أي بيانات صالحة.");
        }

        public void ImportFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "الملف غير موجود.", filePath);

            string json = File.ReadAllText(filePath);

            ExchangeData data =
                JsonConvert.DeserializeObject<ExchangeData>(json);

            ValidateData(data);

            string date = DateTime.ParseExact(
                data.Date, "yyyy-MM-dd",
                CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");

            if (archive.ContainsKey(date))
                archive[date] = data;
            else
                archive.Add(date, data);
        }

        private void ValidateData(ExchangeData data)
        {
            if (data == null ||
                string.IsNullOrWhiteSpace(data.Date))
                throw new InvalidDataException(
                    "بيانات الملف غير صالحة.");

            DateTime parsed;

            if (!DateTime.TryParseExact(
                data.Date, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out parsed))
                throw new InvalidDataException(
                    "تاريخ الملف غير صحيح.");

            if (data.Base != "USD")
                throw new InvalidDataException(
                    "العملة الأساسية يجب أن تكون USD.");

            if (data.Rates == null ||
                !data.Rates.ContainsKey("USD") ||
                data.Rates["USD"] != 1m)
                throw new InvalidDataException(
                    "يجب أن يكون سعر USD مساوياً 1.");

            foreach (var item in data.Rates)
            {
                if (string.IsNullOrWhiteSpace(item.Key) ||
                    item.Value <= 0)
                    throw new InvalidDataException(
                        "يوجد رمز أو سعر عملة غير صالح.");
            }
        }

        public IList<string> GetAvailableDates()
        {
            return new List<string>(archive.Keys);
        }

        public ExchangeData GetDataByDate(string date)
        {
            ExchangeData data;
            return archive.TryGetValue(date, out data)
                ? data : null;
        }

        public ExchangeData GetLatestData()
        {
            return archive.Count == 0
                ? null : archive.Values[archive.Count - 1];
        }

        public int GetAvailableDaysCount()
        {
            return archive.Count;
        }

        public decimal ConvertCurrency(
            decimal amount, string from, string to)
        {
            if (amount < 0)
                throw new ArgumentException(
                    "المبلغ لا يمكن أن يكون سالباً.");

            ExchangeData latest = GetLatestData();

            if (latest == null ||
                !latest.Rates.ContainsKey(from) ||
                !latest.Rates.ContainsKey(to))
                throw new ArgumentException(
                    "العملة غير متوفرة.");

            return amount *
                (latest.Rates[to] / latest.Rates[from]);
        }
    }
}
