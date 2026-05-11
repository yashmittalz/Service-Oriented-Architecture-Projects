using System;
using System.Web.Http;

namespace CurrencyConverterREST.Controllers
{
    public class CurrencyController : ApiController
    {
        /// <summary>
        /// Converts currency based on a simple hardcoded exchange rate table.
        /// </summary>
        [HttpGet]
        [Route("api/currency/{amount}/{from}/{to}")]
        public decimal GetConvertedAmount(decimal amount, string from, string to)
        {
            // Simple hardcoded rates (relative to USD)
            decimal usdRate = 1.0m;
            decimal eurRate = 0.92m;
            decimal gbpRate = 0.79m;

            // Simplified conversion logic: convert FROM to USD, then USD to TO
            decimal fromRate = (from.ToUpper() == "EUR") ? eurRate : (from.ToUpper() == "GBP" ? gbpRate : usdRate);
            decimal toRate = (to.ToUpper() == "EUR") ? eurRate : (to.ToUpper() == "GBP" ? gbpRate : usdRate);

            decimal usdAmount = amount / fromRate;
            return Math.Round(usdAmount * toRate, 2);
        }
    }
}