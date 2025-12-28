using System;
using System.Collections.Generic;

namespace DuelingClubApp
{
    
    public enum SpellEffect
    {
        Damage,
        Disarming,
        Stunning
    }


    public class Spell
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public SpellEffect Effect { get; set; }

        public Spell(string name, int damage, SpellEffect effect)
        {
            Name = name;
            Damage = damage;
            Effect = effect;
        }
    }

    
    public class DuelResult
    {
        public int DuelId { get; set; }
        public List<Wizard> Contestants { get; set; }
        public Wizard Winner { get; set; }
        public Wizard Loser { get; set; }
        public List<string> TurnLog { get; set; }

        public DuelResult(int duelId)
        {
            DuelId = duelId;
            Contestants = new List<Wizard>();
            TurnLog = new List<string>();
        }
    }


    
    public class Wizard
    {
        private static Random random = new Random();
        private List<DuelResult> duelHistory = new List<DuelResult>();

        public string Name { get; set; }
        public string House { get; set; }
        public int Health { get; set; }
        public List<Spell> KnownSpells { get; set; }

        public Wizard(string name, string house)
        {
            Name = name;
            House = house;
            Health = 100;
            KnownSpells = new List<Spell>();
        }

        public void LearnSpell(Spell spell)
        {
            KnownSpells.Add(spell);
        }

        public Spell CastRandomSpell()
        {
            if (KnownSpells.Count == 0)
                return null;

            return KnownSpells[random.Next(KnownSpells.Count)];
        }   

        public void TakeDamage(int damage)
        {
            Health -= damage;
        }

        public void AddDuelToHistory(DuelResult duelRecord)
        {
            duelHistory.Add(duelRecord);
        }

        public void GetDuelHistory()
        {
            Console.WriteLine($"\nIсторiя дуелей чарiвника {Name}:");

            if (duelHistory.Count == 0)
            {
                Console.WriteLine("Дуелей не було.");
                return;
            }

            foreach (var duel in duelHistory)
            {
                Console.WriteLine($"Дуель #{duel.DuelId}: Переможець — {duel.Winner.Name}");
            }
        }
    }

    
    public class DuelingClub
    {
        private static int duelCounter = 1;

        public DuelResult HostDuel(Wizard wizard1, Wizard wizard2)
        {
            wizard1.Health = 100;
            wizard2.Health = 100;

            DuelResult result = new DuelResult(duelCounter++);
            result.Contestants.Add(wizard1);
            result.Contestants.Add(wizard2);

            while (wizard1.Health > 0 && wizard2.Health > 0)
            {
                CastSpellTurn(wizard1, wizard2, result);
                if (wizard2.Health <= 0) break;

                CastSpellTurn(wizard2, wizard1, result);
            }

            result.Winner = wizard1.Health > 0 ? wizard1 : wizard2;
            result.Loser = wizard1.Health > 0 ? wizard2 : wizard1;

            wizard1.AddDuelToHistory(result);
            wizard2.AddDuelToHistory(result);

            return result;
        }

        private void CastSpellTurn(Wizard attacker, Wizard defender, DuelResult result)
        {
            Spell spell = attacker.CastRandomSpell();
            if (spell == null) return;

            defender.TakeDamage(spell.Damage);

            result.TurnLog.Add(
                $"{attacker.Name} кастує {spell.Name} i завдає {spell.Damage} шкоди. " +
                $"Здоров'я {defender.Name}: {defender.Health}"
            );
        }
    }

    
    class Program
    {      /////////////////////////////////////////////////////////////////////////////////////////////
        static void Main()
        {
            Spell stupefy = new Spell("Ступефай", 20, SpellEffect.Stunning);
            Spell expelliarmus = new Spell("Експелiармус", 15, SpellEffect.Disarming);
            Spell petrificus = new Spell("Петрифікус Тоталус", 25, SpellEffect.Damage);
            Spell avadakedavra = new Spell("Авада Кедавра", 50, SpellEffect.Damage);

            Wizard harry = new Wizard("Гаррi", "Грифiндор");
            Wizard draco = new Wizard("Драко", "Слизарин");
            Wizard hermione = new Wizard("Гермiона", "Грифiндор");
            
            Wizard Merlin = new Wizard("Мерлiн", "Хогвартс");

            harry.LearnSpell(stupefy);
            harry.LearnSpell(expelliarmus);

            draco.LearnSpell(expelliarmus);
            draco.LearnSpell(petrificus);
            draco.LearnSpell(avadakedavra);

            hermione.LearnSpell(stupefy);
            hermione.LearnSpell(petrificus);

            Merlin.LearnSpell(petrificus);
            Merlin.LearnSpell(expelliarmus);
            Merlin.LearnSpell(avadakedavra);


            DuelingClub club = new DuelingClub();

            club.HostDuel(harry, draco);
            club.HostDuel(harry, hermione);
            club.HostDuel(draco, hermione);

            club.HostDuel(Merlin, harry);
            club.HostDuel(Merlin, draco);
            club.HostDuel(Merlin, draco);

            harry.GetDuelHistory();
            draco.GetDuelHistory();
            hermione.GetDuelHistory();
            Merlin.GetDuelHistory();

            Console.ReadLine();
        }
        /////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}
