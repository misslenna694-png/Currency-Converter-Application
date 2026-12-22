
using System.Collections.Generic;

namespace Currency_Converter_Application.Models
{
    public class ExchangeData
    {
        public string Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
