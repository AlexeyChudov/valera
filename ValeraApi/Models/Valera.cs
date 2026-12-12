using System.Reflection.Metadata;

namespace ValeraApi.Models;

public class Valera
{
    public const string DefaultName = "Валера";

    public int Id { get; set; }

    public int? OwnerUserId { get; set; }

    public User? OwnerUser { get; set; }

    public string Name { get; private set; } = DefaultName;

    public int Health { get; private set; }

    public int Alcohol { get; private set; }

    public int Happiness { get; private set; }

    public int Fatigue { get; private set; }

    public decimal Money { get; private set; }

    public Valera()
    {
        Health = 100;
        Alcohol = 0;
        Happiness = 0;
        Fatigue = 0;
        Money = 0;
    }

    public Valera(
        int health,
        int alcohol,
        int happiness,
        int fatigue,
        decimal money,
        string? name = null)
    {
        Name = string.IsNullOrWhiteSpace(name)
            ? DefaultName
            : name.Trim();

        Health = health;
        Alcohol = alcohol;
        Happiness = happiness;
        Fatigue = fatigue;
        Money = money;

        Normalize();
    }

    public void GoToWork()
    {
        if (Alcohol >= 50)
        {
            throw new InvalidOperationException(
                "Нельзя идти на работу: слишком высокий уровень алкоголя.");
        }

        if (Fatigue >= 10)
        {
            throw new InvalidOperationException(
                "Нельзя идти на работу: слишком высокая усталость.");
        }

        Happiness -= 5;
        Alcohol -= 30;
        Money += 100;
        Fatigue += 70;

        Normalize();
    }

    public void ContemplateNature()
    {
        Happiness += 1;
        Alcohol -= 10;
        Fatigue += 10;

        Normalize();
    }

    public void DrinkWineAndWatchSeries()
    {
        Happiness -= 1;
        Alcohol += 30;
        Fatigue += 10;
        Health -= 5;
        Money -= 20;

        Normalize();
    }

    public void GoToBar()
    {
        Happiness += 1;
        Alcohol += 60;
        Fatigue += 40;
        Health -= 10;
        Money -= 100;

        Normalize();
    }

    public void DrinkWithMarginalPersonalities()
    {
        Happiness += 5;
        Health -= 80;
        Alcohol += 90;
        Fatigue += 80;
        Money -= 150;

        Normalize();
    }

    public void SingInMetro()
    {
        Happiness += 1;

        if (Alcohol > 40 && Alcohol < 70)
        {
            Money += 60;
        }
        else
        {
            Money += 10;
        }

        Alcohol += 10;
        Fatigue += 20;

        Normalize();
    }

    public void Sleep()
    {
        if (Alcohol < 30)
        {
            Health += 90;
        }

        if (Alcohol > 70)
        {
            Happiness -= 3;
        }

        Alcohol -= 50;
        Fatigue -= 70;

        Normalize();
    }

    public void UpdateProfile(string? name, int health, int alcohol, int happiness, int fatigue, decimal money)
    {
        Name = string.IsNullOrWhiteSpace(name) ? DefaultName : name.Trim();
        Health = health;
        Alcohol = alcohol;
        Happiness = happiness;
        Fatigue = fatigue;
        Money = money;
        Normalize();
    }

    private void Normalize()
    {
        Health = Math.Clamp(Health, 0, 100);
        Alcohol = Math.Clamp(Alcohol, 0, 100);
        Happiness = Math.Clamp(Happiness, -10, 10);
        Fatigue = Math.Clamp(Fatigue, 0, 100);
    }
}
