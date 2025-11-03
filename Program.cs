using System;
using System.Collections.Generic;
using System.Timers;
using System.Text;

namespace WekkerDelegates
{
    delegate void WakeAction();

    class AlarmClock
    {
        public event WakeAction? OnWake;
        public DateTime AlarmTime { get; private set; } = DateTime.Now.AddMinutes(1);
        public TimeSpan SnoozeDuration { get; private set; } = TimeSpan.FromMinutes(5);

        private readonly Timer _pollTimer = new Timer(1000);
        private readonly Timer _ringTimer = new Timer(500);
        private bool _ringing = false;
        private bool _blinkFlip = false;

        private readonly Dictionary<ConsoleKey, Action> _ringKeymap;

        public AlarmClock()
        {
            _pollTimer.Elapsed += (_, __) => CheckAlarm();
            _pollTimer.AutoReset = true;
            _ringTimer.Elapsed += (_, __) => OnWake?.Invoke();
            _ringTimer.AutoReset = true;
            _ringKeymap = new Dictionary<ConsoleKey, Action>
            {
                { ConsoleKey.S, Snooze },
                { ConsoleKey.X, Stop }
            };
        }

        public void StartMonitoring()
        {
            Console.WriteLine($"Wekker actief. Alarm staat op {AlarmTime:HH:mm:ss} (Snooze: {SnoozeDuration.TotalMinutes} min)");
            _pollTimer.Start();
        }

        public void StopMonitoring()
        {
            _pollTimer.Stop();
            _ringTimer.Stop();
            _ringing = false;
        }

        public void SetAlarm(DateTime at) => AlarmTime = at;
        public void SetSnooze(TimeSpan duration) => SnoozeDuration = duration;
        public void EnableSound() => OnWake += Beep;
        public void DisableSound() => OnWake -= Beep;
        public void EnableMessage() => OnWake += Message;
        public void DisableMessage() => OnWake -= Message;
        public void EnableBlink() => OnWake += Blink;
        public void DisableBlink() => OnWake -= Blink;

        private void Beep()
        {
            try { Console.Beep(); } catch { Console.Write("BEEP "); }
        }

        private void Message()
        {
            Console.Write("WAARDEER OPSTAAN! ");
        }

        private void Blink()
        {
            _blinkFlip = !_blinkFlip;
            var prevBg = Console.BackgroundColor;
            var prevFg = Console.ForegroundColor;
            Console.BackgroundColor = _blinkFlip ? ConsoleColor.White : ConsoleColor.Black;
            Console.ForegroundColor = _blinkFlip ? ConsoleColor.Black : ConsoleColor.White;
            Console.Write(" ✱ ");
            Console.BackgroundColor = prevBg;
            Console.ForegroundColor = prevFg;
        }

        private void CheckAlarm()
        {
            if (!_ringing && DateTime.Now >= AlarmTime)
            {
                Ring();
            }
        }

        private void Ring()
        {
            _ringing = true;
            _ringTimer.Start();
            WriteBanner("\n>>> ALARM GAAT AF! (S = Snooze, X = Stop) <<<\n");
            while (_ringing)
            {
                while (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true).Key;
                    _ringKeymap.GetValueOrDefault(key, () => { }).Invoke();
                }
                System.Threading.Thread.Sleep(50);
            }
        }

        private void Snooze()
        {
            _ringTimer.Stop();
            _ringing = false;
            AlarmTime = DateTime.Now.Add(SnoozeDuration);
            Console.WriteLine($"\n[SNOOZE] Volgende alarm om {AlarmTime:HH:mm:ss}");
        }

        private void Stop()
        {
            _ringTimer.Stop();
            _ringing = false;
            Console.WriteLine("\n[STOP] Alarm gestopt.");
        }

        private static void WriteBanner(string text)
        {
            var line = new string('=', Math.Max(text.Length - 2, 10));
            Console.WriteLine(line + text + line);
        }
    }

    internal class Program
    {
        private static readonly AlarmClock _clock = new AlarmClock();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            _clock.EnableMessage();

            while (running)
            {
                Console.WriteLine("\n=== WEKKER (Delegates + Timer) ===");
                Console.WriteLine("1) Stel alarmtijd in (HH:mm of HH:mm:ss)");
                Console.WriteLine("2) Stel sluimertijd (minuten)");
                Console.WriteLine("3) Wekmethodes aan/uit");
                Console.WriteLine("4) Start wekker");
                Console.WriteLine("5) Stop wekker");
                Console.WriteLine("6) Exit");
                Console.Write("Keuze: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Geef tijd (HH:mm of HH:mm:ss): ");
                        var t = Console.ReadLine();
                        var parsers = new Func<string?, DateTime>[]
                        {
                            s => DateTime.Today.Add(TimeSpan.ParseExact(s!, "hh\\:mm\\:ss", null)),
                            s => DateTime.Today.Add(TimeSpan.ParseExact(s!, "hh\\:mm", null))
                        };
                        foreach (var p in parsers)
                        {
                            try
                            {
                                var at = p!(t);
                                if (at <= DateTime.Now) at = at.AddDays(1);
                                _clock.SetAlarm(at);
                                Console.WriteLine($"Alarm staat op: {_clock.AlarmTime:HH:mm:ss}");
                                break;
                            }
                            catch { }
                        }
                        break;

                    case "2":
                        Console.Write("Sluimertijd in minuten: ");
                        var mins = double.Parse(Console.ReadLine()!);
                        _clock.SetSnooze(TimeSpan.FromMinutes(mins));
                        Console.WriteLine($"Snooze = {_clock.SnoozeDuration.TotalMinutes} min");
                        break;

                    case "3":
                        WekMethodesMenu();
                        break;

                    case "4":
                        _clock.StartMonitoring();
                        break;

                    case "5":
                        _clock.StopMonitoring();
                        Console.WriteLine("Wekker monitoring gestopt.");
                        break;

                    case "6":
                        _clock.StopMonitoring();
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Ongeldige keuze.");
                        break;
                }
            }

            Console.WriteLine("Tot ziens!");
        }

        private static void WekMethodesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n— Wekmethodes —");
                Console.WriteLine("1) Geluid aan");
                Console.WriteLine("2) Geluid uit");
                Console.WriteLine("3) Boodschap aan");
                Console.WriteLine("4) Boodschap uit");
                Console.WriteLine("5) Knipperlicht aan");
                Console.WriteLine("6) Knipperlicht uit");
                Console.WriteLine("7) Terug");
                Console.Write("Keuze: ");

                switch (Console.ReadLine())
                {
                    case "1": _clock.EnableSound(); Console.WriteLine("Geluid AAN."); break;
                    case "2": _clock.DisableSound(); Console.WriteLine("Geluid UIT."); break;
                    case "3": _clock.EnableMessage(); Console.WriteLine("Boodschap AAN."); break;
                    case "4": _clock.DisableMessage(); Console.WriteLine("Boodschap UIT."); break;
                    case "5": _clock.EnableBlink(); Console.WriteLine("Knipperlicht AAN."); break;
                    case "6": _clock.DisableBlink(); Console.WriteLine("Knipperlicht UIT."); break;
                    case "7": back = true; break;
                    default: Console.WriteLine("Ongeldige keuze."); break;
                }
            }
        }
    }
}
