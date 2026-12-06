using System;

namespace lab3
{
    //синглтон. управление игрой
    class GameManager
    {
        private static readonly Lazy<GameManager> _instance =
            new Lazy<GameManager>(() => new GameManager());

        public static GameManager Instance => _instance.Value;

        private GameManager() { }

        public void StartGame()
        {
            Console.WriteLine("       ТАНЕЦ ДРАКОНОВ");
            Console.WriteLine("Борьба за Железный трон начинается!");
            Console.WriteLine();
        }

        public void EndGame(bool victory)
        {
            Console.WriteLine();
            if (victory)
            {
                Console.WriteLine("ПОБЕДА!");
                Console.WriteLine("Вы победили в воздушном сражении!");
                Console.WriteLine("Ваша сторона приближается к Железному трону!");
            }
            else
            {
                Console.WriteLine("ПОРАЖЕНИЕ!");
                Console.WriteLine("Ваш дракон пал в битве...");
            }
            Console.WriteLine("Игра окончена!");
        }
    }

    // FACTORY METHOD 
    abstract class Character
    {
        public string Name { get; }
        public string Side { get; }

        protected Character(string name, string side)
        {
            Name = name;
            Side = side;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Персонаж: " + Name);
            Console.WriteLine("Сторона: " + Side);
        }
    }

    class Rhaenyra : Character
    {
        public Rhaenyra() : base("Рейнира Таргариен", "Чёрные") { }
    }

    class Aegon : Character
    {
        public Aegon() : base("Эйгон II Таргариен", "Зелёные") { }
    }

    abstract class CharacterFactory
    {
        public abstract Character CreateCharacter();
    }

    class RhaenyraFactory : CharacterFactory
    {
        public override Character CreateCharacter() => new Rhaenyra();
    }

    class AegonFactory : CharacterFactory
    {
        public override Character CreateCharacter() => new Aegon();
    }

    //  ABSTRACT FACTORY 
    interface IDragon
    {
        string Name { get; }
        int Damage { get; }
        int Health { get; }
    }

    interface IDragonEquipment
    {
        string Description { get; }
    }

    class Syrax : IDragon
    {
        public string Name => "Сиракс";
        public int Damage => 20;
        public int Health => 120;
    }

    class RhaenyraEquipment : IDragonEquipment
    {
        public string Description => "Снаряжение дракона Рейниры";
    }

    class Sunfyre : IDragon
    {
        public string Name => "Солнечный Огонь";
        public int Damage => 25;
        public int Health => 100;
    }

    class AegonEquipment : IDragonEquipment
    {
        public string Description => "Снаряжение дракона Эйгона";
    }

    interface IDragonFactory
    {
        IDragon CreateDragon();
        IDragonEquipment CreateEquipment();
    }

    class RhaenyraDragonFactory : IDragonFactory
    {
        public IDragon CreateDragon() => new Syrax();
        public IDragonEquipment CreateEquipment() => new RhaenyraEquipment();
    }

    class AegonDragonFactory : IDragonFactory
    {
        public IDragon CreateDragon() => new Sunfyre();
        public IDragonEquipment CreateEquipment() => new AegonEquipment();
    }

    //  BUILDER 
    class Player
    {
        public string Name { get; internal set; }
        public string Side { get; internal set; }
        public IDragon Dragon { get; internal set; }
    }

    class PlayerBuilder
    {
        private Player _player;

        public PlayerBuilder()
        {
            Reset();
        }

        // сбрасывает состояние, можно переиспользовать builder
        public void Reset()
        {
            _player = new Player();
        }

        public PlayerBuilder SetName(string name)
        {
            _player.Name = name;
            return this;
        }

        public PlayerBuilder SetSide(string side)
        {
            _player.Side = side;
            return this;
        }

        public PlayerBuilder SetDragon(IDragon dragon)
        {
            _player.Dragon = dragon;
            return this;
        }

