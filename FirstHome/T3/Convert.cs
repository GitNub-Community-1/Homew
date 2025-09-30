using System;

namespace T3;

    public static class CurrencyConverter
    {
        private static decimal USD_EUR = 0.92m;
        private static decimal EUR_USD = 1.09m;
        private static decimal USD_UZS = 12500m;
        private static decimal UZS_USD = 0.00008m;
        private static decimal EUR_UZS = 13700m;
        private static decimal UZS_EUR = 0.000073m;

        public static decimal ConvertUsdToEur(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * USD_EUR, 2);
        }

        public static decimal ConvertEurToUsd(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * EUR_USD, 2);
        }

        public static decimal ConvertUsdToUzs(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * USD_UZS, 2);
        }

        public static decimal ConvertUzsToUsd(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * UZS_USD, 2);
        }

        public static decimal ConvertEurToUzs(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * EUR_UZS, 2);
        }

        public static decimal ConvertUzsToEur(decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * UZS_EUR, 2);
        }

        public static decimal ConvertCustom(decimal amount, decimal rate)
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            return Math.Round(amount * rate, 2);
        }
    }

