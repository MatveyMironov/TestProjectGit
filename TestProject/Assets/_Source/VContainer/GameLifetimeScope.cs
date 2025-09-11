using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private MBFlightController flightController;

    [Header("Moving objects")]
    [SerializeField] private MBMovingObjectsSpawner movingKillersSpawner;
    [SerializeField] private MBMovingObjectsSpawner movingPointsSpawner;
    [SerializeField] private MBSpeedProvider speedProvider;

    [Space]
    [SerializeField] private GameObject effectsObject;
    [SerializeField] private GameObject playerObject;

    [Header("Respawn")]
    [SerializeField] private Transform spawnPoint;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<GameController>(Lifetime.Singleton).As<IGameController>();

        builder.RegisterComponent(flightController);

        builder.RegisterComponent(movingKillersSpawner);
        builder.RegisterComponent(movingPointsSpawner).Keyed(1);

        builder.RegisterComponent(playerObject.AddComponent<MBPointsCollector>());

        builder.RegisterComponent(effectsObject);

        builder.RegisterComponent(new RespawnController(spawnPoint, playerObject.transform));

        builder.RegisterComponent(speedProvider);
    }
}