        public Player Build()
        {
            if (_player.Dragon == null)
                throw new InvalidOperationException("Нельзя создать игрока без дракона.");

            // возвращаем копию и сбрасываем builder — защита от повторного использования
            var result = _player;
            Reset();
            return result;
        }
    }

    //  GAME LOGIC 
    class Game
    {
        private readonly CharacterFactory _characterFactory;
        private readonly IDragonFactory _dragonFactory;

        public Game(CharacterFactory characterFactory, IDragonFactory dragonFactory)
        {
            _characterFactory = characterFactory;
            _dragonFactory = dragonFactory;
        }

        public void Run()
        {
            Character character = _characterFactory.CreateCharacter();
            IDragon dragon = _dragonFactory.CreateDragon();
            IDragonEquipment equipment = _dragonFactory.CreateEquipment();

            Player player = new PlayerBuilder()
                .SetName(character.Name)
                .SetSide(character.Side)
                .SetDragon(dragon)
                .Build();

            Console.WriteLine("Ваш персонаж:");
            character.ShowInfo();
            Console.WriteLine("Ваш дракон: " + player.Dragon.Name);
            Console.WriteLine("Здоровье дракона: " + player.Dragon.Health);
            Console.WriteLine("Урон дракона: " + player.Dragon.Damage);
            Console.WriteLine(equipment.Description);

            Console.WriteLine();
            Console.WriteLine("          НАЧАЛО БОЯ!");

            // противник  
            IDragon enemyDragon = character.Side == "Чёрные"
                ? (IDragon)new Sunfyre()
                : new Syrax();

            bool victory = Fight(player.Dragon, enemyDragon);
            GameManager.Instance.EndGame(victory);
        }

        private static bool Fight(IDragon playerDragon, IDragon enemyDragon)
        {
            int playerHealth = playerDragon.Health;
            int enemyHealth = enemyDragon.Health;

            Console.WriteLine("Ваш противник: " + enemyDragon.Name);

            while (playerHealth > 0 && enemyHealth > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Ваше здоровье: " + playerHealth);
                Console.WriteLine("Здоровье противника: " + enemyHealth);
                Console.WriteLine();
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Атаковать огнём");
                Console.WriteLine("2 - Защищаться");

                string action = Console.ReadLine();
                bool defending = action == "2";

                if (action == "1")
                {
                    enemyHealth -= playerDragon.Damage;
                    Console.WriteLine("Вы атаковали дракона противника!");
                }
                else if (defending)
                {
                    Console.WriteLine("Вы приготовились к защите!");
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Вы пропускаете ход.");
                }

                if (enemyHealth <= 0)
                    break;

                int enemyDamage = enemyDragon.Damage;
                if (defending)
                    enemyDamage /= 2;

                playerHealth -= enemyDamage;
                Console.WriteLine($"{enemyDragon.Name} атакует вас и наносит {enemyDamage} урона!");
            }

            return playerHealth > 0;
        }
    }

    //  ENTRY POINT 
    class Program
    {
        static void Main(string[] args)
        {
            GameManager.Instance.StartGame();

            CharacterFactory characterFactory;
            IDragonFactory dragonFactory;

            if (!TryChooseSide(out characterFactory, out dragonFactory))
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            new Game(characterFactory, dragonFactory).Run();
        }

        private static bool TryChooseSide(
            out CharacterFactory characterFactory,
            out IDragonFactory dragonFactory)
        {
            Console.WriteLine("Выберите сторону:");
            Console.WriteLine("1 - Рейнира Таргариен");
            Console.WriteLine("2 - Эйгон II Таргариен");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    characterFactory = new RhaenyraFactory();
                    dragonFactory = new RhaenyraDragonFactory();
                    return true;
                case "2":
                    characterFactory = new AegonFactory();
                    dragonFactory = new AegonDragonFactory();
                    return true;
                default:
                    characterFactory = null;
                    dragonFactory = null;
                    return false;
            }
        }
    }
}

