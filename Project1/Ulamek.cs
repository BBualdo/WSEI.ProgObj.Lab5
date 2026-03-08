using System.Linq;

namespace Project1;

public struct Ulamek : IComparable
{
    public int Licznik;
    public int Mianownik;

    public Ulamek(int licznik, int mianownik)
    {
        if (mianownik == 0) throw new DivideByZeroException();
        
        Licznik = licznik;
        Mianownik = mianownik;
    }

    public override string ToString()
    {
        return $"{Licznik}/{Mianownik}";
    }

    public int CompareTo(object? obj)
    {
        throw new NotImplementedException();
    }

    public static Ulamek operator +(Ulamek u1, Ulamek u2)
    {
        int wspolnyMianownik = u1.Mianownik * u2.Mianownik;
        int skalar1 = wspolnyMianownik / u1.Mianownik;
        int skalar2 = wspolnyMianownik / u2.Mianownik;

        int licznik = u1.Licznik * skalar1 + u2.Licznik * skalar2;
        return new Ulamek(licznik, wspolnyMianownik);
    }

    public static Ulamek operator -(Ulamek u1, Ulamek u2)
    {
        int wspolnyMianownik = u1.Mianownik * u2.Mianownik;
        int skalar1 = wspolnyMianownik / u1.Mianownik;
        int skalar2 = wspolnyMianownik / u2.Mianownik;

        int licznik = u1.Licznik * skalar1 - u2.Licznik * skalar2;
        return new Ulamek(licznik, wspolnyMianownik);
    }
    
    public static Ulamek operator *(Ulamek u1, Ulamek u2)
    {
        return new Ulamek(u1.Licznik * u2.Licznik, u1.Mianownik * u2.Mianownik);
    }

    public static Ulamek operator /(Ulamek u1, Ulamek u2)
    {
        if (u2 == 0) throw new DivideByZeroException();
        
        return new Ulamek(u1.Licznik * u2.Mianownik, u1.Mianownik * u2.Licznik);
    }

    public static bool operator >(Ulamek u1, Ulamek u2)
    {
        return u1.Licznik * u2.Mianownik > u2.Licznik * u2.Mianownik;
    }
    
    public static bool operator <(Ulamek u1, Ulamek u2)
    {
        return u1.Licznik * u2.Mianownik < u2.Licznik * u2.Mianownik;
    }

    public static bool operator ==(Ulamek u1, Ulamek u2)
    {
        return u1.Licznik == u2.Licznik && u1.Mianownik == u2.Mianownik;
    }
    
    public static bool operator !=(Ulamek u1, Ulamek u2)
    {
        return u1.Licznik != u2.Licznik || u1.Mianownik != u2.Mianownik;
    }
    
    public static bool operator ==(Ulamek u, int num)
    {
        Ulamek ulamek = new Ulamek(num, 1);
        return u == ulamek;
    }
    
    public static bool operator !=(Ulamek u, int num)
    {
        Ulamek ulamek = new Ulamek(num, 1);
        return u != ulamek;
    }

    private static Skroc()
    {
        throw new NotImplementedException();
    }
}