using task04;
using Xunit;

namespace task04tests;

public class ShipTests
{
    // Тест 1: характеристики крейсера
    [Fact]
    public void Cruiser_ShouldHaveCorrectStats()
    {
        ISpaceship cruiser = new Cruiser();
        Assert.Equal(50, cruiser.Speed);
        Assert.Equal(100, cruiser.FirePower);
    }

    // Тест 2: характеристики истребителя
    [Fact]
    public void Fighter_ShouldHaveCorrectStats()
    {
        ISpaceship fighter = new Fighter();
        Assert.Equal(100, fighter.Speed);
        Assert.Equal(30, fighter.FirePower);
    }

    // Тест 3: истребитель быстрее крейсера
    [Fact]
    public void Fighter_ShouldBeFasterThanCruiser()
    {
        var fighter = new Fighter();
        var cruiser = new Cruiser();
        Assert.True(fighter.Speed > cruiser.Speed);
    }

    // Тест 4: крейсер мощнее истребителя
    [Fact]
    public void Cruiser_ShouldHaveMoreFirePowerThanFighter()
    {
        var cruiser = new Cruiser();
        var fighter = new Fighter();
        Assert.True(cruiser.FirePower > fighter.FirePower);
    }

    // Тест 5: движение вперёд
    [Fact]
    public void MoveForward_ShouldIncreasePosition()
    {
        var cruiser = new Cruiser();
        int old = cruiser.GetPos();
        cruiser.MoveForward();
        Assert.Equal(old + cruiser.Speed, cruiser.GetPos());
    }

    // Тест 6: поворот
    [Fact]
    public void Rotate_ShouldChangeAngle()
    {
        var fighter = new Fighter();
        fighter.Rotate(45);
        Assert.Equal(45, fighter.GetAngle());
    }

    // Тест 7: поворот на 360 градусов
    [Fact]
    public void Rotate_FullCircle_ReturnsToZero()
    {
        var cruiser = new Cruiser();
        cruiser.Rotate(360);
        Assert.Equal(0, cruiser.GetAngle());
    }

    // Тест 8: отрицательный угол
    [Fact]
    public void Rotate_NegativeAngle_WorksCorrectly()
    {
        var fighter = new Fighter();
        fighter.Rotate(-45);
        Assert.Equal(315, fighter.GetAngle());
    }

    // Тест 9: крейсер реализует интерфейс
    [Fact]
    public void Cruiser_ImplementsISpaceship()
    {
        var cruiser = new Cruiser();
        Assert.IsAssignableFrom<ISpaceship>(cruiser);
    }

    // Тест 10: истребитель реализует интерфейс
    [Fact]
    public void Fighter_ImplementsISpaceship()
    {
        var fighter = new Fighter();
        Assert.IsAssignableFrom<ISpaceship>(fighter);
    }

    // Тест 11: полиморфизм
    [Fact]
    public void Polymorphism_ShouldWorkThroughInterface()
    {
        ISpaceship ship1 = new Cruiser();
        ISpaceship ship2 = new Fighter();
        
        Assert.NotEqual(ship1.Speed, ship2.Speed);
        Assert.NotEqual(ship1.FirePower, ship2.FirePower);
    }

    // Тест 12: выстрел не падает
    [Fact]
    public void Fire_ShouldNotThrowException()
    {
        ISpaceship cruiser = new Cruiser();
        ISpaceship fighter = new Fighter();
        
        var ex = Record.Exception(() => cruiser.Fire());
        Assert.Null(ex);
        
        ex = Record.Exception(() => fighter.Fire());
        Assert.Null(ex);
    }
}