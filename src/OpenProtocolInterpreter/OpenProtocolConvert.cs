using OpenProtocolInterpreter.Tightening;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OpenProtocolInterpreter
{
#pragma warning disable IDE0060 // Remove unused parameter
    public class OpenProtocolConvert
    {
        private static readonly IFormatProvider _formatProvider = new CultureInfo("en-US");
        private static readonly DateTimeOffset _unixEpoch = DateTimeOffset.FromUnixTimeSeconds(0);

        public static string ToString(bool value)
            => value ? "1" : "0";

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, bool value)
            => ToString(value);

        public static bool ToBoolean(string value)
            => ToBoolean(value.AsSpan());

        public static bool ToBoolean(ReadOnlySpan<char> value)
        {
            int intValue = 0;
#if NETSTANDARD2_0
            if (!value.IsEmpty) int.TryParse(value.ToString(), out intValue);
#else
            if (!value.IsEmpty) int.TryParse(value, out intValue);
#endif
            return Convert.ToBoolean(intValue);
        }

        public static string ToString(DateTime value)
            => value.ToString("yyyy-MM-dd:HH:mm:ss");

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, DateTime value)
            => ToString(value);

        public static DateTime ToDateTime(string value)
            => ToDateTime(value.AsSpan());

        public static DateTime ToDateTime(ReadOnlySpan<char> value)
        {
            var convertedValue = DateTime.Now;
            if (value.IsWhiteSpace())
                return convertedValue;

            Span<char> buffer = stackalloc char[19];
            value.Slice(0, 10).CopyTo(buffer);
            buffer[10] = ' ';
            value.Slice(11, 8).CopyTo(buffer.Slice(11));

#if NETSTANDARD2_0
            DateTime.TryParse(buffer.ToString(), out convertedValue);
#else
            DateTime.TryParse(buffer, out convertedValue);
#endif
            return convertedValue;
        }

        public static string ToString(DateTimeOffset value)
            => ToString('0', 10, PaddingOrientation.LeftPadded, value);

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, DateTimeOffset value)
            => ToString(paddingChar, size, orientation, value.ToUnixTimeSeconds());

        public static DateTimeOffset ToUnixDateTime(string value)
           => ToUnixDateTime(value.AsSpan());

        public static DateTimeOffset ToUnixDateTime(ReadOnlySpan<char> value)
        {
            if (value.IsWhiteSpace())
                return _unixEpoch;

            var unixTimestamp = ToInt64(value);
            return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
        }

        public static string ToString(decimal value)
        {
            return value.ToString("00.0###", _formatProvider);
        }

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, decimal value)
        {
            var str = ToString(value);
            return TruncatePadded(paddingChar, size, orientation, str);
        }

        public static decimal ToDecimal(string value)
            => ToDecimal(value.AsSpan());

        public static decimal ToDecimal(ReadOnlySpan<char> value)
        {
            decimal decimalValue = 0;
            if (value.IsWhiteSpace())
                return decimalValue;

#if NETSTANDARD2_0
            decimal.TryParse(value.ToString().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowExponent, _formatProvider, out decimalValue);
#else
            Span<char> buffer = value.Length <= 64 ? stackalloc char[value.Length] : new char[value.Length];
            value.CopyTo(buffer);
            for (int i = 0; i < buffer.Length; i++)
            {
                if (buffer[i] == ',')
                    buffer[i] = '.';
            }
            decimal.TryParse(buffer, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowExponent, _formatProvider, out decimalValue);
#endif
            return decimalValue;
        }

        public static string TruncatedDecimalToString(decimal value)
            => TruncatedDecimalToString(value, 2);

        public static string TruncatedDecimalToString(decimal value, int decimalDigits)
        {
            var decimals = (decimal)Math.Pow(10, decimalDigits);
            long convertedValue = (long)(Math.Round(value, decimalDigits) * decimals);
            return convertedValue.ToString();
        }

        public static string TruncatedDecimalToString(char paddingChar, int size, PaddingOrientation orientation, decimal value)
            => TruncatedDecimalToString(paddingChar, size, orientation, value, 2);

        public static string TruncatedDecimalToString(char paddingChar, int size, PaddingOrientation orientation, decimal value, int decimalDigits)
        {
            if (value < 0)
            {
                return string.Concat("-", TruncatePadded(paddingChar, size - 1, orientation, TruncatedDecimalToString(-value, decimalDigits)));
            }

            return TruncatePadded(paddingChar, size, orientation, TruncatedDecimalToString(value, decimalDigits));
        }

        public static decimal ToTruncatedDecimal(string value)
            => ToTruncatedDecimal(value, 2);

        public static decimal ToTruncatedDecimal(string value, int decimalDigits)
            => ToTruncatedDecimal(value.AsSpan(), decimalDigits);

        public static decimal ToTruncatedDecimal(ReadOnlySpan<char> value)
            => ToTruncatedDecimal(value, 2);

        public static decimal ToTruncatedDecimal(ReadOnlySpan<char> value, int decimalDigits)
        {
            var decimals = (decimal)Math.Pow(10, decimalDigits);
            long longValue = ToInt64(value);
            return longValue / decimals;
        }

        public static string ToString(int value)
            => value.ToString();

        public static string ToString<TEnum>(TEnum value) where TEnum : struct, Enum
           => ToString(value.GetHashCode());

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, int value)
        {
            if (value < 0)
            {
                return string.Concat("-", TruncatePadded(paddingChar, size - 1, orientation, ToString(-value)));
            }

            return TruncatePadded(paddingChar, size, orientation, ToString(value));
        }

        public static string ToString<TEnum>(char paddingChar, int size, PaddingOrientation orientation, TEnum value) where TEnum : struct, Enum
            => TruncatePadded(paddingChar, size, orientation, ToString(value));

        public static int ToInt32(string value)
        {
            int.TryParse(value, out int convertedValue);
            return convertedValue;
        }

        public static int ToInt32(ReadOnlySpan<char> value)
        {
#if NETSTANDARD2_0
            return ToInt32(value.ToString());
#else
            int.TryParse(value, out int convertedValue);
            return convertedValue;
#endif
        }

        public static string ToString(long value)
           => value.ToString();

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, long value)
        {
            if (value < 0)
            {
                return string.Concat("-", TruncatePadded(paddingChar, size - 1, orientation, ToString(-value)));
            }
            return TruncatePadded(paddingChar, size, orientation, ToString(value));
        }

        public static long ToInt64(string value)
        {
            long.TryParse(value.ToString(), out long convertedValue);
            return convertedValue;
        }

        public static long ToInt64(ReadOnlySpan<char> value)
        {
#if NETSTANDARD2_0
            return ToInt64(value.ToString());
#else
            long.TryParse(value, out long convertedValue);
            return convertedValue;
#endif
        }

        public static string ToString(char paddingChar, int size, PaddingOrientation orientation, List<VariableDataField> value)
            => ToString(value);

        public static string ToString(List<VariableDataField> value)
        {
            var builder = new StringBuilder();
            foreach (var v in value)
            {
                builder.Append(v.Pack());
            }
            return builder.ToString();
        }

        public static bool GetBit(byte b, int bitNumber) => (b & (1 << bitNumber - 1)) != 0;

        public static byte ToByte(bool[] values)
        {
            byte result = 0;
            int index = 9 - values.Length;
            foreach (bool b in values)
            {
                if (b)
                    result |= (byte)(1 << (index - 1));

                index++;
            }

            return result;
        }

        public static string TruncatePadded(char paddingChar, int size, PaddingOrientation orientation, string value)
            => TruncatePadded(paddingChar, size, orientation, value.AsSpan());

        public static string TruncatePadded(char paddingChar, int size, PaddingOrientation orientation, ReadOnlySpan<char> value)
        {
            var truncated = size > 0 && value.Length > size ? value.Slice(0, size) : value;
            int resultLength = Math.Max(size, truncated.Length);

            Span<char> buffer = resultLength <= 128 ? stackalloc char[resultLength] : new char[resultLength];
            buffer.Fill(paddingChar);

            if (orientation == PaddingOrientation.RightPadded)
                truncated.CopyTo(buffer);
            else
                truncated.CopyTo(buffer.Slice(resultLength - truncated.Length));

            return buffer.ToString();
        }
    }
}
