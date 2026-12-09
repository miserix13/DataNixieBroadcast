using Nixie;

namespace DataNixieBroadcast
{
    public static class ActorSystemExtensions
    {
        public static IActorRef<BroadcastActor<TActor, TRequest>, TRequest> CreateBroadcastRouter<TActor, TRequest>(this ActorSystem system, string name, int instances)
            where TActor : IActor<TRequest>
            where TRequest : class
        {
            return system.Spawn<BroadcastActor<TActor, TRequest>, TRequest>(name, instances);
        }
    }
}
