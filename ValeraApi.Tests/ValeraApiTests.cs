using ValeraApi.Models;

namespace ValeraApi.Tests;

public class ValeraTests
{
    [Fact]
    public void GoToWork_ShouldChangeState()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 0,
            happiness: 0,
            fatigue: 0,
            money: 0);

        valera.GoToWork();

        Assert.Equal(-5, valera.Happiness);
        Assert.Equal(0, valera.Alcohol);
        Assert.Equal(70, valera.Fatigue);
        Assert.Equal(100, valera.Money);
    }

    [Fact]
    public void GoToWork_ShouldFail_WhenAlcoholTooHigh()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 50,
            happiness: 0,
            fatigue: 0,
            money: 0);

        Assert.Throws<InvalidOperationException>(
            () => valera.GoToWork());
    }

    [Fact]
    public void GoToWork_ShouldFail_WhenTooTired()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 0,
            happiness: 0,
            fatigue: 10,
            money: 0);

        Assert.Throws<InvalidOperationException>(
            () => valera.GoToWork());
    }

    [Fact]
    public void ContemplateNature_ShouldChangeState()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 30,
            happiness: 0,
            fatigue: 0,
            money: 0);

        valera.ContemplateNature();

        Assert.Equal(1, valera.Happiness);
        Assert.Equal(20, valera.Alcohol);
        Assert.Equal(10, valera.Fatigue);
    }

    [Fact]
    public void DrinkWine_ShouldChangeState()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 0,
            happiness: 0,
            fatigue: 0,
            money: 100);

        valera.DrinkWineAndWatchSeries();

        Assert.Equal(95, valera.Health);
        Assert.Equal(30, valera.Alcohol);
        Assert.Equal(-1, valera.Happiness);
        Assert.Equal(10, valera.Fatigue);
        Assert.Equal(80, valera.Money);
    }

    [Fact]
    public void SingInMetro_ShouldGiveExtraMoney_WhenAlcoholBetween40And70()
    {
        var valera = new Valera(
            health: 100,
            alcohol: 50,
            happiness: 0,
            fatigue: 0,
            money: 0);

        valera.SingInMetro();

        Assert.Equal(60, valera.Money);
        Assert.Equal(60, valera.Alcohol);
    }

    [Fact]
    public void Sleep_ShouldRestoreHealth_WhenAlcoholBelow30()
    {
        var valera = new Valera(
            health: 50,
            alcohol: 20,
            happiness: 0,
            fatigue: 70,
            money: 0);

        valera.Sleep();

        Assert.Equal(100, valera.Health);
        Assert.Equal(0, valera.Alcohol);
        Assert.Equal(0, valera.Fatigue);
    }
}