using System;
using System.Collections.Generic;

namespace SmartHome
{
    public interface IState
    {
        void TurnOn(Heater heater);
        void TurnOff(Heater heater);
        void Heat(Heater heater);
    }

    public class OffState : IState
    {
        public void TurnOn(Heater heater)
        {
            Console.WriteLine("[OffState] Включение обогревателя...");
            heater.SetState(new StandbyState());
            heater.NotifyObservers("Обогреватель включен (режим ожидания)");
        }

        public void TurnOff(Heater heater)
        {
            Console.WriteLine("[OffState] Обогреватель уже выключен");
        }

        public void Heat(Heater heater)
        {
            Console.WriteLine("[OffState] Невозможно начать нагрев: обогреватель выключен");
        }
    }

    public class StandbyState : IState
    {
        public void TurnOn(Heater heater)
        {
            Console.WriteLine("[StandbyState] Обогреватель уже включен");
        }

        public void TurnOff(Heater heater)
        {
            Console.WriteLine("[StandbyState] Выключение обогревателя...");
            heater.SetState(new OffState());
            heater.NotifyObservers("Обогреватель выключен");
        }

        public void Heat(Heater heater)
        {
            Console.WriteLine("[StandbyState] Запуск нагрева...");
            heater.SetState(new HeatingState());
            heater.NotifyObservers("Начат нагрев");
            heater.IncreaseTemperature();
        }
    }

    public class HeatingState : IState
    {
        public void TurnOn(Heater heater)
        {
            Console.WriteLine("[HeatingState] Обогреватель уже включен и нагревается");
        }

        public void TurnOff(Heater heater)
        {
            Console.WriteLine("[HeatingState] Аварийное выключение во время нагрева!");
            heater.SetState(new OffState());
            heater.NotifyObservers("Аварийное выключение обогревателя");
        }

        public void Heat(Heater heater)
        {
            Console.WriteLine("[HeatingState] Продолжение нагрева...");
            heater.IncreaseTemperature();
        }
    }

    public interface IObserver
    {
        void Update(string message);
    }

    public class ConsoleLogger : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"[Logger] {DateTime.Now:HH:mm:ss} - {message}");
        }
    }

    public class SecuritySystem : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"[Security] Событие: {message}");
        }

        public void CheckTemperature(double temperature)
        {
            if (temperature > 80)
            {
                Console.WriteLine($"[Security] ВНИМАНИЕ Температура {temperature}°C превышает 80°C");
            }
        }
    }

    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void NotifyObservers(string message);
    }

    public class Heater : ISubject
    {
        private IState _state;
        private double _temperature;
        private double _targetTemperature;
        private List<IObserver> _observers;
        private SecuritySystem _security;

        public Heater(double targetTemperature = 85)
        {
            _state = new OffState();
            _temperature = 20;
            _targetTemperature = targetTemperature;
            _observers = new List<IObserver>();
            _security = new SecuritySystem();
            Attach(_security);
        }

        public void SetState(IState state)
        {
            _state = state;
        }

        public double GetTemperature()
        {
            return _temperature;
        }

        public void IncreaseTemperature()
        {
            if (_state is HeatingState)
            {
                _temperature += 15;
                Console.WriteLine($"[Heater] Температура: {_temperature}°C");
                NotifyObservers($"Температура изменена: {_temperature}°C");
                _security.CheckTemperature(_temperature);

                if (_temperature >= _targetTemperature)
                {
                    Console.WriteLine($"[Heater] Достигнута целевая температура {_targetTemperature}°C");
                    SetState(new StandbyState());
                    NotifyObservers($"Нагрев завершен. Переход в режим ожидания");
                }
            }
        }

        public void TurnOn()
        {
            _state.TurnOn(this);
        }

        public void TurnOff()
        {
            _state.TurnOff(this);
        }

        public void Heat()
        {
            _state.Heat(this);
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers(string message)
        {
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Умный обогреватель\n");

            Heater heater = new Heater(85);
            ConsoleLogger logger = new ConsoleLogger();
            heater.Attach(logger);

            Console.WriteLine($"Начальная температура: {heater.GetTemperature()}°C\n");

            Console.WriteLine("Попытка нагрева в выключенном состоянии");
            heater.Heat();

            Console.WriteLine("\nВключение");
            heater.TurnOn();

            Console.WriteLine("\nНагрев");
            heater.Heat();

            Console.WriteLine("\nПродолжаем нагрев");
            heater.Heat();

            Console.WriteLine("\nЕще нагрев");
            heater.Heat();

            Console.WriteLine("\nПопытка нагрева после достижения цели");
            heater.Heat();

            Console.WriteLine("\nВыключение");
            heater.TurnOff();
        }
    }
}