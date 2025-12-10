using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TodoListApp.Models;

namespace TodoListApp.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        private string _newTaskTitle = string.Empty;
        private int _completedCount;
        private int _incompleteCount;

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                if (_newTaskTitle != value)
                {
                    _newTaskTitle = value ?? string.Empty;
                    OnPropertyChanged();
                    ((Command)AddTaskCommand).ChangeCanExecute();
                }
            }
        }

        //поля для счетчика
        public int CompletedCount
        {
            get => _completedCount;
            set
            {
                if (_completedCount != value)
                {
                    _completedCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public int IncompleteCount
        {
            get => _incompleteCount;
            set
            {
                if (_incompleteCount != value)
                {
                    _incompleteCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<TodoItem> Tasks { get; set; }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public TodoViewModel()
        {
            Tasks = new ObservableCollection<TodoItem>();

            AddTaskCommand = new Command(
                execute: () =>
                {
                    if (!string.IsNullOrWhiteSpace(NewTaskTitle))
                    {
                        var newTask = new TodoItem { Title = NewTaskTitle, IsCompleted = false };

                        //подписываемся на изменения
                        newTask.PropertyChanged += Task_PropertyChanged;

                        Tasks.Add(newTask);
                        NewTaskTitle = string.Empty;

                        UpdateCounts();
                    }
                },
                canExecute: () => !string.IsNullOrWhiteSpace(NewTaskTitle)
            );

            DeleteTaskCommand = new Command<TodoItem>(
                execute: (task) =>
                {
                    if (task != null)
                    {
                        //отписываемся перед удалением
                        task.PropertyChanged -= Task_PropertyChanged;
                        Tasks.Remove(task);
                        UpdateCounts();
                    }
                }
            );
        }

        private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            //обновляем счетчики при изменении статуса задачи
            if (e.PropertyName == nameof(TodoItem.IsCompleted))
            {
                UpdateCounts();
            }
        }

        //пересчет
        private void UpdateCounts()
        {
            CompletedCount = Tasks.Count(t => t.IsCompleted);
            IncompleteCount = Tasks.Count(t => !t.IsCompleted);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}