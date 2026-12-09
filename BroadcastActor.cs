using Nixie;

namespace DataNixieBroadcast
{
    public class BroadcastActor<TActor, TRequest> : IActor<TRequest>
        where TRequest : class
        where TActor : IActor<TRequest>
    {
        private readonly IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context;
        private readonly List<IActorRef<TActor, TRequest>> instances = [];

        public BroadcastActor(IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context, int numberInstances)
        {
            this.context = context;
            this.instances.Capacity = int.Abs(numberInstances);

            for (int i = 0; i < numberInstances; i++)
            {
                this.instances.Add(this.context.ActorSystem.Spawn<TActor, TRequest>());
            }
        }

        public BroadcastActor(IActorContext<BroadcastActor<TActor, TRequest>, TRequest> context, List<IActorRef<TActor, TRequest>> instances)
        {
            if (instances == null || instances.Count == 0)
            {
                throw new NixieException("A router must have at least one routee.");
            }

            this.context = context;

            this.instances = [.. instances];
        }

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
