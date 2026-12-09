# DataNixieBroadcast

A broadcast router extension for the [Nixie Actor framework](https://github.com/kahunakv/nixie).

## Purpose

The broadcast router implements `IActor<TRequest>` and forwards every message it receives to all of its configured `TActor` instances. Create one with `ActorSystem.CreateBroadcastRouter<TActor, TRequest>(name, instances)` to have it spawn the requested number of actors, or construct it with a list of existing actor references. When a message arrives, the router calls `Send` on each instance; its receive task completes after those sends are issued, not after the actors finish processing the message.
