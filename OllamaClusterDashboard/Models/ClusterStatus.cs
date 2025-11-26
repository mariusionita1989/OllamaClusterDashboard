namespace OllamaClusterDashboard.Models
{
    public class ClusterStatus
    {
        public int TotalInstances { get; set; }
        public int AliveInstances { get; set; }
        public int DisabledInstances { get; set; }
        public double AvgCpu { get; set; }
        public double AvgMemoryMb { get; set; }
        public double AvgLoad { get; set; }
        public double AvgCompositeLoad { get; set; }
        public double ClusterRps { get; set; }
    }
}
