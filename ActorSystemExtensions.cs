using Nixie;

namespace DataNixieBroadcast
{
    /// <summary>
    /// Provides extension methods for creating broadcast routers on an actor system.
    /// </summary>
    public static class ActorSystemExtensions
    {
        /// <summary>
        /// Creates a broadcast router that spawns the specified number of actor instances.
        /// </summary>
        /// <typeparam name="TActor">The actor type that receives the broadcast messages.</typeparam>
        /// <typeparam name="TRequest">The reference type of messages sent to the actors.</typeparam>
        /// <param name="system">The actor system in which to create the router.</param>
        /// <param name="name">The name of the broadcast router.</param>
        /// <param name="instances">The number of actor instances to spawn.</param>
        /// <returns>A reference to the created broadcast router.</returns>
        public static IActorRef<BroadcastActor<TActor, TRequest>, TRequest> CreateBroadcastRouter<TActor, TRequest>(this ActorSystem system, string name, int instances)
            where TActor : IActor<TRequest>
            where TRequest : class
        {
            return system.Spawn<BroadcastActor<TActor, TRequest>, TRequest>(name, instances);
        }
    }
}
