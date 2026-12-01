using System;
public abstract class GameObject
{
    private int id;
    private string name;
    private int x;
    private int y;

    public GameObject(int id, string name, int x, int y)
    {
        this.id = id;
        this.name = name;
        this.x = x;
        this.y = y;
    }

    public int GetId()
    {
        return id;
    }

    public string GetName()
    {
        return name;
    }

    public int GetX()
    {
        return x;
    }

    public int GetY()
    {
        return y;
    }

    public void SetPosition(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}

public interface IAttacker
{
    void Attack(Unit unit);
}

public interface IMoveable
{
    void MoveTo(int x, int y);
}

public abstract class Unit : GameObject
{
    protected float hp;

    public Unit(int id, string name, int x, int y, float hp)
        : base(id, name, x, y)
    {
        if (hp < 0)
            throw new ArgumentException("HP cannot be negative");

        this.hp = hp;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    public float GetHp()
    {
        return hp;
    }

    public void ReceiveDamage(float damage)
    {
        if (damage < 0)
            throw new ArgumentException("Damage cannot be negative");

        hp = Math.Max(0, hp - damage);
    }
}

public class Archer : Unit, IAttacker, IMoveable
{
    private float attackDamage;

    public Archer(int id, string name, int x, int y,
                  float hp, float attackDamage)
        : base(id, name, x, y, hp)
    {
        this.attackDamage = attackDamage;
    }

    public void Attack(Unit unit)
    {
        if (!IsAlive())
            throw new InvalidOperationException("Archer is dead");

        if (unit == null || !unit.IsAlive())
            return;

        unit.ReceiveDamage(attackDamage);
    }

    public void MoveTo(int x, int y)
    {
        if (!IsAlive())
            throw new InvalidOperationException("Archer is dead");

        SetPosition(x, y);
    }
}

public abstract class Building : GameObject
{
    protected bool built;

    public Building(int id, string name, int x, int y, bool built)
        : base(id, name, x, y)
    {
        this.built = built;
    }

    public bool IsBuilt()
    {
        return built;
    }
}

public class Fort : Building, IAttacker
{
    private float attackDamage;

    public Fort(int id, string name, int x, int y,
                bool built, float attackDamage)
        : base(id, name, x, y, built)
    {
        this.attackDamage = attackDamage;
    }

    public void Attack(Unit unit)
    {
        if (!IsBuilt())
            throw new InvalidOperationException("Fort is not built");

        if (unit == null || !unit.IsAlive())
            return;

        unit.ReceiveDamage(attackDamage);
    }
}

public class MobileHouse : Building, IMoveable
{
    public MobileHouse(int id, string name, int x, int y,
                       bool built)
        : base(id, name, x, y, built)
    {
    }

    public void MoveTo(int x, int y)
    {
        if (!IsBuilt())
            throw new InvalidOperationException(
                "Mobile house is not built");

        SetPosition(x, y);
    }
}

public class Program
{
    public static void Main()
    {
        Archer archer = new Archer(
            1, "Archer", 10, 20, 100, 25);

        Fort fort = new Fort(
            2, "Fort", 5, 5, true, 40);

        MobileHouse house = new MobileHouse(
            3, "Mobile House", 15, 15, true);

        // лучник атакует
        fort.Attack(archer);

        Console.WriteLine("Archer HP: " + archer.GetHp());

        // лучник перемещается
        archer.MoveTo(20, 30);

        Console.WriteLine(
            "Archer position: " +
            archer.GetX() + ", " + archer.GetY());

        // дом перемещается
        house.MoveTo(25, 25);

        Console.WriteLine(
            "House position: " +
            house.GetX() + ", " + house.GetY());

        // проверяем состояние объектов
        Console.WriteLine("Archer alive: " + archer.IsAlive());
        Console.WriteLine("Fort built: " + fort.IsBuilt());
    }
}
