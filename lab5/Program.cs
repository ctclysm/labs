namespace lab5
{
    enum Element { Fire, Ice, Lightning }

    // интерфейс атаки для всей игры
    interface IAttack
    {
        void Execute(string attackerName);
    }

    // BRIDGE
    abstract class Dragon
    {
        protected IAttack attack;
        public string Name { get; }
        public int Health { get; set; }

        protected Dragon(string name, int health, IAttack attack)
        {
            Name = name;
            Health = health;
            this.attack = attack;
        }

        // стихию можно менять на лету 
        public void SetAttack(IAttack newAttack) => attack = newAttack;

        public virtual void Fight()
        {
            if (Health <= 0)
            {
                Console.WriteLine($"{Name} не может сражаться: дракон мёртв.");
                return;
            }
            attack.Execute(Name);
        }
    }

    class Syrax : Dragon
    {
        public Syrax(IAttack attack) : base("Сиракс", 100, attack) { }
    }

    class Sunfyre : Dragon
    {
        public Sunfyre(IAttack attack) : base("Солнечный Огонь", 120, attack) { }
    }

    class FireAttack : IAttack
    {
        public void Execute(string attackerName) =>
            Console.WriteLine($"{attackerName} выдыхает пламя!");
    }

    class IceAttack : IAttack
    {
        public void Execute(string attackerName) =>
            Console.WriteLine($"{attackerName} обрушивает ледяное дыхание!");
    }

    class LightningAttack : IAttack
    {
        public void Execute(string attackerName) =>
            Console.WriteLine($"{attackerName} бьёт молнией!");
    }

    // PROXY 
    class DragonAttackProxy : IAttack
    {
        private readonly IAttack inner;
        private readonly int cooldownSeconds;
        private DateTime lastAttack = DateTime.MinValue;
        private int blockedCount;

        public DragonAttackProxy(IAttack inner, int cooldownSeconds)
        {
            this.inner = inner;
            this.cooldownSeconds = cooldownSeconds;
        }

        public void Execute(string attackerName)
        {
            var now = DateTime.UtcNow;
            if ((now - lastAttack).TotalSeconds < cooldownSeconds)
            {
                blockedCount++;
                Console.WriteLine(
                    $"[PROXY] {attackerName}: атака на кулдауне " +
                    $"({(int)(cooldownSeconds - (now - lastAttack).TotalSeconds)} с). " +
                    $"Заблокировано попыток: {blockedCount}");
                return;
            }

            Console.WriteLine($"[PROXY] {attackerName}: атака разрешена, логирую.");
            inner.Execute(attackerName);
            lastAttack = now;
        }
    }

    //  ADAPTER 
    class OldDragonSystem
    {
        public int MakeDragonAttack(int dragonId, int power, out string log)
        {
            if (power <= 0)
            {
                log = "старая система: недостаточно силы";
                return -1;
            }
            log = $"старая система: дракон #{dragonId} атакует с силой {power}";
            return 0;
        }
    }

    class OldSystemAdapter : IAttack
    {
        private readonly OldDragonSystem oldSystem;
        private readonly int dragonId;
        private readonly int power;

        public OldSystemAdapter(OldDragonSystem oldSystem, int dragonId, int power)
        {
            this.oldSystem = oldSystem;
            this.dragonId = dragonId;
            this.power = power;
        }

        public void Execute(string attackerName)
        {
            int code = oldSystem.MakeDragonAttack(dragonId, power, out string log);
            if (code != 0)
                Console.WriteLine($"{attackerName}: ошибка адаптера — {log}");
            else
                Console.WriteLine($"{attackerName}: {log}");
        }
    }

    //  ГЛАВНАЯ ПРОГРАММА 
    class Program
    {
        static void Main()
        {
            Console.WriteLine("       ТАНЕЦ ДРАКОНОВ");
            Console.WriteLine("\nВыберите сторону:");
            Console.WriteLine("1 - Рейнира Таргариен (Сиракс)");
            Console.WriteLine("2 - Эйгон II Таргариен (Солнечный Огонь)");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            Dragon playerDragon = choice == "2"
                ? new Sunfyre(new FireAttack())
                : new Syrax(new FireAttack());

            Console.WriteLine($"\nВаш дракон: {playerDragon.Name}");

            // BRIDGE: одна и та же абстракция, разные реализации стихии 
            playerDragon.Fight();                    // огонь
            playerDragon.SetAttack(new IceAttack());
            playerDragon.Fight();                    // лёд — та же абстракция
            playerDragon.SetAttack(new LightningAttack());
            playerDragon.Fight();                    // молния

            // PROXY: колдаун блокирует повторную атаку 
            var proxy = new DragonAttackProxy(new FireAttack(), cooldownSeconds: 3);

            proxy.Execute(playerDragon.Name);
            proxy.Execute(playerDragon.Name);
            proxy.Execute(playerDragon.Name);

            // ADAPTER: несовместимый старый API через наш интерфейс
            var oldSystem = new OldDragonSystem();
            IAttack adapted = new OldSystemAdapter(oldSystem, dragonId: 7, power: 50);

            adapted.Execute(playerDragon.Name);

            new OldSystemAdapter(oldSystem, dragonId: 7, power: 0)
                .Execute(playerDragon.Name);


            Console.WriteLine("ИГРА ЗАВЕРШЕНА!");

            Console.ReadKey();
        }
    }
}
