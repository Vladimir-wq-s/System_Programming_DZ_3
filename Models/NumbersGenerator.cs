using System_Programming_DZ_3.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace System_Programming_DZ_3.Models
{
    // Генератор квадратов и факториалов 
    public class NumbersGenerator : INotifyPropertyChanged
    {
        // Команды для управления квадратами
        public ICommand StartSquaresCommand { get; }
        public ICommand PauseSquaresCommand { get; }
        public ICommand RestartSquaresCommand { get; }
        public ICommand ClearSquaresCommand { get; }

        // Команды для управления факториалами
        public ICommand StartFactorialsCommand { get; }
        public ICommand PauseFactorialsCommand { get; }
        public ICommand RestartFactorialsCommand { get; }
        public ICommand ClearFactorialsCommand { get; }

        // Свойство для минимального значения диапазона
        private int _min = 1;
        public int Min
        {
            get => _min;
            set
            {
                if (_min != value)
                {
                    _min = value;
                    OnPropertyChanged();
                }
            }
        }

        // Свойство для максимального значения диапазона
        private int _max = 10;
        public int Max
        {
            get => _max;
            set
            {
                if (_max != value)
                {
                    _max = value;
                    OnPropertyChanged();
                }
            }
        }

        // Результаты генерации квадратов (строка для вывода)
        private string _squaresResult = "";
        public string SquaresResult
        {
            get => _squaresResult;
            set
            {
                if (_squaresResult != value)
                {
                    _squaresResult = value;
                    OnPropertyChanged();
                }
            }
        }

        // Результаты генерации факториалов (строка для вывода)
        private string _factorialsResult = "";
        public string FactorialsResult
        {
            get => _factorialsResult;
            set
            {
                if (_factorialsResult != value)
                {
                    _factorialsResult = value;
                    OnPropertyChanged();
                }
            }
        }

        // Источники отмены для задач генерации
        private CancellationTokenSource _ctsSquares;
        private CancellationTokenSource _ctsFactorials;

        // Флаги, указывающие, запущена ли генерация
        private bool _isSquaresRunning = false;
        private bool _isFactorialsRunning = false;

        // Конструктор: инициализирует команды
        public NumbersGenerator()
        {
            StartSquaresCommand = new DelegateCommand(_ => StartSquares(), _ => !_isSquaresRunning);
            PauseSquaresCommand = new DelegateCommand(_ => PauseSquares(), _ => _isSquaresRunning);
            RestartSquaresCommand = new DelegateCommand(_ => RestartSquares(), _ => true);
            ClearSquaresCommand = new DelegateCommand(_ => ClearSquares(), _ => true);

            StartFactorialsCommand = new DelegateCommand(_ => StartFactorials(), _ => !_isFactorialsRunning);
            PauseFactorialsCommand = new DelegateCommand(_ => PauseFactorials(), _ => _isFactorialsRunning);
            RestartFactorialsCommand = new DelegateCommand(_ => RestartFactorials(), _ => true);
            ClearFactorialsCommand = new DelegateCommand(_ => ClearFactorials(), _ => true);
        }

        // Запуск генерации квадратов
        private void StartSquares()
        {
            if (_isSquaresRunning) return; 
            _ctsSquares = new CancellationTokenSource();
            _isSquaresRunning = true;
            Task.Run(() => GenerateSquares(_ctsSquares.Token)); // Запуск в отдельной задаче
            RaiseCanExecuteChanged(); // Обновление состояния команд
        }

        // Пауза генерации квадратов
        private void PauseSquares()
        {
            if (!_isSquaresRunning) return;
            _ctsSquares.Cancel(); // Отмена задачи
            _isSquaresRunning = false;
            RaiseCanExecuteChanged();
        }

        // Рестарт генерации квадратов
        private void RestartSquares()
        {
            PauseSquares(); // Пауза
            SquaresResult = ""; // Очистка результатов
            StartSquares(); // Запуск заново
        }

        // Очистка результатов квадратов
        private void ClearSquares()
        {
            PauseSquares(); // Пауза, если запущено
            SquaresResult = ""; // Очистка
        }

        // Аналогичные методы для факториалов
        private void StartFactorials()
        {
            if (_isFactorialsRunning) return;
            _ctsFactorials = new CancellationTokenSource();
            _isFactorialsRunning = true;
            Task.Run(() => GenerateFactorials(_ctsFactorials.Token));
            RaiseCanExecuteChanged();
        }

        private void PauseFactorials()
        {
            if (!_isFactorialsRunning) return;
            _ctsFactorials.Cancel();
            _isFactorialsRunning = false;
            RaiseCanExecuteChanged();
        }

        private void RestartFactorials()
        {
            PauseFactorials();
            FactorialsResult = "";
            StartFactorials();
        }

        private void ClearFactorials()
        {
            PauseFactorials();
            FactorialsResult = "";
        }

        // Метод генерации квадратов в фоне
        private void GenerateSquares(CancellationToken token)
        {
            try
            {
                for (int i = Min; i <= Max; i++)
                {
                    if (token.IsCancellationRequested) break; // Проверка на отмену
                    long square = (long)i * i; // Вычисление квадрата
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SquaresResult += $"{i}² = {square}\n"; // Добавление в результат (в UI-потоке)
                    });
                    Thread.Sleep(500); // Задержка для демонстрации
                }
                if (!token.IsCancellationRequested)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SquaresResult += "Генерация квадратов завершена.\n"; // Сообщение о завершении
                    });
                }
            }
            catch (Exception)
            {
                
            }
            finally
            {
                _isSquaresRunning = false;
                RaiseCanExecuteChanged();
            }
        }

        // Метод генерации факториалов в фоне
        private void GenerateFactorials(CancellationToken token)
        {
            try
            {
                for (int i = Min; i <= Max; i++)
                {
                    if (token.IsCancellationRequested) break;
                    var fact = Factorial(i); // Вычисление факториала
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        FactorialsResult += $"{i}! = {fact}\n"; // Добавление в результат
                    });
                    Thread.Sleep(700); // Задержка
                }
                if (!token.IsCancellationRequested)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        FactorialsResult += "Генерация факториалов завершена.\n";
                    });
                }
            }
            catch (Exception)
            {
                
            }
            finally
            {
                _isFactorialsRunning = false;
                RaiseCanExecuteChanged();
            }
        }

        // Вычисление факториала
        private static ulong Factorial(int n)
        {
            if (n < 0) return 0; // Для отрицательных чисел возвращаем 0
            ulong result = 1;
            for (int i = 2; i <= n; i++)
                result *= (ulong)i; // Умножение с ulong для больших значений
            return result;
        }

        // Обновление состояния команд
        private void RaiseCanExecuteChanged()
        {
            (StartSquaresCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (PauseSquaresCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (RestartSquaresCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (ClearSquaresCommand as DelegateCommand)?.RaiseCanExecuteChanged();

            (StartFactorialsCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (PauseFactorialsCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (RestartFactorialsCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            (ClearFactorialsCommand as DelegateCommand)?.RaiseCanExecuteChanged();
        }

        // Событие для уведомления об изменениях свойств
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
