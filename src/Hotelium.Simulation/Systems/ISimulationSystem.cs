namespace Hotelium.Simulation.Systems
{
    public interface ISimulationSystem
    {
        string Name { get; }
        void Tick(SimulationContext context);
    }
}
