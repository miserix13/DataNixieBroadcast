using Nixie;

namespace DataNixieBroadcast
{
    /// <summary>
    /// Routes each received message to every actor instance.
    /// </summary>
    /// <typeparam name="TActor">The actor type that receives the broadcast messages.</typeparam>
    /// <typeparam name="TRequest">The reference type of messages sent to the actors.</typeparam>
    public class BroadcastActor<TActor, TRequest> : IActor<TRequest>
        where TRequest : class
        where TActor : IActor<TRequest>
    {
        private readonly IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context;
        private readonly List<IActorRef<TActor, TRequest>> instances = [];

        /// <summary>
        /// Creates and spawns the specified number of actor instances for broadcasting.
        /// </summary>
        /// <param name="context">The context used to access the actor system.</param>
        /// <param name="numberInstances">The number of actor instances to spawn.</param>
        public BroadcastActor(IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context, int numberInstances)
        {
            this.context = context;
            this.instances.Capacity = int.Abs(numberInstances);

            for (int i = 0; i < numberInstances; i++)
            {
                this.instances.Add(this.context.ActorSystem.Spawn<TActor, TRequest>());
            }
        }

        /// <summary>
        /// Creates a broadcaster that forwards messages to the supplied actor instances.
        /// </summary>
        /// <param name="context">The context of this broadcaster.</param>
        /// <param name="instances">The actor instances that receive each message.</param>
        /// <exception cref="NixieException">Thrown when <paramref name="instances"/> is null or empty.</exception>
        public BroadcastActor(IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context, List<IActorRef<TActor, TRequest>> instances)
        {
            if (instances == null || instances.Count == 0)
            {
                throw new NixieException("A router must have at least one routee.");
            }

            this.context = context;

            this.instances = [.. instances];
        }

        /// <summary>
        /// Sends the message to every actor instance and completes without waiting for their processing to finish.
        /// </summary>
        /// <param name="message">The message to broadcast.</param>
        /// <returns>A completed task after the message has been sent to each instance.</returns>
        public Task Receive(TRequest message)
        {
            for (int i = 0; i < this.instances.Count; i++)
            {
                this.instances[i].Send(message);
            }

            return Task.CompletedTask;
        }
    }
}
