using Common;
using System;
using System.Collections.Concurrent;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Behaviors;
using GameServer.Game.Network;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct EntityBehavior : IEntityIdentifiable, IDisposable {
    private static readonly Logger _log = new(typeof(EntityBehavior));
    private static readonly ConcurrentDictionary<string, bool> _missingBehaviors = [];

    public EntityId Id { get; set; }

    public readonly World World;
    public readonly List<State> ActiveStates = []; // These never have more than a few elements
    public readonly List<BehaviorTransition> PastTransitions = [];
    public readonly StateResourceController Resources = new();
    
    public EntityId ParentId;

    private readonly string _objectId;

    private State _rootState;
    private State _currentState;
    private bool _entered; // Whether the scripts of the current state have started

    public EntityBehavior(World world, ref Entity en) {
        Id = en.Id;
        World = world;
        _objectId = XmlLibrary.ObjectDescs[en.ObjectType].ObjectId;
    }

    // Must be called after this component was added to the world, scripts access it through EntityView.
    // The first state is entered on the next tick. Entities are placed after entering the world, and scripts need to know
    // where they are when they start
    public void Load() {
        if (!BehaviorLibrary.ClassicBehaviors.TryGetValue(_objectId, out var rootState)) {
            if (_missingBehaviors.TryAdd(_objectId, true)) // Realms spawn hundreds of the same enemy
                _log.Error($"Behavior not found for '{_objectId}'");
            return;
        }
        
        if (_currentState != null) { // Reloading, the old scripts have to clean up after themselves
            var oldView = new EntityView(World, Id);
            var oldState = _currentState;
            oldState.Exit(ref oldView, ref GameLogic.WorldTime);
            oldState.ExitInactiveParent(ref oldView, GameLogic.WorldTime, null);
        }

        _rootState = rootState;
        Resources.ClearResources();

        _currentState = rootState.GetDeepState();
        _entered = false;
    }

    public void TransitionTo(string targetState, ref RealmTime time) {
        if (_currentState == null)
            return;

        // Scripts may add entities, which can relocate this component. Don't use 'this' after running them
        var view = new EntityView(World, Id);
        var oldState = _currentState;
        var rootState = _rootState;
        var objectId = _objectId;
        oldState.Exit(ref view, ref time);

        if (rootState.States.TryGetValue(targetState, out var newState)) {
            oldState.ExitInactiveParent(ref view, time,
                newState); // Calls parent's Exit method if it's not parent of the new State

            newState = newState.GetDeepState();
            view.Behavior._currentState = newState;
            view.Behavior._entered = true;
            newState.Enter(ref view);
        }
        else {
            _log.Error($"{objectId}: State {targetState} not found.");
            view.Behavior._currentState = null;
        }
    }

    // Being in any of the states inside of it counts as well
    public bool IsInState(string stateName) {
        for (var state = _currentState; state != null; state = state.Parent)
            if (state.Name == stateName)
                return true;

        return false;
    }

    public void Tick(ref RealmTime time) {
        if (_currentState == null || World.EntityConditions.Get(Id).Has(ConditionEffectIndex.Stasis))
            return;

        var view = new EntityView(World, Id);
        var state = _currentState;
        if (!_entered) {
            _entered = true;
            state.Enter(ref view);
            state = view.Behavior._currentState; // Don't use 'this' from here on, see TransitionTo
            if (state == null)
                return;
        }

        var targetState = state.Tick(ref view, ref time);
        if (targetState != null)
            view.Behavior.TransitionTo(targetState, ref time); // Scripts may have relocated this component
    }

    public void Dispose() {
        ActiveStates.Clear();
        PastTransitions.Clear();
        Resources.ClearResources();
        _currentState = null;
    }
}