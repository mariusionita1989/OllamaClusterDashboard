using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OllamaClusterDashboard.Models
{
    public class InstanceInfo : INotifyPropertyChanged
    {
        private bool _isAlive;
        private bool _isDisabled;
        private int _currentRequests;
        private double _cpuUsage;
        private double _memoryMb;
        private double _compositeLoad;
        private double _rps;
        public double CpuPercentage => CpuUsage; 
        public double RamPercentage { get; set; } 

        public int Port { get; set; }
        public string Model { get; set; } = "";

        public bool IsAlive
        {
            get => _isAlive;
            set { _isAlive = value; OnPropertyChanged(); OnPropertyChanged(nameof(Status)); }
        }

        public bool IsDisabled
        {
            get => _isDisabled;
            set { _isDisabled = value; OnPropertyChanged(); OnPropertyChanged(nameof(Status)); OnPropertyChanged(nameof(ActionLabel)); }
        }

        public int CurrentRequests
        {
            get => _currentRequests;
            set { _currentRequests = value; OnPropertyChanged(); }
        }

        public double CpuUsage
        {
            get => _cpuUsage;
            set { _cpuUsage = value; OnPropertyChanged(); }
        }

        public double MemoryMb
        {
            get => _memoryMb;
            set { _memoryMb = value; OnPropertyChanged(); }
        }

        public double CompositeLoad
        {
            get => _compositeLoad;
            set { _compositeLoad = value; OnPropertyChanged(); }
        }

        public double Rps
        {
            get => _rps;
            set { _rps = value; OnPropertyChanged(); }
        }

        // Computed properties
        public string Status
        {
            get
            {
                if (!IsAlive) return "Down";
                if (IsDisabled) return "Disabled";
                return "Running";
            }
        }

        public string ActionLabel => IsDisabled ? "Enable" : "Disable";

        public event PropertyChangedEventHandler? PropertyChanged;

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
