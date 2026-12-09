namespace lab4
{
    class Dragon
    {
        public string Name { get; }
        public int Health { get; }
        public int Damage { get; }

        public Dragon(string name, int health, int damage)
        {
            Name = name;
            Health = health;
            Damage = damage;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Дракон: {Name}");
            Console.WriteLine($"Здоровье: {Health}");
            Console.WriteLine($"Урон: {Damage}");
        }
    }

    // интерфейс итератора
    interface IDragonIterator
    {
        bool HasNext();
        Dragon Next();
    }

    // конкретный итератор
    class DragonIterator : IDragonIterator
    {
        private readonly List<Dragon> _dragons;
        private int _position = 0;

        public DragonIterator(List<Dragon> dragons)
        {
            _dragons = dragons;
        }

        public bool HasNext()
        {
            return _position < _dragons.Count;
        }

        public Dragon Next()
        {
            if (HasNext())
            {
                return _dragons[_position++];
            }

            throw new InvalidOperationException("Больше нет драконов!");
        }
    }

    // коллекция драконов
    class DragonCollection
    {
        private readonly List<Dragon> _dragons = new List<Dragon>();

        public void AddDragon(Dragon dragon)
        {
            _dragons.Add(dragon);
        }

        public IDragonIterator CreateIterator()
        {
            return new DragonIterator(_dragons);
        }

        public Dragon GetDragon(int index)
        {
            if (index < 0 || index >= _dragons.Count)
                return null;

            return _dragons[index];
        }

        public int Count => _dragons.Count;
    }

  
    // интерфейс стратегии
    interface IBattleStrategy
    {
        string Name { get; }

        int CalculateDamage(Dragon player, Dragon enemy);

        int CalculateIncomingDamage(Dragon enemy);
    }

    // стратегия атаки огнем
    class FireAttackStrategy : IBattleStrategy
    {
        public string Name => "Атака огнём";

        public int CalculateDamage(Dragon player, Dragon enemy)
        {
            Console.WriteLine("Вы направляете поток огня на противника!");
            return player.Damage;
        }

        public int CalculateIncomingDamage(Dragon enemy)
        {
            return enemy.Damage;
        }
    }

    // стратегия защиты
    class DefenseStrategy : IBattleStrategy
    {
        public string Name => "Защита";

        public int CalculateDamage(Dragon player, Dragon enemy)
        {
            Console.WriteLine("Вы принимаете защитную позицию!");
            return 0;
        }

        public int CalculateIncomingDamage(Dragon enemy)
        {
            Console.WriteLine("Защита уменьшает получаемый урон!");
            return enemy.Damage / 2;
        }
    }

    // стратегия стремительной атаки
    class FastAttackStrategy : IBattleStrategy
    {
        public string Name => "Стремительная атака";

        public int CalculateDamage(Dragon player, Dragon enemy)
        {
            Console.WriteLine("Вы совершаете стремительный манёвр и атакуете!");
            return player.Damage + 15;
        }

        public int CalculateIncomingDamage(Dragon enemy)
        {
            Console.WriteLine("Из-за рискованного манёвра вы получаете больше урона!");
            return enemy.Damage + 10;
        }
    }

    // контекст стратегии
    class BattleContext
    {
        private IBattleStrategy _strategy;

        public void SetStrategy(IBattleStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecuteTurn(Dragon player, Dragon enemy,
            ref int playerHealth, ref int enemyHealth,
            DamageHandler damageHandler)
        {
            if (_strategy == null)
                throw new InvalidOperationException("Стратегия не выбрана!");

            Console.WriteLine();
            Console.WriteLine("Выбранная стратегия: " + _strategy.Name);

            int damage = _strategy.CalculateDamage(player, enemy);

            enemyHealth -= damage;

            if (damage > 0)
                Console.WriteLine($"Вы нанесли {damage} урона!");

            if (enemyHealth <= 0)
            {
                Console.WriteLine("Противник повержен!");
                return;
            }

            int incomingDamage = _strategy.CalculateIncomingDamage(enemy);

            // передаем полученный урон в цепочку обязанностей
            int finalDamage = damageHandler.ProcessDamage(incomingDamage);

            playerHealth -= finalDamage;

            Console.WriteLine($"Противник нанёс {incomingDamage} урона.");
            Console.WriteLine($"После защиты вы получили {finalDamage} урона.");
        }
    }

    
    // чейн оф респосебилити. запрос на получение урона
    class DamageRequest
    {
        public int Damage { get; set; }

        public DamageRequest(int damage)
        {
            Damage = damage;
        }
    }

    // интерфейс обработчика
    interface IDamageHandler
    {
        void SetNextHandler(IDamageHandler handler);

        void HandleRequest(DamageRequest request);
    }

    // базовый обработчик
    abstract class DamageHandler : IDamageHandler
    {
        private IDamageHandler _nextHandler;

        public void SetNextHandler(IDamageHandler handler)
        {
            _nextHandler = handler;
        }

        public void HandleRequest(DamageRequest request)
        {
            Process(request);

            if (_nextHandler != null)
            {
                _nextHandler.HandleRequest(request);
            }
        }

        protected abstract void Process(DamageRequest request);

        public int ProcessDamage(int damage)
        {
            DamageRequest request = new DamageRequest(damage);

            HandleRequest(request);

            return request.Damage;
        }
    }

    // обработчик брони
    class ArmorHandler : DamageHandler
    {
        protected override void Process(DamageRequest request)
        {
            int reduction = Math.Min(10, request.Damage);

            request.Damage -= reduction;

            Console.WriteLine($"Броня поглотила {reduction} урона.");
        }
    }

    // обработчик магической защиты
    class MagicShieldHandler : DamageHandler
    {
        protected override void Process(DamageRequest request)
        {
            int reduction = Math.Min(5, request.Damage);

            request.Damage -= reduction;

            Console.WriteLine($"Магический щит поглотил {reduction} урона.");
        }
    }

   // логика игровая
    class Game
    {
        private DragonCollection _dragons;
        private Dragon _playerDragon;
        private Dragon _enemyDragon;

        private int _playerHealth;
        private int _enemyHealth;

        private BattleContext _battleContext;
        private DamageHandler _damageHandler;

        public Game()
        {
            InitializeDragons();

            _battleContext = new BattleContext();

            // создаем цепочку обработчиков урона
            ArmorHandler armor = new ArmorHandler();
            MagicShieldHandler shield = new MagicShieldHandler();

            armor.SetNextHandler(shield);

            _damageHandler = armor;
        }

        private void InitializeDragons()
        {
            _dragons = new DragonCollection();

            _dragons.AddDragon(new Dragon("Сиракс", 120, 20));
            _dragons.AddDragon(new Dragon("Мелейс", 110, 25));
            _dragons.AddDragon(new Dragon("Караксес", 130, 30));
            _dragons.AddDragon(new Dragon("Солнечный Огонь", 100, 25));
            _dragons.AddDragon(new Dragon("Вхагар", 180, 35));
        }

        public void Start()
        {
            Console.WriteLine("         ТАНЕЦ ДРАКОНОВ");
            Console.WriteLine("Борьба за Железный трон начинается!");
            Console.WriteLine();

            Console.WriteLine("Выберите сторону:");
            Console.WriteLine("1 - Рейнира Таргариен");
            Console.WriteLine("2 - Эйгон II Таргариен");

            string side = Console.ReadLine();

            if (side == "1")
            {
                Console.WriteLine("\nВы сражаетесь на стороне Чёрных!");
                SelectDragon(true);
            }
            else if (side == "2")
            {
                Console.WriteLine("\nВы сражаетесь на стороне Зелёных!");
                SelectDragon(false);
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            if (_playerDragon == null)
                return;

            StartBattle();
        }

        // выбор дракона с использованием итератора
        private void SelectDragon(bool isRhaenyra)
        {
            Console.WriteLine("\nДоступные драконы:");

            IDragonIterator iterator = _dragons.CreateIterator();

            int number = 1;

            while (iterator.HasNext())
            {
                Dragon dragon = iterator.Next();

                // у каждой стороны свой список доступных драконов
                if (isRhaenyra && number <= 3)
                {
                    Console.WriteLine(
                        $"{number}. {dragon.Name} | Здоровье: {dragon.Health} | Урон: {dragon.Damage}");
                }
                else if (!isRhaenyra && number >= 4)
                {
                    Console.WriteLine(
                        $"{number - 3}. {dragon.Name} | Здоровье: {dragon.Health} | Урон: {dragon.Damage}");
                }

                number++;
            }

            Console.Write("\nВыберите дракона: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Неверный ввод!");
                return;
            }

            int index;

            if (isRhaenyra)
                index = choice - 1;
            else
                index = choice + 2;

            if (index < 0 || index >= _dragons.Count ||
                (isRhaenyra && index >= 3) ||
                (!isRhaenyra && index < 3))
            {
                Console.WriteLine("Такого дракона нет!");
                return;
            }

            _playerDragon = _dragons.GetDragon(index);

            // выбираем противника
            _enemyDragon = isRhaenyra
                ? _dragons.GetDragon(3)
                : _dragons.GetDragon(0);

            _playerHealth = _playerDragon.Health;
            _enemyHealth = _enemyDragon.Health;

            Console.WriteLine($"\nВы выбрали дракона: {_playerDragon.Name}");
        }

        // начало боя
        private void StartBattle()
        {
            Console.WriteLine("           НАЧАЛО БОЯ!");

            Console.WriteLine($"Ваш дракон: {_playerDragon.Name}");
            Console.WriteLine($"Противник: {_enemyDragon.Name}");

            while (_playerHealth > 0 && _enemyHealth > 0)
            {
                Console.WriteLine($"Ваше здоровье: {_playerHealth}");
                Console.WriteLine($"Здоровье противника: {_enemyHealth}");

                Console.WriteLine("\nВыберите стратегию:");
                Console.WriteLine("1 - Атака огнём");
                Console.WriteLine("2 - Защита");
                Console.WriteLine("3 - Стремительная атака");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _battleContext.SetStrategy(new FireAttackStrategy());
                        break;

                    case "2":
                        _battleContext.SetStrategy(new DefenseStrategy());
                        break;

                    case "3":
                        _battleContext.SetStrategy(new FastAttackStrategy());
                        break;

                    default:
                        Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        continue;
                }

                _battleContext.ExecuteTurn(
                    _playerDragon,
                    _enemyDragon,
                    ref _playerHealth,
                    ref _enemyHealth,
                    _damageHandler
                );
            }


            if (_playerHealth > 0)
            {
                Console.WriteLine("ПОБЕДА!");
                Console.WriteLine("Вы выиграли воздушное сражение!");
            }
            else
            {
                Console.WriteLine("ПОРАЖЕНИЕ!");
                Console.WriteLine("Ваш дракон пал в битве...");
            }

            Console.WriteLine("Игра окончена!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();

            game.Start();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

}
