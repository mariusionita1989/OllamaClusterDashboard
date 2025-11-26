using OllamaClusterDashboard.Commands;
using OllamaClusterDashboard.Models;
using OllamaClusterDashboard.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace OllamaClusterDashboard.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly ClusterApiClient _apiClient = new("http://localhost:5000");
        public ObservableCollection<InstanceInfo> Instances { get; } = new();
        public ICommand? ToggleInstanceCommand { get; set; }
        public int ActiveInstances => Instances.Count(i => i.IsAlive && !i.IsDisabled);
        public double TotalCpu => Instances.Sum(i => i.CpuUsage);
        public double TotalRam => Instances.Sum(i => i.MemoryMb);

        public DashboardViewModel()
        {
            ToggleInstanceCommand = new RelayCommand(async param => await ToggleInstance(param));
            _ = RefreshLoop();
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private async Task ToggleInstance(object? param)
        {
            if (param is not InstanceInfo inst) return;

            if (inst.IsDisabled)
                await _apiClient.EnableInstance(inst.Port);
            else
                await _apiClient.DisableInstance(inst.Port);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private async Task RefreshLoop()
        {
            while (true)
            {
                await LoadInstancesAsync();
                await Task.Delay(1000);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private async Task LoadInstancesAsync()
        {
            InstanceInfo[]? remote;
            try { remote = await _apiClient.GetInstancesAsync(); } catch { return; }
            if (remote == null) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (var newInst in remote)
                {
                    var old = Instances.FirstOrDefault(i => i.Port == newInst.Port);
                    if (old == null)
                    {
                        Instances.Add(newInst);
                        continue;
                    }

                    old.IsAlive = newInst.IsAlive;
                    old.IsDisabled = newInst.IsDisabled;
                    old.CurrentRequests = newInst.CurrentRequests;
                    old.CpuUsage = newInst.CpuUsage;
                    old.MemoryMb = newInst.MemoryMb;
                    old.CompositeLoad = newInst.CompositeLoad;
                    old.Rps = newInst.Rps;
                }

                for (int i = Instances.Count - 1; i >= 0; i--)
                {
                    if (!remote.Any(r => r.Port == Instances[i].Port))
                        Instances.RemoveAt(i);
                }

                OnPropertyChanged(nameof(ActiveInstances));
                OnPropertyChanged(nameof(TotalCpu));
                OnPropertyChanged(nameof(TotalRam));
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        private void OnPropertyChanged(string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
