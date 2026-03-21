using System;
using Xunit;
using Project1;

public class UlamekTests
{
    [Theory]
    [InlineData(2, 4, 1, 2)]
    [InlineData(-4, 8, -1, 2)]
    [InlineData(3, -9, -1, 3)]
    public void Konstruktor_SkracaUlamekPoprawnie(int licznik, int mianownik, int oczekiwanyLicznik, int oczekiwanyMianownik)
    {
        var u = new Ulamek(licznik, mianownik);
        Assert.Equal(oczekiwanyLicznik, u.Licznik);
        Assert.Equal(oczekiwanyMianownik, u.Mianownik);
    }

    [Fact]
    public void Konstruktor_MianownikZero_RzucaWyjatek()
    {
        Assert.Throws<DivideByZeroException>(() => new Ulamek(1, 0));
    }

    [Fact]
    public void OperatoryArytmetyczne_Dodawanie_DzialaPoprawnie()
    {
        var u1 = new Ulamek(1, 2);
        var u2 = new Ulamek(1, 3);
        var wynik = u1 + u2;
        
        Assert.Equal(new Ulamek(5, 6), wynik);
    }

    [Theory]
    [InlineData(1, 2, 2, 4, true)]
    [InlineData(1, 3, 1, 4, false)]
    public void Rownosc_IEquatable_DzialaPoprawnie(int l1, int m1, int l2, int m2, bool oczekiwanyWynik)
    {
        var u1 = new Ulamek(l1, m1);
        var u2 = new Ulamek(l2, m2);
        
        Assert.Equal(oczekiwanyWynik, u1 == u2);
    }

    [Fact]
    public void Konwersje_DzialajaPoprawnie()
    {
        Ulamek u = (Ulamek)5; // Explicit
        double d = new Ulamek(1, 2); // Implicit
        
        Assert.Equal(new Ulamek(5, 1), u);
        Assert.Equal(0.5, d);
    }
}