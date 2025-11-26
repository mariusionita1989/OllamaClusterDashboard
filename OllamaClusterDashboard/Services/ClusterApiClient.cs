using OllamaClusterDashboard.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace OllamaClusterDashboard.Services
{
    public class ClusterApiClient
    {
        private readonly HttpClient _http = new HttpClient();

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public ClusterApiClient(string baseAddress)
        {
            _http.BaseAddress = new Uri(baseAddress);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Task<InstanceInfo[]?> GetInstancesAsync() => _http.GetFromJsonAsync<InstanceInfo[]>("/instances");

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Task<ClusterStatus?> GetClusterStatusAsync() => _http.GetFromJsonAsync<ClusterStatus>("/cluster/status");

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public async Task<bool> DisableInstance(int port)
        {
            var resp = await _http.PostAsync($"/instances/{port}/disable", null);
            return resp.IsSuccessStatusCode;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public async Task<bool> EnableInstance(int port)
        {
            var resp = await _http.PostAsync($"/instances/{port}/enable", null);
            return resp.IsSuccessStatusCode;
        }
    }
}
