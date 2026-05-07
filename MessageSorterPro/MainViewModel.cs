using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace MessageSorterPro
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private List<Message> allMessages;
        public ObservableCollection<Message> FilteredMessages { get; set; }
        public ObservableCollection<string> SortOptions { get; set; } = new ObservableCollection<string> { "Без сортировки", "Дата ↑", "Дата ↓" };
        public ObservableCollection<string> UserOptions { get; set; }

        private string selectedSortOption = "Без сортировки";
        public string SelectedSortOption { get => selectedSortOption; set { selectedSortOption = value; ApplyFilters(); } }

        private string selectedUserFilter = "Без фильтрации";
        public string SelectedUserFilter { get => selectedUserFilter; set { selectedUserFilter = value; ApplyFilters(); } }
        private DateTime? startDate;
        public DateTime? StartDate { get => startDate; set { startDate = value; ApplyFilters(); } }

        private DateTime? endDate;
        public DateTime? EndDate { get => endDate; set { endDate = value; ApplyFilters(); } }

        public MainViewModel()
        {
            LoadMessages();
            ApplyFilters();
        }

        private void LoadMessages()
        {
            allMessages = new List<Message>
        {
            new Message { Text = "Привет!", Sender = "Иван", Date = DateTime.Now.AddDays(-2) },
            new Message { Text = "Как дела?", Sender = "Анна", Date = DateTime.Now.AddDays(-1) },
            new Message { Text = "Срочный отчет", Sender = "Иван", Date = DateTime.Now },
            new Message { Text = "Ок", Sender = "Борис", Date = DateTime.Now.AddHours(-5) }
        };

            UserOptions = new ObservableCollection<string> { "Без фильтрации" };
            foreach (var user in allMessages.Select(m => m.Sender).Distinct())
                UserOptions.Add(user);

            FilteredMessages = new ObservableCollection<Message>(allMessages);
        }

        private void ApplyFilters()
        {
            var result = allMessages.AsEnumerable();
            if (SelectedUserFilter != "Без фильтрации")
                result = result.Where(m => m.Sender == SelectedUserFilter);
            if (StartDate.HasValue) result = result.Where(m => m.Date >= StartDate.Value);
            if (EndDate.HasValue) result = result.Where(m => m.Date <= EndDate.Value);
            if (SelectedSortOption == "Дата ↑") result = result.OrderBy(m => m.Date);
            else if (SelectedSortOption == "Дата ↓") result = result.OrderByDescending(m => m.Date);

            FilteredMessages.Clear();
            foreach (var item in result) FilteredMessages.Add(item);

            OnPropertyChanged(nameof(FilteredMessages));
            OnPropertyChanged(nameof(CountText));
        }

        public string CountText => $"Найдено сообщений: {FilteredMessages.Count}";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}
