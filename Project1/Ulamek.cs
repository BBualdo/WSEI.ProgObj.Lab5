using System;

namespace Project1;

/// <summary>
/// Reprezentuje niemutowalny ułamek zwykły.
/// </summary>
public readonly struct Ulamek : IEquatable<Ulamek>, IComparable<Ulamek>, IComparable
{
    public int Licznik { get; }
    public int Mianownik { get; }

    public Ulamek(int licznik, int mianownik)
    {
        if (mianownik == 0) throw new DivideByZeroException("Mianownik nie może być zerem.");
        
        int znak = mianownik < 0 ? -1 : 1;
        int nwd = NWD(Math.Abs(licznik), Math.Abs(mianownik));

        Licznik = (licznik * znak) / nwd;
        Mianownik = Math.Abs(mianownik) / nwd;
    }

    /// <summary>
    /// Oblicza największy wspólny dzielnik.
    /// </summary>
    /// <param name="a">Licznik</param>
    /// <param name="b">Mianownik</param>
    /// <returns>Liczba, przez którą należy podzielić licznik i mianownik ułamka, aby otrzymać najbardziej skróconą formę.</returns>
    private static int NWD(int a, int b) => b == 0 ? a : NWD(b, a % b);

    public override string ToString() => Mianownik == 1 ? $"{Licznik}" : $"{Licznik}/{Mianownik}";

    public static Ulamek operator +(Ulamek u1, Ulamek u2) => 
        new Ulamek(u1.Licznik * u2.Mianownik + u2.Licznik * u1.Mianownik, u1.Mianownik * u2.Mianownik);
    
    public static Ulamek operator -(Ulamek u1, Ulamek u2) => 
        new Ulamek(u1.Licznik * u2.Mianownik - u2.Licznik * u1.Mianownik, u1.Mianownik * u2.Mianownik);
    
    public static Ulamek operator *(Ulamek u1, Ulamek u2) => 
        new Ulamek(u1.Licznik * u2.Licznik, u1.Mianownik * u2.Mianownik);
    
    public static Ulamek operator /(Ulamek u1, Ulamek u2)
    {
        if (u2.Licznik == 0) throw new DivideByZeroException("Nie można dzielić przez zero.");
        return new Ulamek(u1.Licznik * u2.Mianownik, u1.Mianownik * u2.Licznik);
    }

    public static bool operator ==(Ulamek u1, Ulamek u2) => u1.Equals(u2);
    public static bool operator !=(Ulamek u1, Ulamek u2) => !u1.Equals(u2);
    public static bool operator <(Ulamek u1, Ulamek u2) => u1.CompareTo(u2) < 0;
    public static bool operator >(Ulamek u1, Ulamek u2) => u1.CompareTo(u2) > 0;
    public static bool operator <=(Ulamek u1, Ulamek u2) => u1.CompareTo(u2) <= 0;
    public static bool operator >=(Ulamek u1, Ulamek u2) => u1.CompareTo(u2) >= 0;

    public bool Equals(Ulamek other) => Licznik == other.Licznik && Mianownik == other.Mianownik;
    public override bool Equals(object? obj) => obj is Ulamek u && Equals(u);
    public override int GetHashCode() => HashCode.Combine(Licznik, Mianownik);

    public int CompareTo(Ulamek other)
    {
        long l1 = (long)Licznik * other.Mianownik;
        long l2 = (long)other.Licznik * Mianownik;
        return l1.CompareTo(l2);
    }

    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        if (obj is Ulamek u) return CompareTo(u);
        throw new ArgumentException("Obiekt musi być typu Ulamek.");
    }
    
    public static implicit operator double(Ulamek u) => (double)u.Licznik / u.Mianownik;
    public static explicit operator Ulamek(int i) => new Ulamek(i, 1);
}

public static class UlamekExtensions
{
    public static Ulamek Odwrotnosc(this Ulamek u) => new Ulamek(u.Mianownik, u.Licznik);
}