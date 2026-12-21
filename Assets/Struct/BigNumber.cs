using UnityEngine;


using System;
using System.Globalization;

public struct BigNumber : IComparable<BigNumber>
{
    public double Mantissa { get; private set; }
    public long Exponent { get; private set; }

    public BigNumber(double mantissa, long exponent = 0)
    {
        Mantissa = mantissa;
        Exponent = exponent;
        Normalize();
    }


    public static implicit operator BigNumber(double value)
        => new BigNumber(value);
    
    public static BigNumber operator +(BigNumber a, BigNumber b)
    {
        if (a.Mantissa == 0) return b;
        if (b.Mantissa == 0) return a;

        long diff = a.Exponent - b.Exponent;

        if (diff > 308) return a;
        if (diff < -308) return b;

        if (diff >= 0)
            return new BigNumber(
                a.Mantissa + b.Mantissa * Math.Pow(10, -diff),
                a.Exponent);

        return new BigNumber(
            a.Mantissa * Math.Pow(10, diff) + b.Mantissa,
            b.Exponent);
    }
    
    public static BigNumber operator -(BigNumber a, BigNumber b)
        => a + new BigNumber(-b.Mantissa, b.Exponent);
    
    public static BigNumber operator *(BigNumber a, BigNumber b)
        => new BigNumber(
            a.Mantissa * b.Mantissa,
            checked(a.Exponent + b.Exponent));
    
    public static BigNumber operator /(BigNumber a, BigNumber b)
    {
        if (b.Mantissa == 0)
            throw new DivideByZeroException();

        return new BigNumber(
            a.Mantissa / b.Mantissa,
            checked(a.Exponent - b.Exponent));
    }
    
    public int CompareTo(BigNumber other)
    {
        if (Mantissa < 0 && other.Mantissa >= 0) return -1;
        if (Mantissa >= 0 && other.Mantissa < 0) return 1;

        if (Mantissa < 0)
            return -new BigNumber(-Mantissa, Exponent)
                .CompareTo(new BigNumber(-other.Mantissa, other.Exponent));

        if (Exponent != other.Exponent)
            return Exponent.CompareTo(other.Exponent);

        return Mantissa.CompareTo(other.Mantissa);
    }

    public static bool operator >(BigNumber a, BigNumber b)
        => a.CompareTo(b) > 0;

    public static bool operator <(BigNumber a, BigNumber b)
        => a.CompareTo(b) < 0;

    public static bool operator >=(BigNumber a, BigNumber b)
        => a.CompareTo(b) >= 0;

    public static bool operator <=(BigNumber a, BigNumber b)
        => a.CompareTo(b) <= 0;

    public override string ToString()
    {
        return $"{Mantissa.ToString("0.##", CultureInfo.InvariantCulture)}e{Exponent}";
    }

    public string ToShortString()
    {
        string[] suffixes =
        {
            "", "K", "M", "B", "T",
            "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
        };

        if (Mantissa == 0)
            return "0";

        if (Exponent < 0)
            return ToString();

        long tier = Exponent / 3;

        if (tier < suffixes.Length)
        {
            double value = Mantissa *
                Math.Pow(10, Exponent % 3);

            return value.ToString("0.##", CultureInfo.InvariantCulture)
                + suffixes[tier];
        }

        return ToString();
    }
    
    private void Normalize()
    {
        if (Mantissa == 0)
        {
            Exponent = 0;
            return;
        }

        if (double.IsNaN(Mantissa) || double.IsInfinity(Mantissa))
            throw new ArgumentOutOfRangeException(nameof(Mantissa));

        long shift = (long)Math.Floor(Math.Log10(Math.Abs(Mantissa)));

        Mantissa /= Math.Pow(10, shift);
        Exponent = checked(Exponent + shift);
    }
}
